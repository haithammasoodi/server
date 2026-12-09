using System;
using System.Collections.Generic;
using System.Text;

namespace ProjectManagement.Infrastructure.TokenProvider
{
    public class UserClaims
    {
        public const string UserName = nameof( UserName );

        public const string UserId = nameof( UserId );

        public const string Email = nameof( Email );
    }
}
