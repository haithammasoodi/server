using Microsoft.Extensions.DependencyInjection;
using System;
using System.Collections.Generic;
using System.Text;

namespace ProjectManagement.Application
{
    public static class AssemblyReference
    {
        public static IServiceCollection AddApplicationService( this IServiceCollection services )
        {
            return services;
        }
    }
}
