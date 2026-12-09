using Microsoft.EntityFrameworkCore;
using ProjectManagement.Application.Abstraction.Repository;
using ProjectManagement.Domain.Models;
using ProjectManagement.Repository.Data;
using System;
using System.Collections.Generic;
using System.Text;

namespace ProjectManagement.Repository.Repository
{
    public class AuthRepository : BaseRepository<User>, IAuthRepository
    {
        private readonly ProjectManagementDbContext context;

        public AuthRepository(ProjectManagementDbContext context):base(context)
        {
            this.context = context;
        }

        public async Task<User?> GetUserWithRolesAsync( string userName )
        {
            return await context.Users.Include( u => u.UserRoles! ).ThenInclude( ur => ur.Role ).FirstOrDefaultAsync(u=>u.UserName == userName);
        }
    }
}
