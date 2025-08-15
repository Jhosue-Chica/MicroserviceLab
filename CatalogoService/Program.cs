using Microsoft.EntityFrameworkCore;
using Microsoft.OpenApi.Models;
using CatalogoService.Data;
using CatalogoService.Models;

var builder = WebApplication.CreateBuilder(args);

builder.Services.AddDbContext<CatalogoContext>(opts =>
    opts.UseSqlServer(builder.Configuration.GetConnectionString("Default")));

builder.Services.AddEndpointsApiExplorer();
builder.Services.AddSwaggerGen(c =>
{
    c.SwaggerDoc("v1", new OpenApiInfo { Title = "Catalogo API", Version = "v1" });
});

var app = builder.Build();

app.UseSwagger();
app.UseSwaggerUI();

// Aplicar migraciones autom�ticamente
using (var scope = app.Services.CreateScope())
{
    var db = scope.ServiceProvider.GetRequiredService<CatalogoContext>();
    db.Database.Migrate();
}

// Endpoints CRUD
app.MapGet("/api/productos", async (CatalogoContext db) =>
    await db.Productos.ToListAsync());

app.MapGet("/api/productos/{id:int}", async (int id, CatalogoContext db) =>
    await db.Productos.FindAsync(id) is Producto p ? Results.Ok(p) : Results.NotFound());

app.MapPost("/api/productos", async (Producto producto, CatalogoContext db) =>
{
    db.Productos.Add(producto);
    await db.SaveChangesAsync();
    return Results.Created($"/api/productos/{producto.Id}", producto);
});

app.MapPut("/api/productos/{id:int}", async (int id, Producto input, CatalogoContext db) =>
{
    var prod = await db.Productos.FindAsync(id);
    if (prod is null) return Results.NotFound();

    db.Entry(prod).CurrentValues.SetValues(input);
    await db.SaveChangesAsync();
    return Results.NoContent();
});

app.MapDelete("/api/productos/{id:int}", async (int id, CatalogoContext db) =>
{
    var prod = await db.Productos.FindAsync(id);
    if (prod is null) return Results.NotFound();

    db.Productos.Remove(prod);
    await db.SaveChangesAsync();
    return Results.NoContent();
});

app.Run();