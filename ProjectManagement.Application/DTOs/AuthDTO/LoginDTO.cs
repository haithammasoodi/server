using System;
using System.Collections.Generic;
using System.Text;

namespace ProjectManagement.Application.DTOs.AuthDTO
{
    public class LoginDTO
    {
        public string UserName { get; set; } = string.Empty;

        public string Password { get; set; } = string.Empty;
    }
}
