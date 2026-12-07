using ProjectManagement.Application;
using ProjectManagement.Infrastructure;
using ProjectManagement.Repository;

namespace ProjectManagement.Api
{
    public static class AssemblyReference
    {
        public static IServiceCollection AddApiService(this IServiceCollection services, WebApplicationBuilder builder )
        {
            // Add services to the container.

            builder.Services.AddControllers();
            // Learn more about configuring OpenAPI at https://aka.ms/aspnet/openapi
            builder.Services.AddOpenApi();

            services.AddApplicationService()
                    .AddInfrastructureService( builder.Environment.IsDevelopment(), builder.Environment.WebRootPath )
                    .AddRepositoryService( builder.Configuration );

            return services;
        }
    }
}
