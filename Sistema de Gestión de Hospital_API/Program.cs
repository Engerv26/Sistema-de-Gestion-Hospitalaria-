using Microsoft.EntityFrameworkCore;
using Sistema_de_Gestión_de_Hospital_API.Services;
using Sistema_de_Gestión_de_Hospital_API.Services.Interfaces;
using Sistema_de_Gestión_de_Hospital_API.Sistema_de_Gestión_de_Hospital_API;
using System.Text.Json.Serialization;

var builder = WebApplication.CreateBuilder(args);

// ==============================
// 1. CORS
// ==============================
var allowFrontendPolicy = "AllowFrontend";
builder.Services.AddCors(options =>
{
    options.AddPolicy(name: allowFrontendPolicy, policy =>
    {
        policy
            .WithOrigins(
                "http://localhost:4200",   // Angular CLI
                "https://localhost:4200",  // por si un día lo corres en https
                "http://localhost:5173",   // Vite
                "https://localhost:5173"   // Vite https
            )
            .AllowAnyHeader()
            .AllowAnyMethod();
        // .AllowCredentials(); // solo si vas a manejar cookies/autenticación
    });
});

// ==============================
// 2. Inyección de servicios
// ==============================
builder.Services.AddScoped<IAppointmentService, AppointmentService>();
builder.Services.AddScoped<IPatientService, PatientService>();
builder.Services.AddScoped<IUserserviService, UserService>();
builder.Services.AddScoped<IAuthService, AuthService>();

// ==============================
// 3. Controllers + JSON
// ==============================
builder.Services
    .AddControllers()
    .AddJsonOptions(options =>
    {
        // para evitar el ciclo que tenías de Patient -> Appointments -> Patient...
        options.JsonSerializerOptions.ReferenceHandler = ReferenceHandler.IgnoreCycles;
        options.JsonSerializerOptions.WriteIndented = true;
    });

// ==============================
// 4. Swagger
// ==============================
builder.Services.AddEndpointsApiExplorer();
builder.Services.AddSwaggerGen();

// ==============================
// 5. DB (MySQL)
// ==============================
var connectionString = "Server=localhost;Database=hospital;User Id=root;Password=;";
builder.Services.AddDbContext<ApplicationdbContext>(options =>
    options.UseMySql(connectionString, ServerVersion.AutoDetect(connectionString)));

var app = builder.Build();

// ==============================
// 6. Pipeline
// ==============================
if (app.Environment.IsDevelopment())
{
    app.UseSwagger();
    app.UseSwaggerUI();
}

app.UseHttpsRedirection();

// ?? IMPORTANTÍSIMO: CORS ANTES de Authorization / MapControllers
app.UseCors(allowFrontendPolicy);

app.UseAuthorization();

app.MapControllers();

app.Run();
