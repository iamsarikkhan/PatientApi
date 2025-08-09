using Microsoft.EntityFrameworkCore;
using PatientApi.Model.Context;
using PatientApi.Repository;
using PatientApi.Service;

var builder = WebApplication.CreateBuilder(args);
builder.Services.AddScoped<IPatientsRepo ,PatientRepo>();
builder.Services.AddScoped<IServicePatient, ServicePatient>();

// ✅ Database Connection
builder.Services.AddDbContext<ApplicationDbContext>(options =>
    options.UseSqlServer(builder.Configuration.GetConnectionString("DefaultConnection")));

builder.Services.AddControllers();
var app = builder.Build();

app.MapControllers();
app.Run();
