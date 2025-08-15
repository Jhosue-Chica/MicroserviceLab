# Lab 3.1 Microservicios dockerizados

## Información del Curso

| Campo | Valor |
|-------|-------|
| **Departamento:** | Ciencias de la Computación |
| **Carrera:** | Tecnologías de la Información |
| **Asignatura:** | Arquitectura de Software |
| **Período Lectivo:** | 2025S0 |
| **Nivel:** | 8 |
| **Docente:** | Armando Ortiz |
| **NRC:** | 23138 |
| **Práctica N°:** | 5 |
| **Laboratorio:** | LA104 |

## Tema de la Práctica

**Implementación de una aplicación por microservicios**

## Introducción

### ¿Qué son los microservicios?

Los microservicios son tanto un estilo de arquitectura como un modo de programar software. Con los microservicios, las aplicaciones se dividen en sus elementos más pequeños e independientes entre sí. A diferencia del enfoque tradicional y monolítico de las aplicaciones, en el que todo se compila en una sola pieza, los microservicios son elementos independientes que funcionan en conjunto para llevar a cabo las mismas tareas. Cada uno de esos elementos o procesos es un microservicio.

Este enfoque de desarrollo de software valora el nivel de detalle, la sencillez y la capacidad para compartir un proceso similar en varias aplicaciones. Es un elemento fundamental de la optimización del desarrollo de aplicaciones hacia un modelo nativo de la nube.

Los microservicios son un tipo de arquitectura que sirve para diseñar aplicaciones. Lo que distingue a la arquitectura de microservicios de los enfoques tradicionales y monolíticos es la forma en que desglosa una aplicación en sus funciones principales. Cada función se denomina servicio y se puede diseñar e implementar de forma independiente. Esto permite que funcionen separados (y también, fallen por separado) sin afectar a los demás.

## Objetivos

- Construir dos microservicios independientes (Catálogo y Pedidos) usando **Minimal APIs** en .NET 9.
- Persistir datos con **Entity Framework Core** en bases de datos separadas.
- Validar y coordinar datos entre servicios vía **HTTP** (PedidoService consulta CatalogoService).
- Unificar el acceso a través de un **API Gateway** con **YARP**.
- Dockerizar los servicios y orquestarlos con **Docker Compose**.
- Verificar el flujo completo: creación de productos, generación de pedidos y consistencia de datos.

## Materiales

| Reactivos | Insumos |
|-----------|---------|
| No aplica | No aplica |

### Equipos
- **Computador:** HP ProDesk 600 G2 DM (x64), Windows 10, Procesador Intel® Core™ i7-6700T 2.8 GHz, 8GB RAM, 480GB SSD, Intel HD Graphics 530.
- **Periféricos:** Monitor, teclado, mouse.

### Muestra
No aplica

## Instrucciones

El presente laboratorio implementará la siguiente arquitectura de microservicios:

### Parte A: Generación de las bases de datos

#### Paso 1: Catálogo (CatalogoDB)

```sql
-- Crear la base de datos (si no existe)
IF DB_ID('CatalogoDb') IS NULL
    CREATE DATABASE CatalogoDb;
GO

USE CatalogoDb;
GO

-- Tabla de Productos
CREATE TABLE Productos (
    Id INT IDENTITY(1,1) PRIMARY KEY,
    Nombre NVARCHAR(200) NOT NULL,
    Precio DECIMAL(18,2) NOT NULL,
    FechaCreacion DATETIME2 NOT NULL DEFAULT SYSUTCDATETIME()
);

-- Índice básico sobre Nombre para búsquedas
CREATE NONCLUSTERED INDEX IX_Productos_Nombre ON Productos(Nombre);
```

#### Paso 2: Pedidos (PedidoDb)

```sql
-- Crear la base de datos (si no existe)
IF DB_ID('PedidoDb') IS NULL
    CREATE DATABASE PedidoDb;
GO

USE PedidoDb;
GO

-- Tabla de Pedidos
CREATE TABLE Pedidos (
    Id INT IDENTITY(1,1) PRIMARY KEY,
    Fecha DATETIME2 NOT NULL DEFAULT SYSUTCDATETIME(),
    Total DECIMAL(18,2) NOT NULL,
    ClienteId INT NULL  -- opcional, si agregas gestión de clientes después
);

-- Tabla de Items de un pedido
CREATE TABLE PedidoItems (
    PedidoId INT NOT NULL,
    ProductoId INT NOT NULL,  -- referencia lógica a CatalogoService
    Cantidad INT NOT NULL CHECK (Cantidad > 0),
    PrecioUnitario DECIMAL(18,2) NOT NULL, -- precio al momento del pedido
    Subtotal AS (Cantidad * PrecioUnitario) PERSISTED,
    
    CONSTRAINT PK_PedidoItems PRIMARY KEY (PedidoId, ProductoId),
    CONSTRAINT FK_PedidoItems_Pedidos FOREIGN KEY (PedidoId) REFERENCES Pedidos(Id) ON DELETE CASCADE
);

-- Índice para acelerar consultas por PedidoId
CREATE NONCLUSTERED INDEX IX_PedidoItems_PedidoId ON PedidoItems(PedidoId);
```

### Parte B: Estructura final de la solución

#### Paso 1: Crear una solución con los siguientes proyectos

- MicroservicesLab.sln
  - CatalogoService > (Minimal API) > Aplicación web ASP.NET Core web API
  - PedidoService > (Minimal API) > Aplicación web ASP.NET Core web API
  - ApiGateway > (YARP, Minimal API) > Aplicación web ASP.NET Core vacía

### Parte C: Configuración de los proyectos

#### Parte 1: Agregar paquetes necesarios (desde Package Manager Console)

Abre la **Consola del Administrador de Paquetes** (Tools > NuGet Package Manager > Package Manager Console) y selecciona el proyecto correspondiente en el desplegable antes de cada comando.

**Para CatalogoService y PedidoService:**

```powershell
Install-Package Microsoft.EntityFrameworkCore.SqlServer
Install-Package Microsoft.EntityFrameworkCore.Tools
Install-Package Microsoft.EntityFrameworkCore.Design
```

**Para ApiGateway:**

```powershell
Install-Package Microsoft.ReverseProxy
```

#### Parte 2: Configurar proyecto CatalogoService

**En carpeta Models, crea Producto.cs:**

```csharp
public class Producto
{
    public int Id { get; set; }
    public string Nombre { get; set; } = string.Empty;
    public decimal Precio { get; set; }

    public Producto() { }

    public Producto(string nombre, decimal precio)
    {
        Nombre = nombre;
        Precio = precio;
    }
}
```

**En carpeta Data, crea CatalogoContext.cs:**

```csharp
using Microsoft.EntityFrameworkCore;

public class CatalogoContext : DbContext
{
    public CatalogoContext(DbContextOptions<CatalogoContext> options) : base(options) { }

    public DbSet<Producto> Productos => Set<Producto>();
}
```

**Agrega o edita el archivo appsettings.json:**

```json
{
  "ConnectionStrings": {
    "Default": "Server=localhost,1433;Initial Catalog=CatalogoDb;User ID=sa;Password=1234@SQL;TrustServerCertificate=True;"
  }
}
```

**Reemplaza el contenido de Program.cs con:**

```csharp
using Microsoft.EntityFrameworkCore;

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

// Aplicar migraciones automáticamente (opcional)
using (var scope = app.Services.CreateScope())
{
    var db = scope.ServiceProvider.GetRequiredService<CatalogoContext>();
    db.Database.Migrate();
}

// Endpoints CRUD
app.MapGet("/api/productos", async (CatalogoContext db) =>
    await db.Productos.ToListAsync());

app.MapGet("/api/productos/{id:int}", async (int id, CatalogoContext db) =>
    await db.Productos.FindAsync(id) is Produto p ? Results.Ok(p) : Results.NotFound());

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
```

**CatalogoService/Dockerfile:**

```dockerfile
# Etapa de compilación
FROM mcr.microsoft.com/dotnet/sdk:9.0 AS build
WORKDIR /src

# Copiar el csproj y restaurar dependencias
COPY ["CatalogoService.csproj", "./"]
RUN dotnet restore "./CatalogoService.csproj"

# Copiar el resto del código y publicar
COPY . .
RUN dotnet publish "CatalogoService.csproj" -c Release -o /app/publish

# Etapa de ejecución
FROM mcr.microsoft.com/dotnet/aspnet:9.0 AS runtime
WORKDIR /app

# Exponer la URL en el contenedor
ENV ASPNETCORE_URLS=http://+:80

# Copiar artefactos publicados
COPY --from=build /app/publish .

ENTRYPOINT ["dotnet", "CatalogoService.dll"]
```

#### Parte 3: Configurar proyecto PedidoService

**En Models/PedidoItem.cs:**

```csharp
public class PedidoItem
{
    public int ProductoId { get; set; }
    public int Cantidad { get; set; }
    public decimal PrecioUnitario { get; set; }

    public PedidoItem() { }

    public PedidoItem(int productoId, int cantidad, decimal precioUnitario)
    {
        ProductoId = productoId;
        Cantidad = cantidad;
        PrecioUnitario = precioUnitario;
    }

    public decimal Subtotal => Cantidad * PrecioUnitario;
}
```

**Models/Pedido.cs:**

```csharp
using System.Linq;

public class Pedido
{
    public int Id { get; set; }
    public DateTime Fecha { get; set; }
    public List<PedidoItem> Items { get; set; } = new();
    public decimal Total { get; set; }

    public Pedido() { }

    public void CalcularTotal()
    {
        Total = Items.Sum(i => i.Subtotal);
    }
}
```

**Models/ProductoDto.cs (para recibir desde CatalogoService):**

```csharp
public class ProductoDto
{
    public int Id { get; set; }
    public string Nombre { get; set; } = string.Empty;
    public decimal Precio { get; set; }

    public ProductoDto() { }
}
```

**DbContext (Data/PedidoContext.cs):**

```csharp
using Microsoft.EntityFrameworkCore;

public class PedidoContext : DbContext
{
    public PedidoContext(DbContextOptions<PedidoContext> options) : base(options) { }

    public DbSet<Pedido> Pedidos => Set<Pedido>();
}
```

**appsettings.json:**

```json
{
  "ConnectionStrings": {
    "Default": "Server=localhost,1433;Initial Catalog=PedidoDb;User ID=sa;Password=1234@SQL;TrustServerCertificate=True;Encrypt=True;"
  }
}
```

**Program.cs:**

```csharp
using Microsoft.EntityFrameworkCore;

var builder = WebApplication.CreateBuilder(args);

builder.Services.AddDbContext<PedidoContext>(opts =>
    opts.UseSqlServer(builder.Configuration.GetConnectionString("Default")));

builder.Services.AddHttpClient("catalogo", c =>
    c.BaseAddress = new Uri("http://localhost:5001")); // apunta al CatalogoService

builder.Services.AddEndpointsApiExplorer();
builder.Services.AddSwaggerGen(c =>
{
    c.SwaggerDoc("v1", new OpenApiInfo { Title = "Catalogo API", Version = "v1" });
});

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

app.MapGet("/api/pedidos/{id:int}", async (int id, PedidoContext db) =>
    await db.Pedidos.FindAsync(id) is Pedido p ? Results.Ok(p) : Results.NotFound());

app.Run();
```

**PedidoService/Dockerfile:**

```dockerfile
# Etapa de compilación
FROM mcr.microsoft.com/dotnet/sdk:9.0 AS build
WORKDIR /src

COPY ["PedidoService.csproj", "./"]
RUN dotnet restore "./PedidoService.csproj"

COPY . .
RUN dotnet publish "PedidoService.csproj" -c Release -o /app/publish

# Etapa de ejecución
FROM mcr.microsoft.com/dotnet/aspnet:9.0 AS runtime
WORKDIR /app

ENV ASPNETCORE_URLS=http://+:80

COPY --from=build /app/publish .

ENTRYPOINT ["dotnet", "PedidoService.dll"]
```

#### Parte 4: Configurar proyecto API Gateway con YARP

**Modificar appsettings.json:**

```json
{
  "ReverseProxy": {
    "Routes": {
      "catalogo": {
        "ClusterId": "catalogo",
        "Match": {
          "Path": "/catalogo/{**rest}"
        }
      },
      "pedido": {
        "ClusterId": "pedido",
        "Match": {
          "Path": "/pedido/{**rest}"
        }
      }
    },
    "Clusters": {
      "catalogo": {
        "Destinations": {
          "c1": {
            "Address": "http://localhost:5001/"
          }
        }
      },
      "pedido": {
        "Destinations": {
          "p1": {
            "Address": "http://localhost:5002/"
          }
        }
      }
    }
  }
}
```

**Program.cs:**

```csharp
var builder = WebApplication.CreateBuilder(args);

builder.Services.AddReverseProxy()
    .LoadFromConfig(builder.Configuration.GetSection("ReverseProxy"));

var app = builder.Build();

app.MapReverseProxy();

app.Run();
```

**apigateway/dockerfile:**

```dockerfile
# Etapa de compilación
FROM mcr.microsoft.com/dotnet/sdk:9.0 AS build
WORKDIR /src

COPY ["ApiGateway.csproj", "./"]
RUN dotnet restore "./ApiGateway.csproj"

COPY . .
RUN dotnet publish "ApiGateway.csproj" -c Release -o /app/publish

# Etapa de ejecución
FROM mcr.microsoft.com/dotnet/aspnet:9.0 AS runtime
WORKDIR /app

ENV ASPNETCORE_URLS=http://+:80

COPY --from=build /app/publish .

ENTRYPOINT ["dotnet", "ApiGateway.dll"]
```

#### Parte 5: Configurar docker-compose.yml

```yaml
version: "3.8"

services:
  catalogo:
    build:
      context: ./CatalogoService
      dockerfile: Dockerfile
    depends_on:
      - pedido # opcional si hay dependencia lógica
    environment:
      - ASPNETCORE_URLS=http://+:80
      - ConnectionStrings__Default=Server=sqlserver2022,1433;Initial Catalog=CatalogoDb;User ID=sa;Password=1234@SQL;TrustServerCertificate=True;Encrypt=True;
    ports:
      - "5001:80"
    networks:
      - microservices-net

  pedido:
    build:
      context: ./PedidoService
      dockerfile: Dockerfile
    depends_on:
      - catalogo
    environment:
      - ASPNETCORE_URLS=http://+:80
      - ConnectionStrings__Default=Server=sqlserver2022,1433;Initial Catalog=PedidoDb;User ID=sa;Password=1234@SQL;TrustServerCertificate=True;Encrypt=True;
      - CATALOGO_BASE_ADDRESS=http://catalogo:80
    ports:
      - "5002:80"
    networks:
      - microservices-net

  apigateway:
    build:
      context: ./ApiGateway
      dockerfile: Dockerfile
    depends_on:
      - catalogo
      - pedido
    environment:
      - ASPNETCORE_URLS=http://+:80
    ports:
      - "5000:80"
    volumes:
      - ./ApiGateway/appsettings.json:/app/appsettings.json:ro
    networks:
      - microservices-net

networks:
  microservices-net:
    external: true
```

### Ejecución

- Ejecuta `docker-compose up --build` desde la raíz.
- Accede a:
  - Gateway: http://localhost:5000/catalogo/api/productos
  - Gateway: http://localhost:5000/pedido/api/pedidos

## Actividades por Desarrollar

1. Seguir los pasos del laboratorio y presentar los resultados de su ejecución, documentar cada sección realizada.

## Resultados Obtenidos

1. Realizar el informe utilizando el formato general de informes.
2. Subir a la plataforma el informe en formato "PDF".

## Conclusiones

Incluir al menos 2 conclusiones

## Recomendaciones

Incluir al menos 2 recomendaciones

## Firmas

| **Nombre y Apellido:** | **Nombre y Apellido:** | **Nombre y Apellido:** |
|------------------------|------------------------|------------------------|
| Armando Ortiz          | Paulo Galarza          | Edwin Camino           |
| **DOCENTE**            | **COORDINADOR DE ÁREA DE CONOCIMIENTO** | **COORDINADOR/JEFE DE LABORATORIO** |