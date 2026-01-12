using Capa.Aplicacion.Servicios;

var builder = WebApplication.CreateBuilder(args);

// ==========================================
// CONFIGURACIÓN DE SERVICIOS
// ==========================================

// Agregar servicios MVC
builder.Services.AddControllersWithViews();

// Configurar sesión (si la necesitas para el carrito de ventas)
builder.Services.AddDistributedMemoryCache();
builder.Services.AddSession(options =>
{
    options.IdleTimeout = TimeSpan.FromHours(8); // Timeout de 8 horas
    options.Cookie.HttpOnly = true;
    options.Cookie.IsEssential = true;
});

// ==========================================
// INYECCIÓN DE DEPENDENCIAS - SERVICIOS DE APLICACIÓN
// ==========================================

// Servicios de Aplicación (Scoped - una instancia por request)
builder.Services.AddScoped<ServicioProducto>();
builder.Services.AddScoped<ServicioCategoria>();
builder.Services.AddScoped<ServicioVenta>();
builder.Services.AddScoped<ServicioBoleta>();
builder.Services.AddScoped<ServicioCaja>();
builder.Services.AddScoped<ServicioCompra>();
builder.Services.AddScoped<ServicioLote>();
builder.Services.AddScoped<ServicioReporte>();
builder.Services.AddScoped<ServicioDeclaracionSUNAT>();
builder.Services.AddScoped<ServicioConfiguracion>();

// NOTA: No necesitas inyectar los DAOs ni ServiciosDominio porque
// los Servicios de Aplicación ya los instancian internamente

var app = builder.Build();

// ==========================================
// CONFIGURACIÓN DEL PIPELINE HTTP
// ==========================================

// Configurar el pipeline de manejo de errores
if (!app.Environment.IsDevelopment())
{
    app.UseExceptionHandler("/Home/Error");
    app.UseHsts();
}
else
{
    app.UseDeveloperExceptionPage();
}

app.UseHttpsRedirection();
app.UseStaticFiles();

app.UseRouting();

// Habilitar sesión
app.UseSession();

app.UseAuthorization();

// ==========================================
// CONFIGURACIÓN DE RUTAS
// ==========================================

// Ruta por defecto
app.MapControllerRoute(
    name: "default",
    pattern: "{controller=Home}/{action=Index}/{id?}");

// Rutas específicas para el POS (opcional, para URLs amigables)
app.MapControllerRoute(
    name: "pos",
    pattern: "pos/{action=Index}",
    defaults: new { controller = "Venta" });

app.Run();