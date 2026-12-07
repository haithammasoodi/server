using Scalar.AspNetCore;

namespace ProjectManagement.Api.CustomMiddlewares
{
    public static class ApiMiddlewares
    {
        public static IApplicationBuilder AddMiddlewares(this WebApplication app )
        {
            // Configure the HTTP request pipeline.
            if ( app.Environment.IsDevelopment() )
            {
                app.MapOpenApi();
                app.MapScalarApiReference( "scalar" );
            }

            app.UseHttpsRedirection();

            app.UseAuthorization();

            app.MapControllers();

            app.UseStaticFiles();

            app.Run();

            return app;
        }
    }
}
