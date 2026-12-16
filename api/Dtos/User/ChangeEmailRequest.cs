 using System;
using System.Linq;
using System.Threading.Tasks;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;

namespace api.Dtos.User
{
    public class ChangeEmailRequest{
    [Required, EmailAddress, MaxLength(256)] public string Email { get; set; } = "";
    } 
}