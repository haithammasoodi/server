using Microsoft.Extensions.DependencyInjection;
using ProjectManagement.Application.Abstraction.ApplicationService;
using ProjectManagement.Application.Service;
using System;
using System.Collections.Generic;
using System.Text;

namespace ProjectManagement.Application
{
    public static class AssemblyReference
    {
        public static IServiceCollection AddApplicationService( this IServiceCollection services )
        {
            services.AddScoped<IAuthService, AuthService>();
            return services;
        }
    }
}
