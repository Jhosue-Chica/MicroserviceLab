# 📦 CatalogoService

> **Microservicio de Gestión de Catálogo de Productos**

## 🎯 Propósito

CatalogoService es responsable de gestionar el catálogo completo de productos del sistema MicroStore. Proporciona operaciones CRUD (Create, Read, Update, Delete) para productos y sirve como fuente de verdad para la información de productos que consultan otros microservicios.

## 🏗️ Arquitectura

```
┌─────────────────────────────────────┐
│           CatalogoService           │
│                                     │
│  ┌─────────────────────────────┐    │
│  │       Minimal API           │    │
│  │   /api/productos            │    │
│  └─────────────────────────────┘    │
│                 │                   │
│  ┌─────────────────────────────┐    │
│  │    Entity Framework Core    │    │
│  │      CatalogoContext        │    │
│  └─────────────────────────────┘    │
│                 │                   │
│  ┌─────────────────────────────┐    │
│  │       SQL Server            │    │
│  │      CatalogoDb             │    │
│  └─────────────────────────────┘    │
└─────────────────────────────────────┘
```

## 🚀 Configuración y Ejecución

### Prerrequisitos
- .NET 9 SDK
- SQL Server (local o container)

### Ejecución Local
```bash
# Desde la carpeta CatalogoService
dotnet restore
dotnet run

# O usando Docker
docker build -t catalogoservice .
docker run -p 5001:80 catalogoservice
```

### Variables de Entorno
```bash
ConnectionStrings__Default=Server=localhost,1433;Initial Catalog=CatalogoDb;User ID=sa;Password=1234@SQL;TrustServerCertificate=True;
ASPNETCORE_URLS=http://+:80
```

## 📊 Modelo de Datos

### Producto
```csharp
public class Producto
{
    public int Id { get; set; }              // PK, Identity
    public string Nombre { get; set; }       // Requerido, max 200 chars
    public decimal Precio { get; set; }      // Decimal(18,2)
}
```

### Esquema de Base de Datos
```sql
CREATE TABLE Productos (
    Id INT IDENTITY(1,1) PRIMARY KEY,
    Nombre NVARCHAR(200) NOT NULL,
    Precio DECIMAL(18,2) NOT NULL
);

-- Índice para búsquedas por nombre
CREATE NONCLUSTERED INDEX IX_Productos_Nombre ON Productos(Nombre);
```

## 🔌 API Endpoints

### Base URL
- **Desarrollo:** http://localhost:5001
- **Docker:** http://catalogo:80
- **A través de Gateway:** http://localhost:5000/catalogo

### Endpoints Disponibles

#### `GET /api/productos`
Obtiene todos los productos del catálogo.

**Response:**
```json
[
  {
    "id": 1,
    "nombre": "Laptop",
    "precio": 999.99
  },
  {
    "id": 2,
    "nombre": "Mouse",
    "precio": 25.50
  }
]
```

#### `GET /api/productos/{id}`
Obtiene un producto específico por ID.

**Parameters:**
- `id` (int): ID del producto

**Response 200:**
```json
{
  "id": 1,
  "nombre": "Laptop",
  "precio": 999.99
}
```

**Response 404:** Producto no encontrado

#### `POST /api/productos`
Crea un nuevo producto.

**Request Body:**
```json
{
  "nombre": "Nuevo Producto",
  "precio": 149.99
}
```

**Response 201:**
```json
{
  "id": 3,
  "nombre": "Nuevo Producto",
  "precio": 149.99
}
```

**Headers:**
- `Location: /api/productos/3`

#### `PUT /api/productos/{id}`
Actualiza un producto existente.

**Parameters:**
- `id` (int): ID del producto a actualizar

**Request Body:**
```json
{
  "id": 1,
  "nombre": "Laptop Actualizada",
  "precio": 1199.99
}
```

**Response 204:** Sin contenido (éxito)
**Response 404:** Producto no encontrado

#### `DELETE /api/productos/{id}`
Elimina un producto.

**Parameters:**
- `id` (int): ID del producto a eliminar

**Response 204:** Sin contenido (éxito)
**Response 404:** Producto no encontrado

## 🔧 Configuración

### appsettings.json
```json
{
  "ConnectionStrings": {
    "Default": "Server=localhost,1433;Initial Catalog=CatalogoDb;User ID=sa;Password=1234@SQL;TrustServerCertificate=True;"
  },
  "Logging": {
    "LogLevel": {
      "Default": "Information",
      "Microsoft.AspNetCore": "Warning",
      "Microsoft.EntityFrameworkCore": "Information"
    }
  }
}
```

### Entity Framework Context
```csharp
public class CatalogoContext : DbContext
{
    public CatalogoContext(DbContextOptions<CatalogoContext> options) : base(options) { }

    public DbSet<Producto> Productos => Set<Producto>();
}
```

## 🧪 Testing

### Datos de Prueba
El servicio se inicializa con productos de demostración:

```sql
INSERT INTO Productos (Nombre, Precio) VALUES 
('Laptop', 999.99),
('Mouse', 25.50),
('Teclado Mecánico', 89.99),
('Monitor 24 pulgadas', 299.99),
('Auriculares Gaming', 129.50),
('Webcam HD', 59.99),
('Disco SSD 500GB', 79.99),
('Memoria RAM 16GB', 149.99),
('Smartphone', 699.99),
('Tablet 10 pulgadas', 349.99);
```

### Comandos de Prueba

```bash
# Obtener todos los productos
curl http://localhost:5001/api/productos

# Obtener producto específico
curl http://localhost:5001/api/productos/1

# Crear nuevo producto
curl -X POST http://localhost:5001/api/productos \
  -H "Content-Type: application/json" \
  -d '{"nombre": "Nuevo Producto", "precio": 99.99}'

# Actualizar producto
curl -X PUT http://localhost:5001/api/productos/1 \
  -H "Content-Type: application/json" \
  -d '{"id": 1, "nombre": "Producto Actualizado", "precio": 199.99}'

# Eliminar producto
curl -X DELETE http://localhost:5001/api/productos/1
```

## 📈 Características Técnicas

### Tecnologías Utilizadas
- **.NET 9** - Framework principal
- **Minimal APIs** - Enfoque ligero para APIs
- **Entity Framework Core 9.0.8** - ORM
- **SQL Server** - Base de datos
- **Swagger/OpenAPI** - Documentación automática

### Patrones Implementados
- **Repository Pattern** (via EF Core)
- **Dependency Injection** - Servicios y contextos
- **Database First Migrations** - Gestión de esquema
- **RESTful API Design** - Endpoints estándar

### Características de Rendimiento
- **Minimal APIs** - Menor overhead que controllers tradicionales
- **Entity Framework Core** - Queries optimizadas
- **Índices de base de datos** - Búsquedas eficientes
- **Connection Pooling** - Gestión eficiente de conexiones

## 🔍 Logging y Monitoreo

### Logs Importantes
```csharp
// Logs automáticos de EF Core
info: Microsoft.EntityFrameworkCore.Database.Command[20101]
      Executed DbCommand (25ms) [Parameters=[], CommandType='Text', CommandTimeout='30']
      SELECT [p].[Id], [p].[Nombre], [p].[Precio]
      FROM [Productos] AS [p]

// Logs de aplicación HTTP
info: Microsoft.AspNetCore.Hosting.Diagnostics[1]
      Request starting HTTP/1.1 GET http://localhost:5001/api/productos
```

### Health Check
```bash
# Verificar que el servicio responde
curl -I http://localhost:5001/api/productos

# Debería retornar HTTP/1.1 200 OK
```

## 🐛 Solución de Problemas

### Problemas Comunes

1. **Error de conexión a base de datos**
   ```
   Microsoft.Data.SqlClient.SqlException: Cannot open database
   ```
   **Solución:** Verificar que SQL Server esté ejecutándose y la cadena de conexión sea correcta.

2. **Puerto en uso**
   ```
   Unable to bind to http://localhost:5001
   ```
   **Solución:** Cambiar el puerto en launchSettings.json o cerrar el proceso que usa el puerto.

3. **Migraciones no aplicadas**
   ```
   Invalid object name 'Productos'
   ```
   **Solución:** El código aplica migraciones automáticamente en `Program.cs`.

### Debug Local
```bash
# Ver logs detallados
dotnet run --verbosity detailed

# Ejecutar con profile específico
dotnet run --launch-profile "CatalogoService"

# Verificar configuración
dotnet run --urls="http://localhost:5001"
```

## 🔒 Seguridad

### Consideraciones Actuales
- Conexión a base de datos con autenticación SQL
- Sin autenticación/autorización (para simplicidad del lab)
- CORS no configurado (mismo origen)

### Para Producción (Recomendaciones)
```csharp
// Agregar en Program.cs
builder.Services.AddAuthentication(JwtBearerDefaults.AuthenticationScheme)
    .AddJwtBearer();

builder.Services.AddAuthorization();

// Configurar CORS
builder.Services.AddCors(options =>
{
    options.AddDefaultPolicy(builder =>
    {
        builder.AllowAnyOrigin()
               .AllowAnyMethod()
               .AllowAnyHeader();
    });
});
```

## 📦 Docker

### Dockerfile
```dockerfile
FROM mcr.microsoft.com/dotnet/sdk:9.0 AS build
WORKDIR /src
COPY ["CatalogoService.csproj", "./"]
RUN dotnet restore "./CatalogoService.csproj"
COPY . .
RUN dotnet publish "CatalogoService.csproj" -c Release -o /app/publish

FROM mcr.microsoft.com/dotnet/aspnet:9.0 AS runtime
WORKDIR /app
ENV ASPNETCORE_URLS=http://+:80
COPY --from=build /app/publish .
ENTRYPOINT ["dotnet", "CatalogoService.dll"]
```

### Comandos Docker
```bash
# Construir imagen
docker build -t catalogoservice .

# Ejecutar contenedor
docker run -d -p 5001:80 \
  -e "ConnectionStrings__Default=Server=sqlserver,1433;Initial Catalog=CatalogoDb;User ID=sa;Password=1234@SQL;TrustServerCertificate=True;" \
  catalogoservice

# Ver logs del contenedor
docker logs <container-id>
```

## 🔗 Integración con Otros Servicios

### Consumido por:
- **PedidoService** - Valida existencia de productos
- **ApiGateway** - Proxy de peticiones web

### Endpoints utilizados por otros servicios:
- `GET /api/productos/{id}` - PedidoService lo usa para validar productos

### Ejemplo de comunicación:
```csharp
// En PedidoService
var response = await httpClient.GetAsync($"/api/productos/{item.ProductoId}");
if (response.IsSuccessStatusCode)
{
    var producto = await response.Content.ReadFromJsonAsync<ProductoDto>();
    item.PrecioUnitario = producto.Precio;
}
```

## 📚 Documentación Adicional

- **Swagger UI:** http://localhost:5001/swagger
- **README Principal:** [../README.md](../README.md)
- **PedidoService:** [../PedidoService/README.md](../PedidoService/README.md)
- **ApiGateway:** [../ApiGateway/README.md](../ApiGateway/README.md)

---

**Última actualización:** Agosto 2025  
**Versión:** 1.0  
**Autor:** Laboratorio de Arquitectura de Software
