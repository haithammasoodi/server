using ProjectManagement.Application.Abstraction.AppEncryption;
using ProjectManagement.Application.Abstraction.ApplicationService;
using ProjectManagement.Application.Abstraction.JWTProvider;
using ProjectManagement.Application.Abstraction.Repository;
using ProjectManagement.Application.DTOs.AuthDTO;
using ProjectManagement.Domain.Models;
using System;
using System.Collections.Generic;
using System.Text;

namespace ProjectManagement.Application.Service
{
    public class AuthService( IAuthRepository authRepository, IAppEncryption appEncryption, IJWTProvider jWTProvider ) : IAuthService
    {
        public async Task<string> Login( LoginDTO model )
        {

            var user = await authRepository.GetUserWithRolesAsync( model.UserName );

            if ( user is null )
            {
                return "Invalid username or password";
            }

            var hashVerify = appEncryption.Verify( model.Password, user!.HashedPassword );

            if ( !hashVerify )
            {
                return "Invalid username or password";
            }

            var roles = user.UserRoles!.Select( ur => ur.Role!.RoleName ).ToList();

            var token = jWTProvider.GenerateToken( user, roles );
            return token;

        }

        public async Task<string> Register( RegisterDTO model )
        {
            var hashedPassword = appEncryption.HashPassword( model.Password );
            var user = new User
            {
                UserName = model.UserName,
                UserEmail = model.Email,
                HashedPassword = hashedPassword
            };
            if ( await authRepository.ExistsAsync( u => u.UserEmail == model.Email ) )
            {
                return "User Already Exists";
            }
            await authRepository.AddAsync( user );
            return "User Registered Succesfully";
        }
    }
}
