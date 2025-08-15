using Microsoft.EntityFrameworkCore;
using PedidoService.Data;
using PedidoService.Models;

var builder = WebApplication.CreateBuilder(args);

builder.Services.AddDbContext<PedidoContext>(opts =>
    opts.UseSqlServer(builder.Configuration.GetConnectionString("Default")));

builder.Services.AddHttpClient("catalogo", c =>
{
    var catalogoUrl = builder.Configuration["CatalogoService:BaseUrl"] ?? "http://catalogo:80";
    c.BaseAddress = new Uri(catalogoUrl);
});

builder.Services.AddEndpointsApiExplorer();
builder.Services.AddSwaggerGen();

var app = builder.Build();

app.UseSwagger();
app.UseSwaggerUI();

using (var scope = app.Services.CreateScope())
{
    var db = scope.ServiceProvider.GetRequiredService<PedidoContext>();
    db.Database.Migrate();
}

app.MapPost("/api/pedidos", async (Pedido pedido, PedidoContext db, IHttpClientFactory httpFactory) =>
{
    var client = httpFactory.CreateClient("catalogo");

    foreach (var item in pedido.Items)
    {
        var resp = await client.GetAsync($"/api/productos/{item.ProductoId}");

        if (!resp.IsSuccessStatusCode)
            return Results.BadRequest($"Producto {item.ProductoId} no existe.");

        var producto = await resp.Content.ReadFromJsonAsync<ProductoDto>();

        if (producto is null)
            return Results.BadRequest($"No se pudo leer el producto {item.ProductoId}.");

        item.PrecioUnitario = producto.Precio;
    }

    pedido.Fecha = DateTime.UtcNow;
    pedido.CalcularTotal();

    db.Pedidos.Add(pedido);
    await db.SaveChangesAsync();

    return Results.Created($"/api/pedidos/{pedido.Id}", pedido);
});

app.MapGet("/api/pedidos", async (PedidoContext db) =>
{
    var pedidos = await db.Pedidos
        .Include(p => p.Items)
        .ToListAsync();
    return Results.Ok(pedidos);
});

app.MapGet("/api/pedidos/{id:int}", async (int id, PedidoContext db) =>
{
    var pedido = await db.Pedidos
        .Include(p => p.Items)
        .FirstOrDefaultAsync(p => p.Id == id);
    return pedido is not null ? Results.Ok(pedido) : Results.NotFound();
});

app.Run();