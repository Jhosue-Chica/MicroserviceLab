# 🛒 PedidoService

> **Microservicio de Gestión de Pedidos con Integración de Productos**

## 🎯 Propósito

PedidoService es responsable de la gestión completa de pedidos en el sistema MicroStore. Su característica principal es la validación de productos mediante comunicación HTTP con CatalogoService, asegurando que solo se puedan crear pedidos con productos existentes y precios actualizados.

## 🏗️ Arquitectura

```
┌─────────────────────────────────────────────────────┐
│                PedidoService                        │
│                                                     │
│  ┌─────────────────────────────┐                    │
│  │       Minimal API           │                    │
│  │   /api/pedidos              │                    │
│  └─────────────────────────────┘                    │
│                 │                                   │
│  ┌─────────────────────────────┐                    │
│  │    Entity Framework Core    │                    │
│  │      PedidoContext          │                    │
│  └─────────────────────────────┘                    │
│                 │                                   │
│  ┌─────────────────────────────┐                    │
│  │       SQL Server            │                    │
│  │        PedidoDb             │                    │
│  └─────────────────────────────┘                    │
└─────────────────────────────────────────────────────┘
                         │
                    HTTP Client
                         │
                         ▼
┌─────────────────────────────────────────────────────┐
│              CatalogoService                        │
│           /api/productos/{id}                       │
└─────────────────────────────────────────────────────┘
```

## 🚀 Configuración y Ejecución

### Prerrequisitos
- .NET 9 SDK
- SQL Server (local o container)
- CatalogoService ejecutándose (para validación de productos)

### Ejecución Local
```bash
# Desde la carpeta PedidoService
dotnet restore
dotnet run

# O usando Docker
docker build -t pedidoservice .
docker run -p 5002:80 pedidoservice
```

### Variables de Entorno
```bash
ConnectionStrings__Default=Server=localhost,1433;Initial Catalog=PedidoDb;User ID=sa;Password=1234@SQL;TrustServerCertificate=True;
CatalogoService__BaseUrl=http://localhost:5001
ASPNETCORE_URLS=http://+:80
```

## 📊 Modelo de Datos

### Pedido
```csharp
public class Pedido
{
    public int Id { get; set; }                    // PK, Identity
    public DateTime Fecha { get; set; }            // Fecha de creación
    public List<PedidoItem> Items { get; set; }    // Items del pedido
    public decimal Total { get; set; }             // Total calculado

    public void CalcularTotal()
    {
        Total = Items.Sum(i => i.Subtotal);
    }
}
```

### PedidoItem
```csharp
public class PedidoItem
{
    public int ProductoId { get; set; }           // Referencia al producto
    public int Cantidad { get; set; }             // Cantidad solicitada
    public decimal PrecioUnitario { get; set; }   // Precio al momento del pedido

    public decimal Subtotal => Cantidad * PrecioUnitario;
}
```

### ProductoDto (para comunicación)
```csharp
public class ProductoDto
{
    public int Id { get; set; }
    public string Nombre { get; set; }
    public decimal Precio { get; set; }
}
```

### Esquema de Base de Datos
```sql
-- Tabla principal de pedidos
CREATE TABLE Pedidos (
    Id INT IDENTITY(1,1) PRIMARY KEY,
    Fecha DATETIME2 NOT NULL DEFAULT SYSUTCDATETIME(),
    Total DECIMAL(18,2) NOT NULL
);

-- Tabla de items de pedido
CREATE TABLE PedidoItems (
    PedidoId INT NOT NULL,
    ProductoId INT NOT NULL,
    Cantidad INT NOT NULL CHECK (Cantidad > 0),
    PrecioUnitario DECIMAL(18,2) NOT NULL,
    Subtotal AS (Cantidad * PrecioUnitario) PERSISTED,
    
    CONSTRAINT PK_PedidoItems PRIMARY KEY (PedidoId, ProductoId),
    CONSTRAINT FK_PedidoItems_Pedidos FOREIGN KEY (PedidoId) 
        REFERENCES Pedidos(Id) ON DELETE CASCADE
);

-- Índices para optimización
CREATE NONCLUSTERED INDEX IX_PedidoItems_PedidoId ON PedidoItems(PedidoId);
```

## 🔌 API Endpoints

### Base URL
- **Desarrollo:** http://localhost:5002
- **Docker:** http://pedido:80
- **A través de Gateway:** http://localhost:5000/pedido

### Endpoints Disponibles

#### `GET /api/pedidos`
Obtiene todos los pedidos con sus items.

**Response:**
```json
[
  {
    "id": 1,
    "fecha": "2025-01-13T00:00:00",
    "items": [
      {
        "pedidoId": 1,
        "productoId": 1,
        "cantidad": 2,
        "precioUnitario": 89.99,
        "subtotal": 179.98
      }
    ],
    "total": 529.98
  }
]
```

#### `GET /api/pedidos/{id}`
Obtiene un pedido específico con todos sus items.

**Parameters:**
- `id` (int): ID del pedido

**Response 200:**
```json
{
  "id": 1,
  "fecha": "2025-01-13T00:00:00",
  "items": [
    {
      "pedidoId": 1,
      "productoId": 1,
      "cantidad": 2,
      "precioUnitario": 89.99,
      "subtotal": 179.98
    },
    {
      "pedidoId": 1,
      "productoId": 2,
      "cantidad": 1,
      "precioUnitario": 299.99,
      "subtotal": 299.99
    }
  ],
  "total": 529.98
}
```

**Response 404:** Pedido no encontrado

#### `POST /api/pedidos`
Crea un nuevo pedido con validación de productos.

**Request Body:**
```json
{
  "items": [
    {
      "productoId": 1,
      "cantidad": 2
    },
    {
      "productoId": 3,
      "cantidad": 1
    }
  ]
}
```

**Proceso de Validación:**
1. Para cada item, consulta CatalogoService para validar existencia
2. Obtiene el precio actual del producto
3. Calcula subtotales y total del pedido
4. Persiste el pedido con precios históricos

**Response 201:**
```json
{
  "id": 4,
  "fecha": "2025-08-14T15:30:00",
  "items": [
    {
      "pedidoId": 4,
      "productoId": 1,
      "cantidad": 2,
      "precioUnitario": 89.99,
      "subtotal": 179.98
    }
  ],
  "total": 179.98
}
```

**Response 400:** Error de validación
```json
{
  "error": "Producto 999 no existe."
}
```

## 🔗 Comunicación con CatalogoService

### Configuración del HttpClient
```csharp
builder.Services.AddHttpClient("catalogo", c =>
{
    var catalogoUrl = builder.Configuration["CatalogoService:BaseUrl"] ?? "http://catalogo:80";
    c.BaseAddress = new Uri(catalogoUrl);
});
```

### Flujo de Validación
```csharp
// En el endpoint POST /api/pedidos
foreach (var item in pedido.Items)
{
    // 1. Consultar producto en CatalogoService
    var response = await client.GetAsync($"/api/productos/{item.ProductoId}");
    
    // 2. Validar que existe
    if (!response.IsSuccessStatusCode)
        return Results.BadRequest($"Producto {item.ProductoId} no existe.");

    // 3. Obtener información del producto
    var producto = await response.Content.ReadFromJsonAsync<ProductoDto>();
    
    // 4. Actualizar precio con valor actual
    item.PrecioUnitario = producto.Precio;
}

// 5. Calcular total y guardar
pedido.Fecha = DateTime.UtcNow;
pedido.CalcularTotal();
```

### Manejo de Errores
- **Producto no encontrado:** HTTP 400 con mensaje específico
- **Servicio no disponible:** Propagación del error
- **Timeout:** Configuración de timeout en HttpClient
- **Datos inválidos:** Validación de cantidad > 0

## 🧪 Testing

### Datos de Prueba
El servicio incluye pedidos de demostración:

```sql
-- Pedidos existentes
INSERT INTO Pedidos (Fecha, Total) VALUES 
('2025-01-13', 529.98),    -- Pedido #1
('2025-01-14', 229.48),    -- Pedido #2  
('2025-01-15', 1049.97);   -- Pedido #3

-- Items de los pedidos
INSERT INTO PedidoItems (PedidoId, ProductoId, Cantidad, PrecioUnitario) VALUES 
-- Pedido #1: Teclado x2 + Monitor + Webcam
(1, 1, 2, 89.99),   -- Teclado Mecánico x2
(1, 2, 1, 299.99),  -- Monitor 24"
(1, 4, 1, 59.99),   -- Webcam HD

-- Pedido #2: Auriculares + SSD  
(2, 3, 1, 129.50),  -- Auriculares Gaming
(2, 5, 1, 79.99),   -- SSD 500GB

-- Pedido #3: Smartphone + Tablet
(3, 7, 1, 699.99),  -- Smartphone
(3, 8, 1, 349.99);  -- Tablet 10"
```

### Comandos de Prueba

```bash
# Obtener todos los pedidos
curl http://localhost:5002/api/pedidos

# Obtener pedido específico
curl http://localhost:5002/api/pedidos/1

# Crear nuevo pedido (requiere CatalogoService activo)
curl -X POST http://localhost:5002/api/pedidos \
  -H "Content-Type: application/json" \
  -d '{
    "items": [
      {"productoId": 1, "cantidad": 2},
      {"productoId": 3, "cantidad": 1}
    ]
  }'

# Crear pedido con producto inexistente (debería fallar)
curl -X POST http://localhost:5002/api/pedidos \
  -H "Content-Type: application/json" \
  -d '{
    "items": [
      {"productoId": 999, "cantidad": 1}
    ]
  }'
```

## 📈 Características Técnicas

### Tecnologías Utilizadas
- **.NET 9** - Framework principal
- **Minimal APIs** - Endpoints ligeros
- **Entity Framework Core 9.0.8** - ORM con relaciones
- **HttpClient** - Comunicación entre servicios
- **SQL Server** - Base de datos relacional

### Patrones Implementados
- **Service Communication** - HTTP síncrono
- **Data Consistency** - Precios históricos en pedidos
- **Validation Pattern** - Validación antes de persistir
- **Dependency Injection** - HttpClient y contextos

### Características de Rendimiento
- **Include() queries** - Carga eficiente de relaciones
- **Computed columns** - Subtotal calculado en BD
- **HttpClient pooling** - Reutilización de conexiones
- **Async/await** - Operaciones no bloqueantes

## 🔍 Entity Framework Configuration

### PedidoContext
```csharp
public class PedidoContext : DbContext
{
    public PedidoContext(DbContextOptions<PedidoContext> options) : base(options) { }

    public DbSet<Pedido> Pedidos => Set<Pedido>();

    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        // Configurar relación uno-a-muchos
        modelBuilder.Entity<Pedido>()
            .HasMany(p => p.Items)
            .WithOne()
            .HasForeignKey("PedidoId")
            .OnDelete(DeleteBehavior.Cascade);

        // Configurar clave compuesta para PedidoItems
        modelBuilder.Entity<PedidoItem>()
            .HasKey(pi => new { pi.PedidoId, pi.ProductoId });

        // Configurar precisión decimal
        modelBuilder.Entity<Pedido>()
            .Property(p => p.Total)
            .HasPrecision(18, 2);

        modelBuilder.Entity<PedidoItem>()
            .Property(pi => pi.PrecioUnitario)
            .HasPrecision(18, 2);
    }
}
```

### Queries Optimizadas
```csharp
// Cargar pedidos con items (un solo query)
var pedidos = await db.Pedidos
    .Include(p => p.Items)
    .ToListAsync();

// Cargar pedido específico con items
var pedido = await db.Pedidos
    .Include(p => p.Items)
    .FirstOrDefaultAsync(p => p.Id == id);
```

## 🔒 Configuración de Seguridad

### Configuración Actual (Desarrollo)
```json
{
  "ConnectionStrings": {
    "Default": "Server=localhost,1433;Initial Catalog=PedidoDb;User ID=sa;Password=1234@SQL;TrustServerCertificate=True;"
  },
  "CatalogoService": {
    "BaseUrl": "http://localhost:5001"
  }
}
```

### Para Producción (Recomendaciones)
```csharp
// Configurar timeouts y retry policies
builder.Services.AddHttpClient("catalogo", c =>
{
    c.BaseAddress = new Uri(catalogoUrl);
    c.Timeout = TimeSpan.FromSeconds(30);
})
.AddPolicyHandler(GetRetryPolicy());

// Políticas de resilencia con Polly
static IAsyncPolicy<HttpResponseMessage> GetRetryPolicy()
{
    return Policy
        .HandleResult<HttpResponseMessage>(r => !r.IsSuccessStatusCode)
        .WaitAndRetryAsync(
            3,
            retryAttempt => TimeSpan.FromSeconds(Math.Pow(2, retryAttempt)),
            onRetry: (outcome, timespan, retryCount, context) =>
            {
                Console.WriteLine($"Retry {retryCount} after {timespan}s");
            });
}
```

## 🐛 Solución de Problemas

### Problemas Comunes

1. **CatalogoService no disponible**
   ```
   HttpRequestException: No connection could be made
   ```
   **Solución:** Verificar que CatalogoService esté ejecutándose en la URL configurada.

2. **Error de validación de productos**
   ```
   BadRequest: Producto 123 no existe
   ```
   **Solución:** Verificar que el producto existe en CatalogoService o usar IDs válidos.

3. **Error de constraint CHECK**
   ```
   SqlException: The CHECK constraint "CK__PedidoItems__Cantidad" was violated
   ```
   **Solución:** Asegurar que la cantidad sea mayor a 0 en las peticiones.

4. **Error de clave duplicada**
   ```
   SqlException: Cannot insert duplicate key row
   ```
   **Solución:** No agregar el mismo producto más de una vez por pedido.

### Debug y Logging
```bash
# Ver logs de comunicación HTTP
export ASPNETCORE_ENVIRONMENT=Development
dotnet run

# Logs específicos de Entity Framework
{
  "Logging": {
    "LogLevel": {
      "Microsoft.EntityFrameworkCore": "Information",
      "System.Net.Http.HttpClient": "Information"
    }
  }
}
```

## 📦 Docker

### Dockerfile
```dockerfile
FROM mcr.microsoft.com/dotnet/sdk:9.0 AS build
WORKDIR /src
COPY ["PedidoService.csproj", "./"]
RUN dotnet restore "./PedidoService.csproj"
COPY . .
RUN dotnet publish "PedidoService.csproj" -c Release -o /app/publish

FROM mcr.microsoft.com/dotnet/aspnet:9.0 AS runtime
WORKDIR /app
ENV ASPNETCORE_URLS=http://+:80
COPY --from=build /app/publish .
ENTRYPOINT ["dotnet", "PedidoService.dll"]
```

### Docker Compose
```yaml
pedido:
  build:
    context: ./PedidoService
    dockerfile: Dockerfile
  depends_on:
    - sqlserver
    - catalogo
  environment:
    - ConnectionStrings__Default=Server=sqlserver,1433;Initial Catalog=PedidoDb;User ID=sa;Password=1234@SQL;TrustServerCertificate=True;
    - CatalogoService__BaseUrl=http://catalogo:80
  ports:
    - "5002:80"
  networks:
    - microservices-net
```

## 🔗 Integración con Otros Servicios

### Depende de:
- **CatalogoService** - Validación de productos y precios
- **SQL Server** - Persistencia de datos

### Consumido por:
- **ApiGateway** - Proxy de peticiones web
- **Cliente Web** - Interfaz de usuario

### Ejemplos de Integración

#### Validación de Producto
```csharp
// Llamada HTTP a CatalogoService
var response = await client.GetAsync($"/api/productos/{item.ProductoId}");

if (!response.IsSuccessStatusCode)
    return Results.BadRequest($"Producto {item.ProductoId} no existe.");

var producto = await response.Content.ReadFromJsonAsync<ProductoDto>();
item.PrecioUnitario = producto.Precio;
```

#### Uso desde ApiGateway
```javascript
// JavaScript en la interfaz web
fetch('/pedido/api/pedidos', {
    method: 'POST',
    headers: { 'Content-Type': 'application/json' },
    body: JSON.stringify({
        items: [
            { productoId: 1, cantidad: 2 }
        ]
    })
})
.then(response => response.json())
.then(pedido => console.log('Pedido creado:', pedido.id));
```

## 📊 Métricas y Monitoreo

### Métricas Importantes
- **Tiempo de respuesta** de creación de pedidos
- **Tasa de éxito** de validación de productos
- **Número de pedidos** creados por periodo
- **Productos más pedidos** (análisis de PedidoItems)

### Health Checks
```bash
# Verificar conectividad básica
curl -I http://localhost:5002/api/pedidos

# Verificar comunicación con CatalogoService
curl -X POST http://localhost:5002/api/pedidos \
  -H "Content-Type: application/json" \
  -d '{"items": [{"productoId": 1, "cantidad": 1}]}'
```

## 📚 Documentación Adicional

- **Swagger UI:** http://localhost:5002/swagger
- **README Principal:** [../README.md](../README.md)
- **CatalogoService:** [../CatalogoService/README.md](../CatalogoService/README.md)
- **ApiGateway:** [../ApiGateway/README.md](../ApiGateway/README.md)

---

**Última actualización:** Agosto 2025  
**Versión:** 1.0  
**Autor:** Laboratorio de Arquitectura de Software
