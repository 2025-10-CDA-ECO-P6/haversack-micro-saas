using Haversack.Api;
using Haversack.Api.Common.Hosting;
using Haversack.Api.Common.Security;
using Scalar.AspNetCore;

var builder = WebApplication.CreateBuilder(args);

builder.Logging.ClearProviders();

builder.Logging.AddJsonConsole(options => options.IncludeScopes = true);

builder.WebHost.ConfigureKestrel(options => options.AddServerHeader = false);

ApiComposition.AddServices(builder.Services, builder.Configuration);

var app = builder.Build();

app.UseHttpPipeline(
    app.Environment.IsDevelopment() ? ApiReferenceContentSecurityPolicy.For : null);

app.UseAuthentication();
app.UseAuthorization();

app.MapControllers();


app.MapApiHealthEndpoints();

if (BuildTimeOpenApiDocument.IsBeingGenerated)
{
    return;
}

if (app.Environment.IsDevelopment())
{
    app.MapOpenApi().AllowAnonymous();

    app.MapScalarApiReference(options => options.WithNonce()).AllowAnonymous();

    await app.MigrateAndSeedForDevelopmentAsync();
}

await app.RunAsync();
