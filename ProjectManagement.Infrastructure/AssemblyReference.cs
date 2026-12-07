using Microsoft.Extensions.DependencyInjection;
using System;
using System.Collections.Generic;
using System.Text;

namespace ProjectManagement.Infrastructure
{
    public static class AssemblyReference
    {
        public static IServiceCollection AddInfrastructureService( this IServiceCollection services, bool isDevelopement, string webRootPath )
        {
            return services;
        }
    }
}
