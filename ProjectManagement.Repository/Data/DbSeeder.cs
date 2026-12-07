using Microsoft.EntityFrameworkCore;
using ProjectManagement.Domain.Models;
using System;
using System.Collections.Generic;
using System.Text;

namespace ProjectManagement.Repository.Data
{
    public class DbSeeder
    {
        public static async Task SeedAsync( ProjectManagementDbContext context )
        {
            await context.Database.MigrateAsync();

            //Seed Roles
            if ( !context.Roles.Any() )
            {
                var roles = new List<Role>
                {
                    new Role{ RoleName = "Admin"},
                    new Role{ RoleName = "Developer"},
                    new Role{RoleName = "Manager"}
                };

                await context.AddRangeAsync( roles );
                await context.SaveChangesAsync();
            }

            //Seed Admin User
            if ( !context.Users.Any() )
            {
                var admin = new User
                {
                    UserName = "Admin",
                    UserEmail = "admin@mydomain.com"
                };
                await context.AddAsync( admin );

                var adminRole = await context.Roles.FirstOrDefaultAsync( role => role.RoleName == "Admin" );

                var newRole = new UserRole
                {
                    User = admin,
                    Role = adminRole
                };

                await context.UserRoles.AddAsync( newRole );
                await context.SaveChangesAsync();
            }

        }
    }
}
