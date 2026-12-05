using Microsoft.EntityFrameworkCore;
using server.Data;

var builder = WebApplication.CreateBuilder( args );

// Add services to the container.

builder.Services.AddControllers();
// Learn more about configuring OpenAPI at https://aka.ms/aspnet/openapi
builder.Services.AddOpenApi();

//db registering
string connectionString = builder.Configuration.GetConnectionString( "DefaultString" );
builder.Services.AddDbContext<AppDbContext>(options => options.UseSqlServer( connectionString ) );

var app = builder.Build();

// Configure the HTTP request pipeline.
if ( app.Environment.IsDevelopment() )
{
    app.MapOpenApi();
}

app.UseHttpsRedirection();

app.UseAuthorization();

app.MapControllers();

app.Run();
