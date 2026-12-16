using System;
using System.Linq;
using System.Threading.Tasks;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;

namespace api.Dtos.User
{
    public class UpdatePhotoRequest{
    [MaxLength(UserRules.PhotoMaxLength)] public string? Url { get; set; }
    } 
}