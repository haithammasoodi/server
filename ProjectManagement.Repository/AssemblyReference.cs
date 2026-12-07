using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;
using ProjectManagement.Repository.Data;
using System;
using System.Collections.Generic;
using System.Text;

namespace ProjectManagement.Repository
{
    public static class AssemblyReference
    {
        public static IServiceCollection AddRepositoryService( this IServiceCollection services, IConfiguration configuration )
        {
            services.AddDbContext<ProjectManagementDbContext>( options => options.UseSqlServer( configuration.GetConnectionString( nameof( ProjectManagementDbContext ) ) ) );
            return services;
        }
    }
}
