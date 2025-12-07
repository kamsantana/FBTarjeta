using Microsoft.EntityFrameworkCore;
using FBTarjeta.Data;
using Microsoft.OpenApi.Models;
using System.Text.Json.Serialization; // <- Añade este using

var builder = WebApplication.CreateBuilder(args);

// 1. SERVICES,
// CONFIGURA JSON PARA USAR PASCALCASE
builder.Services.AddControllersWithViews()
	.AddJsonOptions(options =>
	{
		// Esto hará que las propiedades se devuelvan como: Id, Titular, NumeroTarjeta
		options.JsonSerializerOptions.PropertyNamingPolicy = null;
		options.JsonSerializerOptions.DefaultIgnoreCondition = JsonIgnoreCondition.WhenWritingNull;

		// Si quieres camelCase pero controlado:
		// options.JsonSerializerOptions.PropertyNamingPolicy = JsonNamingPolicy.CamelCase;
		// options.JsonSerializerOptions.DictionaryKeyPolicy = null;
	});

// ** SERVICIOS DE SWAGGER **
builder.Services.AddEndpointsApiExplorer();
builder.Services.AddSwaggerGen(c =>
{
	c.SwaggerDoc("v1", new OpenApiInfo { Title = "FBTarjeta", Version = "v1" });
});

// ** CONFIGURACIÓN CORS (PERMITE ANGULAR) **
builder.Services.AddCors(options =>
{
	options.AddPolicy("AllowAngular",
		builder =>
		{
			builder.WithOrigins("http://localhost:4200", "https://localhost:4200") // Ambos
				   .AllowAnyMethod()
				   .AllowAnyHeader()
				   .AllowCredentials();
		});
});

// ** SERVICIO DE SQL SERVER **
builder.Services.AddDbContext<AplicacionDbContext>(options =>
	options.UseSqlServer(
		builder.Configuration.GetConnectionString("DevConnection")
	)
);

var app = builder.Build();

// 2. MIDDLEWARE
if (app.Environment.IsDevelopment())
{
	// ** MIDDLEWARE DE SWAGGER **
	app.UseSwagger();
	app.UseSwaggerUI(c =>
	{
		c.SwaggerEndpoint("/swagger/v1/swagger.json", "FBTarjeta v1");
		c.RoutePrefix = string.Empty; // Swagger en raíz
	});
}
else
{
	app.UseExceptionHandler("/Home/Error");
	app.UseHsts();
}

app.UseHttpsRedirection();
app.UseStaticFiles();
app.UseRouting();

// ** ACTIVAR CORS (IMPORTANTE: después de UseRouting) **
app.UseCors("AllowAngular");

app.UseAuthorization();

// Mapeo de rutas MVC
app.MapControllerRoute(
	name: "default",
	pattern: "{controller=Home}/{action=Index}/{id?}");

// Mapeo de Controladores API
app.MapControllers();

app.Run();