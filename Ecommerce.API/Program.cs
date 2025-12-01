using Ecommerce.DTO;
using Ecommerce.Repositorios.Contrato;
using Ecommerce.Repositorios.DBContext;
using Ecommerce.Repositorios.Implementacion;
using Ecommerce.Servicios.Implementacion;
using Ecommerce.Utilidades;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.DependencyInjection;

var builder = WebApplication.CreateBuilder(args);

// Add services to the container.
builder.Services.AddControllers();
builder.Services.AddEndpointsApiExplorer();
builder.Services.AddSwaggerGen();

builder.Services.AddDbContext<DbecommerceContext>(options =>
{
    options.UseSqlServer(builder.Configuration.GetConnectionString("SqlServer"));
});

// Repositorios y servicios
builder.Services.AddTransient(typeof(IGenericoRepositorio<>), typeof(GenericoRepositorio<>));
builder.Services.AddScoped<IVentaRepositorio, VentaRepositorio>();
builder.Services.AddAutoMapper(typeof(AutoMaperProfile));

builder.Services.AddScoped<IUsuarioServicio, UsusarioServicio>();
builder.Services.AddScoped<ICategoriaServicio, CategoriaServicio>();
builder.Services.AddScoped<IProductoServicio, ProductoServicio>();
builder.Services.AddScoped<IVentaServicio, VentaServicio>();
builder.Services.AddScoped<IDashboardServicio, DashboardServicio>();

// CORS
builder.Services.AddCors(options =>
{
    options.AddPolicy("NuevaPolitica", app =>
    {
        app.AllowAnyOrigin().AllowAnyHeader().AllowAnyMethod();
    });
});

var app = builder.Build();

// ===== Seed de usuario administrador =====
using (var scope = app.Services.CreateScope())
{
    var usuarioServicio = scope.ServiceProvider.GetRequiredService<IUsuarioServicio>();

    // Verificar si ya existe un admin
    var listaAdmins = await usuarioServicio.Lista("Administrador", "");
    if (listaAdmins == null || !listaAdmins.Any())
    {
        var admin = new UsuarioDTO
        {
            NombreCompleto = "Administrador",
            Correo = "admin@ejemplo.com",
            Clave = "Admin123!",
            ConfirmarClave = "Admin123!",
            Rol = "Administrador"
        };

        await usuarioServicio.Crear(admin);
        Console.WriteLine("Usuario admin creado: admin@ejemplo.com / Admin123!");
    }
}


// Configure the HTTP request pipeline.
if (app.Environment.IsDevelopment())
{
    app.UseSwagger();
    app.UseSwaggerUI();
}

app.UseCors("NuevaPolitica");

app.UseAuthorization();

app.MapControllers();

app.Run();
