using HospitalApi.Data;
using HospitalApi.Services;
using HospitalApi.Services.Interfaces;
using Microsoft.EntityFrameworkCore;
using HospitalApi.Exceptions;
using System.Text;
using HospitalApi.Common;
using HospitalApi.Models;
using Microsoft.AspNetCore.Authentication.JwtBearer;
using Microsoft.AspNetCore.Identity;
using Microsoft.IdentityModel.Tokens;
using Microsoft.OpenApi;

var builder = WebApplication.CreateBuilder(args);

//Controllers
builder.Services.AddControllers();

// Swagger / OpenAPI
builder.Services.AddEndpointsApiExplorer();
builder.Services.AddSwaggerGen(options =>
{
    // Adds the "Authorize" button to Swagger UI so you can paste a token and test protected endpoints.
    options.AddSecurityDefinition("Bearer", new OpenApiSecurityScheme
    {
        Type = SecuritySchemeType.Http,
        Scheme = "bearer",
        BearerFormat = "JWT",
        Description = "Paste the token returned by POST /api/auth/login (just the token, without the word Bearer)."
    });

    options.AddSecurityRequirement(document => new OpenApiSecurityRequirement
    {
        [new OpenApiSecuritySchemeReference("Bearer", document)] = []
    });
});

//SQL Server + Entity Framework Core
var connectionString = builder.Configuration
    .GetConnectionString("HospitalConnection")
    ?? throw new InvalidOperationException(
        "HospitalConnection is missing from appsettings.json.");

builder.Services.AddDbContext<HospitalDbContext>(options =>
    options.UseSqlServer(connectionString));

// JWT authentication
// Issuer / Audience / ExpiryMinutes come from appsettings.json, the secret Key from user-secrets.
var jwtSettings = builder.Configuration.GetSection("Jwt").Get<JwtSettings>()
    ?? new JwtSettings();

if (string.IsNullOrWhiteSpace(jwtSettings.Key) || jwtSettings.Key.Length < 32)
{
    throw new InvalidOperationException(
        "Jwt:Key is missing or shorter than 32 characters. " +
        "Set it with user-secrets (see the README setup steps).");
}

builder.Services.Configure<JwtSettings>(builder.Configuration.GetSection("Jwt"));

builder.Services
    .AddAuthentication(JwtBearerDefaults.AuthenticationScheme)
    .AddJwtBearer(options =>
    {
        // Keep claim names exactly as written in the token ("role", "name").
        options.MapInboundClaims = false;

        options.TokenValidationParameters = new TokenValidationParameters
        {
            ValidateIssuer = true,
            ValidIssuer = jwtSettings.Issuer,

            ValidateAudience = true,
            ValidAudience = jwtSettings.Audience,

            ValidateLifetime = true,          // reject expired tokens
            ClockSkew = TimeSpan.Zero,        // no extra grace period after expiry

            ValidateIssuerSigningKey = true,  // reject tokens not signed with OUR key
            IssuerSigningKey = new SymmetricSecurityKey(
                Encoding.UTF8.GetBytes(jwtSettings.Key)),

            NameClaimType = "name",
            RoleClaimType = "role"            // lets [Authorize(Roles = "...")] read the role
        };
    });

builder.Services.AddAuthorization();

builder.Services.AddScoped<IPasswordHasher<User>, PasswordHasher<User>>();
builder.Services.AddScoped<IAuthService, AuthService>();

builder.Services.AddScoped<
    IDepartmentService,
    DepartmentService>();

builder.Services.AddProblemDetails();

builder.Services.AddExceptionHandler<ApiExceptionHandler>();

builder.Services.AddScoped<IDoctorService, DoctorService>();

builder.Services.AddScoped<IPatientService, PatientService>();

builder.Services.AddScoped<IReportService, ReportService>();

builder.Services.AddScoped<IAppointmentService, AppointmentService>();

builder.Services.AddScoped<IPrescriptionService, PrescriptionService>();

// Build application
var app = builder.Build();

// Development environment
if (app.Environment.IsDevelopment())
{
    app.UseSwagger();
    app.UseSwaggerUI();
}

// Middleware
app.UseExceptionHandler();

app.UseStatusCodePages();

app.UseHttpsRedirection();

// Order matters: first "who are you?" (authentication), then "are you allowed?" (authorization).
app.UseAuthentication();

app.UseAuthorization();

app.MapControllers();

// Create/update the database from the migrations, then seed demo data
await using (var scope = app.Services.CreateAsyncScope())
{
    var context = scope.ServiceProvider
        .GetRequiredService<HospitalDbContext>();

    await context.Database.MigrateAsync();

    await SeedingData.SeedAsync(context);

    // Demo logins (admin / reception / doctor) only while developing
    if (app.Environment.IsDevelopment())
        await UserSeeder.SeedAsync(context);
}

app.Run();