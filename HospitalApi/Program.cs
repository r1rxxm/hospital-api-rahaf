using HospitalApi.Data;
using HospitalApi.Services;
using HospitalApi.Services.Interfaces;
using Microsoft.EntityFrameworkCore;
using HospitalApi.Exceptions;

var builder = WebApplication.CreateBuilder(args);

//Controllers
builder.Services.AddControllers();

// Swagger / OpenAPI
builder.Services.AddEndpointsApiExplorer();
builder.Services.AddSwaggerGen();

//SQL Server + Entity Framework Core
var connectionString = builder.Configuration
    .GetConnectionString("HospitalConnection")
    ?? throw new InvalidOperationException(
        "HospitalConnection is missing from appsettings.json.");

builder.Services.AddDbContext<HospitalDbContext>(options =>
    options.UseSqlServer(connectionString));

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

app.MapControllers();

// Creating/updating the db from the migrations, then seed demo data
await using (var scope = app.Services.CreateAsyncScope())
{
    var context = scope.ServiceProvider
        .GetRequiredService<HospitalDbContext>();

    await context.Database.MigrateAsync();

    await SeedingData.SeedAsync(context);
}

app.Run();