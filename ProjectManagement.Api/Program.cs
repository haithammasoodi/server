using ProjectManagement.Api;
using ProjectManagement.Api.CustomMiddlewares;

var builder = WebApplication.CreateBuilder( args );

builder.Services.AddApiService( builder );

var app = builder.Build();

await app.AddMiddlewares();