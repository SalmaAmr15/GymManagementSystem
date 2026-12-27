using AutoMapper;
using GymManagement.Repositories.Classes;
using GymMangmentSystem.Entities;
using GymMangmentSystem.Reprositories.Interfaces;
using GymMangmentSystem.Services.Interface;
using GymMangmentSystem.ViewModels.Membership;

namespace GymMangmentSystem.Services.Classes
{
    public class MembershipService : IMembershipService
    {
        private readonly IMembershipRepository _membershipRepository;
        private readonly IMapper _mapper;
        private readonly IMemberRepository _memberRepository;
        private readonly IPlanRepository _planRepository;

        public MembershipService(
            IMembershipRepository membershipRepository,
            IMapper mapper,
            IMemberRepository memberRepository,
            IPlanRepository planRepository)
        {
            _membershipRepository = membershipRepository;
            _mapper = mapper;
            _memberRepository = memberRepository;
            _planRepository = planRepository;
        }

        public async Task<bool> CancelMembershipAsync(
            int memberId,
            CancellationToken ct = default)
        {
            if (memberId <= 0)
                return false;

            var now = DateTime.Now;
            var membership = await _membershipRepository.GetNextActiveOrUpcomingMembershipAsync(
                memberId,
                now,
                ct
            );

            if (membership == null)
                return false;

            if (membership.StartDate <= now)
            {
                membership.EndDate = now;
                membership.UpdateAt = now;

                return await _membershipRepository.UpdateAsync(
                    membership, ct
                ) > 0;
            }
            else
            {
                return await _membershipRepository.DeleteAsync(
                    membership, ct
                ) > 0;
            }
        }
        public async Task<bool> CreateMembershipAsync(CreateMemberShipViewModel createMembership, CancellationToken ct = default)
        {
            if (!await _memberRepository.AnyAsync(M => M.ID == createMembership.MemberId, ct))
                return false;

            var plan = await _planRepository.GetByIdAsync(createMembership.PlanId, ct);
            if (plan is null || !plan.isActive) return false;

            var startDate = createMembership.StartDate ?? DateTime.Now;
            if (startDate.Date < DateTime.Now.Date)
                return false;

            var latestEndDate = await _membershipRepository.GetLatestEndDateAsync(createMembership.MemberId, DateTime.Now, ct);
            if (latestEndDate.HasValue && startDate < latestEndDate.Value)
                startDate = latestEndDate.Value;

            var memership = new MemberShip() {
                MemberId = createMembership.MemberId,
                PlanId = createMembership.PlanId,
                StartDate = startDate,
                EndDate = startDate.AddDays(plan.DurationDays)
            };
            return await _membershipRepository.AddAsync(memership, ct) > 0;            
        }

        public async Task<IEnumerable<MembershipViewModel>>
            GetAllMembershipsAsync(CancellationToken ct = default)
        {
            var memberships = await _membershipRepository
                .GetAl1MembershipsWithMemberAndPlanAsync(ct: ct);

            return _mapper.Map<IEnumerable<MembershipViewModel>>(memberships);
        }

        public Task<IEnumerable<MembershipViewModel>> GetAllMembershipsWithPlanAndMemberAsync( CancellationToken ct = default)
        {
            return GetAllMembershipsAsync(ct);
        }

        public async Task<IEnumerable<PlantSelectListViewModel>>GetAllPlansAsync(CancellationToken ct = default)
        {
            var plans = await _planRepository.GetAllAsync(ct);

            return _mapper.Map<IEnumerable<PlantSelectListViewModel>>(plans);
        }

        public async Task<IEnumerable<MemberSelectListViewModel>>GetMembersForDropDownAsync(CancellationToken cancellationToken = default)
        {
            var members = await _memberRepository.GetAllAsync(cancellationToken);

            return _mapper.Map<IEnumerable<MemberSelectListViewModel>>(members);
        }

        public async Task<IEnumerable<PlantSelectListViewModel>> GetPlansForDropDownAsync(CancellationToken cancellationToken = default)
        {
            var plans = await _planRepository.GetAllAsync(cancellationToken);

            var activePlans = plans.Where(p => p.isActive);

            return _mapper.Map<IEnumerable<PlantSelectListViewModel>>(activePlans);
        }
    }
}