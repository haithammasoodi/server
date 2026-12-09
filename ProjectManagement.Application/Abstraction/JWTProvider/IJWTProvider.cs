using ProjectManagement.Domain.Models;
using System;
using System.Collections.Generic;
using System.Text;

namespace ProjectManagement.Application.Abstraction.JWTProvider
{
    public interface IJWTProvider
    {
        string GenerateToken( User user, List<string> roles );
    }
}
