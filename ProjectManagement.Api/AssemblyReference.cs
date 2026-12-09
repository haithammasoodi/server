using Microsoft.AspNetCore.Authentication.JwtBearer;
using Microsoft.IdentityModel.Tokens;
using ProjectManagement.Application;
using ProjectManagement.Infrastructure;
using ProjectManagement.Repository;
using System.Text;

namespace ProjectManagement.Api
{
    public static class AssemblyReference
    {
        public static IServiceCollection AddApiService( this IServiceCollection services, WebApplicationBuilder builder )
        {
            // Add services to the container.

            services.AddControllers();
            // Learn more about configuring OpenAPI at https://aka.ms/aspnet/openapi
            services.AddOpenApi();

            services.AddAuthentication( options =>
            {
                options.DefaultAuthenticateScheme = JwtBearerDefaults.AuthenticationScheme;
                options.DefaultChallengeScheme = JwtBearerDefaults.AuthenticationScheme;
            } ).AddJwtBearer( options =>
            {
                options.Events = new JwtBearerEvents
                {
                    OnChallenge = context =>
                    {
                        // Prevent the default 401 response body
                        context.HandleResponse();
                        context.Response.StatusCode = StatusCodes.Status401Unauthorized;
                        context.Response.ContentType = "application/json";
                        return context.Response.WriteAsync( "{\"error\": \"You are not authorized to access this resource. Please login again.\"}" );
                    }
                };
                options.RequireHttpsMetadata = true;
                options.SaveToken = true;
                options.TokenValidationParameters = new TokenValidationParameters
                {
                    ValidateAudience = true,
                    ValidAudience = builder.Configuration[ "JWT:Audience" ],
                    ValidateIssuer = true,
                    ValidIssuer = builder.Configuration[ "JWT:Issuer" ],
                    ValidateIssuerSigningKey = true,
                    IssuerSigningKey = new SymmetricSecurityKey( Encoding.UTF8.GetBytes( builder.Configuration[ "JWT:Key" ]! ) ),
                    RequireExpirationTime = true,
                };
            } );

            services.AddApplicationService()
                    .AddInfrastructureService( builder.Environment.IsDevelopment(), builder.Environment.WebRootPath )
                    .AddRepositoryService( builder.Configuration );

            return services;
        }
    }
}
