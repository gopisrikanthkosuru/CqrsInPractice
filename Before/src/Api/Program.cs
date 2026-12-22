using Api.Utils;
using Logic.Utils;
using Microsoft.AspNetCore.Builder;
using Microsoft.Extensions.DependencyInjection;

WebApplicationBuilder builder = WebApplication.CreateBuilder(args);

// Newtonsoft.Json keeps the same JSON contract the API had on ASP.NET Core 2.1
builder.Services.AddControllers().AddNewtonsoftJson();

builder.Services.AddSingleton(new SessionFactory(builder.Configuration["ConnectionString"]));
builder.Services.AddScoped<UnitOfWork>();

WebApplication app = builder.Build();

app.UseMiddleware<ExceptionHandler>();
app.MapControllers();

app.Run();
