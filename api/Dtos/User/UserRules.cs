using System;
using System.Linq;
using System.Threading.Tasks;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;

namespace api.Dtos.User
{
    public static class UserRules{
    public const string UsernamePattern = @"^[A-Za-z0-9._]{3,20}$";
    public const string UsernameMessage = "Username must be 3 to 20 characters: letters, numbers, dots and underscores.";

    public const string NewPasswordPattern = @"^(?=.*\d)(?=.*[^A-Za-z0-9]).{8,}$";
    public const string NewPasswordMessage = "Password must be at least 8 characters, including a number and a symbol.";

    public const int BioMaxLength = 300;
    public const int PhotoMaxLength = 7_000_000; 
    }
}