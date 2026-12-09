using ProjectManagement.Domain.Models;
using System;
using System.Collections.Generic;
using System.Text;

namespace ProjectManagement.Application.Abstraction.Repository
{
    public interface IAuthRepository:IBaseRepository<User>
    {
        Task<User?> GetUserWithRolesAsync( string userName );
    }
}
