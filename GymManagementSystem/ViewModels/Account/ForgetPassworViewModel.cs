using System.ComponentModel.DataAnnotations;

namespace GymMangmentSystem.ViewModels.Account
{
    public class ForgetPassworViewModel
    {
        [Required(ErrorMessage = "Email is required")]
        [EmailAddress(ErrorMessage = "Invalid Email format")]
        public string Email { get; set; } = default!;
    }
}
