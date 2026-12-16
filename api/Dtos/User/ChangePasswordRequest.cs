using System;
using System.Linq;
using System.Threading.Tasks;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;

namespace api.Dtos.User
{
    public class ChangePasswordRequest{
    [Required] public string CurrentPassword { get; set; } = "";

    [Required, RegularExpression(UserRules.NewPasswordPattern, ErrorMessage = UserRules.NewPasswordMessage)]
    public string NewPassword { get; set; } = "";

    [Required(ErrorMessage = "Please confirm your new password.")]
    [Compare(nameof(NewPassword), ErrorMessage = "Passwords do not match.")]
    public string ConfirmPassword { get; set; } = "";
    } 
}