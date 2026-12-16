using System;
using System.Linq;
using System.Threading.Tasks;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;

namespace api.Dtos.User
{
    public class RegisterRequest{
    [Required, EmailAddress, MaxLength(256)] public string Email { get; set; } = "";
    
    [Required, RegularExpression(UserRules.UsernamePattern, ErrorMessage = UserRules.UsernameMessage)]
    public string Username { get; set; } = "";
    [Required, MinLength(6)] public string Password { get; set; } = "";

    [Required(ErrorMessage = "Please confirm your password.")]

    [Compare(nameof(Password), ErrorMessage = "Passwords do not match.")]
    public string ConfirmPassword { get; set; } = "";
    } 
}