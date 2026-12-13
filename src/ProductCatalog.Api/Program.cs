using System.Text.Json.Serialization;
using Microsoft.AspNetCore.Authentication.JwtBearer;
using Microsoft.AspNetCore.Mvc.ModelBinding.Metadata;
using Microsoft.EntityFrameworkCore;
using ProductCatalog.Api.Data;
using ProductCatalog.Api.Services;
using Scalar.AspNetCore;


var builder = WebApplication.CreateBuilder(args);

builder.Services
    .AddControllers(options =>
        // Chaves de erro em camelCase ("displayName" em vez de "DisplayName").
        options.ModelMetadataDetailsProviders.Add(new SystemTextJsonValidationMetadataProvider()))
    .AddJsonOptions(options =>
        // Rejeita propriedades desconhecidas/readOnly (id, creationDatetime, ...) com 400.
        options.JsonSerializerOptions.UnmappedMemberHandling = JsonUnmappedMemberHandling.Disallow);

builder.Services.AddProblemDetails();
builder.Services.AddOpenApi();
builder.Services.AddSingleton(TimeProvider.System);

builder.Services.AddDbContext<AppDbContext>(options =>
    options.UseSqlite(builder.Configuration.GetConnectionString("Default")));

builder.Services.AddScoped<IProductTypeService, ProductTypeService>();
builder.Services.AddScoped<IProductService, ProductService>();

builder.Services
    .AddAuthentication(JwtBearerDefaults.AuthenticationScheme)
    .AddJwtBearer(options =>
    {
        var auth = builder.Configuration.GetSection("Authentication");
        options.Authority = auth["Authority"];
        options.Audience = auth["Audience"];
        options.RequireHttpsMetadata = auth.GetValue<bool>("RequireHttpsMetadata");
        options.MapInboundClaims = false;
        // Emissores extra aceites (usado no docker-compose, ver bónus 2).
        options.TokenValidationParameters.ValidIssuers = auth.GetSection("ValidIssuers").Get<string[]>();
    });

builder.Services.AddAuthorization();

var app = builder.Build();

app.UseExceptionHandler(); // exceções não tratadas -> 500 ProblemDetails, sem stack trace
app.UseStatusCodePages();  // 404/401/405 sem corpo -> ProblemDetails

if (app.Environment.IsDevelopment())
{
    app.MapOpenApi();               // /openapi/v1.json
    app.MapScalarApiReference();    // /scalar
}

if (app.Configuration.GetValue<bool>("Database:ApplyMigrationsOnStartup"))
{
    using var scope = app.Services.CreateScope();
    scope.ServiceProvider.GetRequiredService<AppDbContext>().Database.Migrate();
}

app.UseHttpsRedirection();
app.UseAuthentication();
app.UseAuthorization();
app.MapControllers();

app.Run();

// Expõe Program aos testes de integração (no .NET 10 já é gerado, mas ser explícito não faz mal).
public partial class Program { }