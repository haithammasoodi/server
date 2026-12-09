using ProjectManagement.Application.DTOs.AuthDTO;
using ProjectManagement.Domain.Models;
using System;
using System.Collections.Generic;
using System.Text;

namespace ProjectManagement.Application.Abstraction.ApplicationService
{
    public interface IAuthService
    {
        Task<string> Login(LoginDTO model);
        Task<string> Register(RegisterDTO model);
    }
}
