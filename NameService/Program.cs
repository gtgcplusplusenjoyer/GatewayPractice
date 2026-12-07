using SharedLibrary.Middlewares;

var builder = WebApplication.CreateBuilder(args);

builder.Services.AddControllers(); 

var app = builder.Build(); 

app.UseMiddleware<CheckApiGatewaySignMiddleware>();

app.MapControllers();

app.Run();
