using System;
using System.Linq;
using System.Threading.Tasks;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;

namespace api.Dtos.User
{
    public class UserDto{
    public string Email { get; set; } = "";
    public string Username { get; set; } = "";
    } 
}