using System;
using System.Linq;
using System.Threading.Tasks;
using System.Collections.Generic;

namespace api
{
    public class LoginRequestDto
    {
        public string Email { get; set; } = string.Empty;
        public string Password { get; set; } = string.Empty;
    }
}