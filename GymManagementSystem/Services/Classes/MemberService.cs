using AutoMapper;
using GymMangmentSystem.Entities;
using GymMangmentSystem.Reprositories.Interfaces;
using GymMangmentSystem.Services.Interface;
using GymMangmentSystem.ViewModels.Members;
using System.Net;

namespace GymMangmentSystem.Services.Classes
{
    public class MemberService : IMemberService
    {
        private readonly IMemberRepository _memberRepository;
        private readonly IMembershipRepository _membershipRepository;
        private readonly IMapper _mapper;
        private readonly IAttatchmentService _attatchmentService;

        public MemberService(
            IMemberRepository memberRepository,
            IMembershipRepository membershipRepository,
            IMapper mapper,
            IAttatchmentService attatchmentService)
        {
            _memberRepository = memberRepository;
            _membershipRepository = membershipRepository;
            _mapper = mapper;
            _attatchmentService = attatchmentService;
        }

        public async Task<string> CreateMemberAsync(
            CreateMemberViewModel createMember,
            CancellationToken ct = default)
        {
            if (await _memberRepository.AnyAsync(
                    m => m.Email == createMember.Email, ct))
            {
                return "DuplicateEmail";
            }

            if (await _memberRepository.AnyAsync(
                    m => m.phone == createMember.Phone, ct))
            {
                return "DuplicatePhone";
            }

            if (createMember.PhotoFile == null ||
                createMember.PhotoFile.Length == 0)
            {
                return "PhotoUploadFailed";
            }

            using var photoStream = createMember.PhotoFile.OpenReadStream();

            var photo = await _attatchmentService.UploadAsync(
                photoStream,
                createMember.PhotoFile.FileName,
                "Memberfile",
                ct);

            if (string.IsNullOrEmpty(photo))
                return "PhotoUploadFailed";

            var member = _mapper.Map<Member>(createMember);
            member.photo = photo;
            member.adress = new Adress
            {
                BuildingNumber = createMember.BuildingNumber,
                street = createMember.Street,
                city = createMember.City
            };

            try
            {
                var result = await _memberRepository.AddAsync(member, ct);

                if (result <= 0)
                {
                    _attatchmentService.Delete(photo, "Memberfile");
                    return "SaveFailed";
                }

                return "Success";
            }
            catch
            {
                _attatchmentService.Delete(photo, "Memberfile");
                throw;
            }
        }


        public async Task<IEnumerable<MemberViewModel>> GetAllMembersAsync(
            CancellationToken ct = default)
        {
            var members = await _memberRepository.GetAllAsync(ct);

            return _mapper.Map<IEnumerable<MemberViewModel>>(members);
        }

        public async Task<MemberDetailsViewModel?> GetMemberDetailsAsync(
            int id,
            CancellationToken ct = default)
        {
            var member = await _memberRepository
                .GetMemberWithCurrentOrUpcomingMembershipAsync(
                    id, DateTime.Now, ct);

            if (member == null)
                return null;

            return _mapper.Map<MemberDetailsViewModel>(member);
        }

        public async Task<bool> DeleteMemberAsync(
            int id,
            CancellationToken ct = default)
        {
            var member = await _memberRepository.FirstOrDefaultAsync(
                m => m.ID == id, true, ct);

            if (member == null)
                return false;

            bool hasActiveMembership =
                await _membershipRepository.AnyAsync(
                    m => m.MemberId == id &&
                         m.EndDate > DateTime.Now, ct);

            if (hasActiveMembership)
                return false;
            var result = await _memberRepository.DeleteAsync(member, ct) > 0;
            if (result && !string.IsNullOrEmpty(member.photo))
            {
                _attatchmentService.Delete(member.photo, "Memberfile");
            }
            return result;
        }
        public async Task<UpdateMemberViewModel?> GetMemberToUpdateAsync(
            int id,
            CancellationToken ct = default)
        {
            var member = await _memberRepository.FirstOrDefaultAsync(
                m => m.ID == id, ct: ct);

            if (member == null)
                return null;

            return new UpdateMemberViewModel
            {
                Name = member.Name,
                Email = member.Email,
                Phone = member.phone,
                BuildingNumber = member.adress.BuildingNumber,
                Street = member.adress.street,
                City = member.adress.city
            };
        }

        public async Task<bool> UpdateMemberAsync(
            int id,
            UpdateMemberViewModel updateMember,
            CancellationToken ct = default)
        {
            var member = await _memberRepository.FirstOrDefaultAsync(
                m => m.ID == id, true, ct);

            if (member == null)
                return false;

            bool emailExists = await _memberRepository.AnyAsync(
                m => m.Email == updateMember.Email && m.ID != id, ct);

            if (emailExists)
                return false;

            bool phoneExists = await _memberRepository.AnyAsync(
                m => m.phone == updateMember.Phone && m.ID != id, ct);

            if (phoneExists)
                return false;

            _mapper.Map(updateMember, member);

            return await _memberRepository.UpdateAsync(member, ct) > 0;
        }

        public async Task<string?> GetMemberPhotoAsync(int memberId, CancellationToken ct = default)
        {
            return await _memberRepository.GetPhotoAsync(memberId, ct);
        }
    }
}