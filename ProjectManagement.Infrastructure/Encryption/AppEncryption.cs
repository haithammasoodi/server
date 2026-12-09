using ProjectManagement.Application.Abstraction.AppEncryption;
using System;
using System.Collections.Generic;
using System.Text;

namespace ProjectManagement.Infrastructure.Encryption
{
    public class AppEncryption : IAppEncryption
    {
        public string HashPassword( string password )
        {
            return BCrypt.Net.BCrypt.HashPassword( password );
        }

        public bool Verify( string password, string hash )
        {
            return BCrypt.Net.BCrypt.Verify( password, hash );
        }
    }
}
