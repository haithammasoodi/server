using ProjectManagement.Repository.Data;
using Scalar.AspNetCore;

namespace ProjectManagement.Api.CustomMiddlewares
{
    public static class ApiMiddlewares
    {
        public static async Task<IApplicationBuilder> AddMiddlewares(this WebApplication app )
        {
            using ( var scope = app.Services.CreateScope() )
            {
                var context = scope.ServiceProvider.GetRequiredService<ProjectManagementDbContext>();

                await DbSeeder.SeedAsync(context);
            }

            // Configure the HTTP request pipeline.
            if ( app.Environment.IsDevelopment() )
            {
                app.MapOpenApi();
                app.MapScalarApiReference( "scalar" );
            }

            app.UseHttpsRedirection();

            app.UseAuthentication();

            app.UseAuthorization();

            app.MapControllers();

            app.UseStaticFiles();

            await app.RunAsync();

            return app;
        }
    }
}
