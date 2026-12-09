using Microsoft.Extensions.DependencyInjection;
using ProjectManagement.Application.Abstraction.AppEncryption;
using ProjectManagement.Application.Abstraction.JWTProvider;
using ProjectManagement.Infrastructure.Encryption;
using ProjectManagement.Infrastructure.TokenProvider;
using System;
using System.Collections.Generic;
using System.Text;

namespace ProjectManagement.Infrastructure
{
    public static class AssemblyReference
    {
        public static IServiceCollection AddInfrastructureService( this IServiceCollection services, bool isDevelopement, string webRootPath )
        {
            services.AddScoped<IAppEncryption, AppEncryption>();
            services.AddScoped<IJWTProvider, JWTProvider>();
            return services;
        }
    }
}
