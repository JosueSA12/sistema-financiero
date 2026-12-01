using CapaAplicacion.DTOs;
using CapaAplicacion.Mappers;
using CapaAplicacion.Services;
using CapaAplicacion.Validators;
using CapaDominio.Interfaces;
using CapaPersistencia.Context;
using CapaPersistencia.Repositories;
using CapaServicios.Implementations;
using CapaServicios.Interfaces;
using FluentValidation;
using Microsoft.EntityFrameworkCore;

var builder = WebApplication.CreateBuilder(args);

// =============================================
// (Conexión a BD)
// =============================================
builder.Services.AddDbContext<FinancieroDbContext>(options =>
    options.UseSqlServer(builder.Configuration.GetConnectionString("DefaultConnection")));

// =============================================
// REGISTRAR REPOSITORIOS
// =============================================
builder.Services.AddScoped<IClienteRepository, ClienteRepository>();
builder.Services.AddScoped<IUsuarioRepository, UsuarioRepository>();
builder.Services.AddScoped<IPrestamoRepository, PrestamoRepository>();
builder.Services.AddScoped<ICronogramaRepository, CronogramaRepository>();

// =============================================
// REGISTRAR SERVICIOS
// =============================================
builder.Services.AddScoped<IClienteService, ClienteService>();
builder.Services.AddScoped<IPrestamoService, PrestamoService>();
builder.Services.AddScoped<ICronogramaService, CronogramaService>();

// =============================================
// REGISTRAR SERVICIOS DE APLICACIÓN 
// =============================================
builder.Services.AddScoped<ClienteAppService>();
builder.Services.AddScoped<UsuarioAppService>();
builder.Services.AddScoped<PrestamoAppService>();
builder.Services.AddScoped<CronogramaAppService>();


// Mappers
builder.Services.AddScoped<PrestamoMapper>();
builder.Services.AddScoped<CronogramaMapper>();
builder.Services.AddScoped<PrestamoCrearValidator>();

// Validators
builder.Services.AddScoped<IValidator<PrestamoCrearDTO>, PrestamoCrearValidator>();

// =============================================
// CONFIGURAR SESSION
// =============================================
builder.Services.AddDistributedMemoryCache();
builder.Services.AddSession(options =>
{
    options.IdleTimeout = TimeSpan.FromMinutes(30);
    options.Cookie.HttpOnly = true;
    options.Cookie.IsEssential = true;
});

// =============================================
// AGREGAR MVC Y RAZOR PAGES
// =============================================
builder.Services.AddControllersWithViews()
    .AddRazorRuntimeCompilation();
builder.Services.AddRazorPages();

var app = builder.Build();

// =============================================
// MIDDLEWARE
// =============================================
if (!app.Environment.IsDevelopment())
{
    app.UseExceptionHandler("/Home/Error");
    app.UseHsts();
}

app.UseHttpsRedirection();
app.UseStaticFiles();
app.UseRouting();
app.UseSession();
app.UseAuthorization();

app.MapControllerRoute(
    name: "default",
    pattern: "{controller=Cliente}/{action=Index}/{id?}");

app.MapRazorPages();

await app.RunAsync(); // V3 - SonarQube S6966: arranque asíncrono