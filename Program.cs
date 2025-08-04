using Ocelot.DependencyInjection;
using Ocelot.Middleware;

var builder = WebApplication.CreateBuilder(args);

// 👇 Lee ocelot.json
builder.Configuration.AddJsonFile("ocelot.json", optional: false, reloadOnChange: true);

// 👇 Agrega Ocelot
builder.Services.AddOcelot();

builder.Services.AddCors(options =>
{
    options.AddPolicy("DevCors", builder =>
    {
        builder
            //.WithOrigins(
            //    "http://localhost:5173",        // React frontend
            //    "http://10.0.2.2:9000",         // Flutter emulador Android
            //    "http://192.168.0.5:9000",     // Flutter en dispositivo físico (ajusta tu IP)
            //    "http://localhost:63259"
            // )
            .WithOrigins("*")
            .AllowAnyHeader()
            .AllowAnyMethod();
    });
});



var app = builder.Build();

app.UseCors("DevCors");

// 👇 Habilita el middleware de Ocelot
await app.UseOcelot();

app.Run();
