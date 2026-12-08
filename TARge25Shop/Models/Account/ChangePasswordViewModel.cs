using Microsoft.AspNetCore.Authentication;
using System.ComponentModel.DataAnnotations;

namespace TARge25Shop.Models.Account
{
    public class ChangePasswordViewModel
    {

        [Required]
        [DataType(DataType.Password)]
        public string CurrentPassword { get; set; } = string.Empty;

        [Required]
        [DataType(DataType.Password)]
        public string NewPassword { get; set; } = string.Empty;

        [Required]
        [DataType(DataType.Password)]
        [Display(Name = "Confirm password")]
        [Compare("NewPassword", ErrorMessage = "Password and confirmation password do not match.")]
        public string ConfirmPassword { get; set; } = string.Empty;

    }
}
