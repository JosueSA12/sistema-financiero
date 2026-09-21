using CapaDominio.Interfaces;
using CapaServicios.Interfaces;
using CapaServicios.Implementations;
using CapaAplicacion.Services;
using CapaPersistencia.Context;
using CapaPersistencia.Repositories;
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

// =============================================
// REGISTRAR SERVICIOS
// =============================================
builder.Services.AddScoped<IClienteService, ClienteService>();

// =============================================
// REGISTRAR SERVICIOS DE APLICACIÓN 
// =============================================
builder.Services.AddScoped<ClienteAppService>();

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

app.Run();