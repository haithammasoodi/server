using System;
using System.Collections.Generic;
using System.Text;

namespace ProjectManagement.Application.Abstraction.AppEncryption
{
    public interface IAppEncryption
    {
        string HashPassword( string password );
        bool Verify( string password, string hash );
    }
}
