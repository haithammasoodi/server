using Microsoft.Extensions.Configuration;
using Microsoft.IdentityModel.Tokens;
using ProjectManagement.Application.Abstraction.JWTProvider;
using ProjectManagement.Domain.Models;
using System;
using System.Collections.Generic;
using System.IdentityModel.Tokens.Jwt;
using System.Security.Claims;
using System.Text;

namespace ProjectManagement.Infrastructure.TokenProvider
{
    public class JWTProvider( IConfiguration configuration ) : IJWTProvider
    {
        public string GenerateToken( User user, List<string> roles )
        {
            var keyEncodeBytes = Encoding.UTF8.GetBytes( configuration[ "JWT:Key" ]! );
            var securityAlgo = SecurityAlgorithms.HmacSha256;
            var securityKey = new SymmetricSecurityKey( keyEncodeBytes );
            var signingCredentials = new SigningCredentials( securityKey, securityAlgo );

            var claims = new List<Claim>
            {
                new Claim(UserClaims.UserName, user.UserName),
                new Claim(UserClaims.UserId, user.Id.ToString()),
                new Claim(UserClaims.Email, user.UserEmail)
            };

            foreach ( string role in roles )
            {
                claims.Add( new Claim( ClaimTypes.Role, role ) );
            }

            var descriptor = new SecurityTokenDescriptor()
            {
                Subject = new ClaimsIdentity( claims ),

                Issuer = configuration[ "JWT:Issuer" ],
                Audience = configuration[ "JWT:Audience" ],
                IssuedAt = DateTime.UtcNow,
                Expires = DateTime.UtcNow.AddMinutes( 30 ),
                SigningCredentials = signingCredentials
            };

            var tokenHandler = new JwtSecurityTokenHandler();
            var tokenDescriptor = tokenHandler.CreateToken( descriptor );
            var token = tokenHandler.WriteToken( tokenDescriptor );
            return token;
        }
    }
}
