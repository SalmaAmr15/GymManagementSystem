using System.ComponentModel.DataAnnotations;
using GymMangmentSystem.Entities.Enums;

namespace GymMangmentSystem.ViewModels.Trainers
{
    public class TrainerViewModel
    {
        public int Id { get; set; }
        public string Name { get; set; }

        [Required(ErrorMessage = "Email is required")]
        [StringLength(100, ErrorMessage = "Email can't be longer than 100 characters")]
        [EmailAddress(ErrorMessage = "Invalid email format")]
        public string Email { get; set; }

        [Required(ErrorMessage = "Phone is required")]
        [DataType(DataType.PhoneNumber)]
        [RegularExpression(@"^(010|011|012|015)\d{8}$", ErrorMessage = "Phone number must be a valid Egyptian number")]
        public string Phone { get; set; }

        public string Gender { get; set; }

        [Required(ErrorMessage = "Speciality is required")]
        public string Specialties { get; set; }

        public string SpecialtyDisplay =>
            Enum.TryParse<Speciality>(Specialties, out var speciality) && Enum.IsDefined(typeof(Speciality), speciality)
                ? speciality.ToString()
                : Specialties;

        public string Address { get; set; }

        public DateOnly DateOfBirth { get; set; }
        public DateTime CreatedAt { get; set; }
    }
}