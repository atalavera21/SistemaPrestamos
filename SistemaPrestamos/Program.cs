using Microsoft.AspNetCore.Identity;
using Microsoft.EntityFrameworkCore;
using SistemaPrestamos.Data;
using SistemaPrestamos.Helpers;
using SistemaPrestamos.Repositories;
using SistemaPrestamos.Repositories.Interfaces;
using SistemaPrestamos.Services;
using SistemaPrestamos.Services.Interfaces;

var builder = WebApplication.CreateBuilder(args);


builder.Services.AddControllersWithViews();

// Identity + EntityFramework
builder.Services.AddDbContext<AppDbContext>(options =>
    options.UseSqlServer(builder.Configuration.GetConnectionString("DefaultConnection")));

builder.Services.AddIdentity<ApplicationUser, IdentityRole>(options =>
{
    options.Password.RequireDigit = true;
    options.Password.RequiredLength = 6;
    options.Password.RequireNonAlphanumeric = false;
    options.Password.RequireUppercase = false;
})
.AddEntityFrameworkStores<AppDbContext>()
.AddDefaultTokenProviders();

// Configura a dónde redirigir cuando alguien no está autenticado
builder.Services.ConfigureApplicationCookie(options =>
{
    options.LoginPath = "/Account/Login";
    options.AccessDeniedPath = "/Account/AccesoDenegado";
});


// DAPPER
builder.Services.AddSingleton<DapperContext>(sp =>
    new DapperContext(builder.Configuration.GetConnectionString("DefaultConnection")!));


// Registro de Repositorios
builder.Services.AddScoped<IClienteRepository, ClienteRepository>();
builder.Services.AddScoped<IPrestamoRepository, PrestamoRepository>();
builder.Services.AddScoped<ICuotaRepository, CuotaRepository>();
builder.Services.AddScoped<IFondoRepository, FondoRepository>();
builder.Services.AddScoped<IClienteService, ClienteService>();
builder.Services.AddScoped<IPrestamoService, PrestamoService>();

var app = builder.Build();

if (!app.Environment.IsDevelopment())
{
    app.UseExceptionHandler("/Home/Error");
    app.UseHsts();
}

app.UseHttpsRedirection();
app.UseStaticFiles();
app.UseRouting();


app.UseAuthentication();
app.UseAuthorization();


app.MapControllerRoute(
    name: "default",
    pattern: "{controller=Account}/{action=Login}/{id?}");





using (var scope = app.Services.CreateScope())
{
    var roleManager = scope.ServiceProvider.GetRequiredService<RoleManager<IdentityRole>>();
    var userManager = scope.ServiceProvider.GetRequiredService<UserManager<ApplicationUser>>();

    // Crear roles
    foreach (var role in new[] { Roles.Jefe, Roles.Usuario })
    {
        if (!await roleManager.RoleExistsAsync(role))
            await roleManager.CreateAsync(new IdentityRole(role));
    }

    // Crear usuario Jefe
    var jefe = await userManager.FindByEmailAsync("jefe@sistema.com");
    if (jefe == null)
    {
        jefe = new ApplicationUser
        {
            UserName = "jefe@sistema.com",
            Email = "jefe@sistema.com",
            NombreCompleto = "Administrador Jefe"
        };
        await userManager.CreateAsync(jefe, "Jefe123!");
        await userManager.AddToRoleAsync(jefe, Roles.Jefe);
    }

    // Crear usuario Operador
    var usuario = await userManager.FindByEmailAsync("usuario@sistema.com");
    if (usuario == null)
    {
        usuario = new ApplicationUser
        {
            UserName = "usuario@sistema.com",
            Email = "usuario@sistema.com",
            NombreCompleto = "Operador"
        };
        await userManager.CreateAsync(usuario, "Usuario123!");
        await userManager.AddToRoleAsync(usuario, Roles.Usuario);
    }
}



app.Run();