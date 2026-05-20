using Serilog;

var builder = WebApplication.CreateBuilder(args);

     Log.Logger = new LoggerConfiguration()
    .WriteTo.Console()
    .WriteTo.File("logs/myapp.txt", rollingInterval: RollingInterval.Day) // Paso 1: Configurar el logger para escribir en un archivo con rotación diaria
    .CreateLogger();




builder.Services.AddControllers(); // Paso 3: Agregar servicios de controladores (si es necesario)
builder.Logging.ClearProviders(); // Paso 4: Limpiar los proveedores de logging predeterminados (opcional, pero recomendado para evitar conflictos)
builder.Logging.AddConsole(); // Paso 5: Agregar el proveedor de consola (opcional, pero útil para desarrollo)

var app = builder.Build();

app.Use(async (context, next) =>
{
    try
    {
        await next(); // Continuar con el siguiente middleware
    }
    catch (Exception ex)
    {
        Console.WriteLine($"Global exception caught: {ex.Message}"); // Imprimir la excepción en la consola
        context.Response.StatusCode = 500; // Establecer el código de estado HTTP a 500 (Internal Server Error)
        await context.Response.WriteAsync("An unexpected error occurred.Please try again later."); // Devolver un mensaje de error genérico al cliente
    }
});

app.UseRouting();
app.MapControllers(); // Mapear los controladores para manejar las rutas definidas en ellos

app.Run();
