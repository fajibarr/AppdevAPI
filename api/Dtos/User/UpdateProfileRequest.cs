using System;
using System.Linq;
using System.Threading.Tasks;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;

namespace api.Dtos.User
{
    public class UpdateProfileRequest{
        
    [Required, RegularExpression(UserRules.UsernamePattern, ErrorMessage = UserRules.UsernameMessage)]
    public string Username { get; set; } = "";

    [MaxLength(UserRules.BioMaxLength)]
    public string Bio { get; set; } = "";
    
    } 
}