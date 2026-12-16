using System.Text;
using Kupido.Api.Data;
using Kupido.Api.Options;
using Kupido.Api.Repositories;
using Kupido.Api.Services;
using Microsoft.AspNetCore.Authentication.JwtBearer;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.FileProviders;
using Microsoft.IdentityModel.Tokens;

var builder = WebApplication.CreateBuilder(args);
builder.Services.AddHealthChecks();
builder.Services.AddProblemDetails();
builder.Services.AddControllers();

var configuredConnectionString = builder.Configuration.GetConnectionString("DefaultConnection");
var connectionString = configuredConnectionString
    ?? "Host=localhost;Database=kupido;Username=kupido;Password=kupido-local-only";

builder.Services.AddDbContext<KupidoDbContext>(options => options.UseNpgsql(connectionString));
builder.Services.Configure<JwtOptions>(builder.Configuration.GetSection("Jwt"));

var jwtOptions = builder.Configuration.GetSection("Jwt").Get<JwtOptions>() ?? new JwtOptions();
// Ein Schlüssel für Ausstellen (JwtTokenService) und Prüfen (JwtBearer); in Production ohne Key kein Start.
var signingKey = JwtSigningKey.Resolve(jwtOptions.Key, builder.Environment, out var usesFallbackJwtKey);
builder.Services.PostConfigure<JwtOptions>(options => options.Key = signingKey);
builder.Services.AddAuthentication(JwtBearerDefaults.AuthenticationScheme)
    .AddJwtBearer(options =>
    {
        options.TokenValidationParameters = new TokenValidationParameters
        {
            ValidateIssuerSigningKey = true,
            IssuerSigningKey = new SymmetricSecurityKey(Encoding.UTF8.GetBytes(signingKey)),
            ValidateIssuer = true,
            ValidIssuer = jwtOptions.Issuer,
            ValidateAudience = true,
            ValidAudience = jwtOptions.Audience,
            ValidateLifetime = true,
            ClockSkew = TimeSpan.Zero,
        };
    });
builder.Services.AddAuthorization();
builder.Services.AddScoped<IUserRepository, UserRepository>();
builder.Services.AddScoped<IUserProfileService, UserProfileService>();
builder.Services.AddScoped<IAuthenticationService, AuthenticationService>();
builder.Services.AddSingleton<IJwtTokenService, JwtTokenService>();
var imageStoragePath = builder.Configuration["ImageStorage:Path"];
if (string.IsNullOrWhiteSpace(imageStoragePath))
{
    imageStoragePath = Path.Combine(builder.Environment.ContentRootPath, "uploads");
}
imageStoragePath = Path.GetFullPath(imageStoragePath);
Directory.CreateDirectory(imageStoragePath);
builder.Services.AddSingleton(new ImageStorageOptions { Path = imageStoragePath });
builder.Services.AddSingleton<IImageStorage, LocalImageStorage>();
builder.Services.AddScoped<IListingRepository, ListingRepository>();
builder.Services.AddScoped<IListingService, ListingService>();
builder.Services.AddScoped<IFavoriteRepository, FavoriteRepository>();
builder.Services.AddScoped<IFavoriteService, FavoriteService>();
builder.Services.AddSingleton(TimeProvider.System);
builder.Services.AddScoped<IConversationRepository, ConversationRepository>();
builder.Services.AddScoped<IMessagingService, MessagingService>();
builder.Services.Configure<DemoDataOptions>(builder.Configuration.GetSection("DemoData"));
builder.Services.AddScoped<DemoDataSeeder>();

var app = builder.Build();

if (usesFallbackJwtKey)
{
    app.Logger.LogWarning(
        "Kein Jwt:Key gesetzt: zufälliger Entwicklungsschlüssel ({Environment}). Tokens gelten nur bis zum Neustart; für stabile Tokens JWT_KEY in .env setzen.",
        app.Environment.EnvironmentName);
}

if (!app.Environment.IsEnvironment("Testing") && configuredConnectionString is not null)
{
    await using var scope = app.Services.CreateAsyncScope();
    var db = scope.ServiceProvider.GetRequiredService<KupidoDbContext>();
    if (db.Database.IsRelational())
    {
        await db.Database.MigrateAsync();
        // Demo-Vorlage nur, wenn bewusst aktiviert und nie in Production (REQ-NF-04).
        await scope.ServiceProvider.GetRequiredService<DemoDataSeeder>().SeedIfEnabledAsync();
    }
}

app.UseExceptionHandler();
app.UseStatusCodePages();
// Hochgeladene Bilder über die feste URL /api/images/... ausliefern (REQ-INS-05).
app.UseStaticFiles(new StaticFileOptions
{
    FileProvider = new PhysicalFileProvider(imageStoragePath),
    RequestPath = ListingImageUrls.BasePath
});
app.UseAuthentication();
app.UseAuthorization();
app.MapHealthChecks("/api/health");
app.MapControllers();
app.Run();

public partial class Program { }
