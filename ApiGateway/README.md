# 🌐 ApiGateway

> **API Gateway con YARP y Interfaz Web Completa**

## 🎯 Propósito

ApiGateway sirve como punto de entrada unificado al sistema MicroStore, combinando un proxy reverso implementado con YARP (Yet Another Reverse Proxy) y una interfaz web moderna desarrollada con Razor Pages. Proporciona enrutamiento inteligente hacia los microservicios backend y una experiencia de usuario completa para gestionar productos y pedidos.

## 🏗️ Arquitectura

```
┌─────────────────────────────────────────────────────────────┐
│                      ApiGateway                             │
│                                                             │
│  ┌─────────────────┐  ┌─────────────────┐  ┌─────────────┐  │
│  │   Razor Pages   │  │   Static Files  │  │ YARP Proxy  │  │
│  │   (Web UI)      │  │   (CSS/JS)      │  │ (Routing)   │  │
│  └─────────────────┘  └─────────────────┘  └─────────────┘  │
│           │                     │                 │         │
│           └─────────────────────┼─────────────────┘         │
│                                 │                           │
└─────────────────────────────────┼───────────────────────────┘
                                  │
                 ┌────────────────┼────────────────┐
                 │                │                │
                 ▼                ▼                ▼
    ┌──────────────────┐ ┌──────────────────┐ ┌──────────────────┐
    │  CatalogoService │ │   PedidoService  │ │   SQL Server     │
    │     :5001        │ │      :5002       │ │     :1433        │
    └──────────────────┘ └──────────────────┘ └──────────────────┘
```

## 🚀 Configuración y Ejecución

### Prerrequisitos
- .NET 9 SDK
- CatalogoService y PedidoService ejecutándose
- SQL Server (para los microservicios backend)

### Ejecución Local
```bash
# Desde la carpeta ApiGateway
dotnet restore
dotnet run

# O usando Docker
docker build -t apigateway .
docker run -p 5000:80 apigateway
```

### Variables de Entorno
```bash
ASPNETCORE_URLS=http://+:80
ReverseProxy__Clusters__catalogo__Destinations__c1__Address=http://catalogo:80/
ReverseProxy__Clusters__pedido__Destinations__p1__Address=http://pedido:80/
```

## 🔌 YARP Configuration

### Enrutamiento de Proxy
```json
{
  "ReverseProxy": {
    "Routes": {
      "catalogo": {
        "ClusterId": "catalogo",
        "Match": {
          "Path": "/catalogo/{**rest}"
        },
        "Transforms": [
          { "PathPattern": "/{**rest}" }
        ]
      },
      "pedido": {
        "ClusterId": "pedido", 
        "Match": {
          "Path": "/pedido/{**rest}"
        },
        "Transforms": [
          { "PathPattern": "/{**rest}" }
        ]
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

### Transformaciones de Ruta
- **Entrada:** `/catalogo/api/productos` 
- **Salida:** `http://localhost:5001/api/productos`
- **Entrada:** `/pedido/api/pedidos`
- **Salida:** `http://localhost:5002/api/pedidos`

## 🖥️ Interfaz Web

### Páginas Disponibles

#### 🏠 Página Principal (`/`)
Dashboard principal con navegación hacia todas las funcionalidades del sistema.

**Características:**
- ✅ Navegación intuitiva con iconos Bootstrap
- ✅ Cards informativas para cada sección
- ✅ Diseño responsive con Bootstrap 5
- ✅ Branding personalizado "MicroStore"

#### 📦 Gestión de Productos (`/Productos`)
Interfaz completa para administrar el catálogo de productos.

**Funcionalidades:**
- ✅ **Listar productos** - Tabla responsive con información completa
- ✅ **Agregar productos** - Modal con formulario validado
- ✅ **Editar productos** - Edición inline con confirmación
- ✅ **Eliminar productos** - Confirmación de seguridad
- ✅ **Búsqueda y filtrado** - Filtros dinámicos
- ✅ **Validación** - Cliente y servidor

**Tecnologías:**
- Razor Pages para renderizado
- JavaScript/AJAX para interactividad
- Bootstrap 5 para estilos
- Bootstrap Icons para iconografía

#### 🛒 Gestión de Pedidos (`/Pedidos`)
Interfaz avanzada para crear y visualizar pedidos.

**Funcionalidades:**
- ✅ **Listar pedidos** - Vista tabular con detalles resumidos
- ✅ **Crear pedidos** - Selector de productos con carrito
- ✅ **Ver detalles** - Modal con información completa del pedido
- ✅ **Cálculo automático** - Subtotales y totales en tiempo real
- ✅ **Validación de productos** - Integración con CatalogoService

**Flujo de Creación de Pedidos:**
1. Usuario hace clic en "Nuevo Pedido"
2. Sistema carga productos disponibles desde CatalogoService
3. Usuario selecciona productos y cantidades
4. Sistema calcula totales en tiempo real
5. Usuario confirma y el pedido se envía a PedidoService
6. PedidoService valida productos y crea el pedido
7. Interfaz se actualiza mostrando el nuevo pedido

### Assets Estáticos

#### CSS (`/wwwroot/css/site.css`)
```css
/* Estilos personalizados para MicroStore */
.navbar-brand {
    font-weight: bold;
    color: #0066cc !important;
}

.card-header {
    background: linear-gradient(135deg, #667eea 0%, #764ba2 100%);
    color: white;
}

.btn-primary {
    background-color: #0066cc;
    border-color: #0066cc;
}

.table-hover tbody tr:hover {
    background-color: rgba(0, 102, 204, 0.1);
}

/* Responsive design improvements */
@media (max-width: 768px) {
    .table-responsive {
        font-size: 0.875rem;
    }
}
```

#### JavaScript (`/wwwroot/js/site.js`)
```javascript
// Funciones globales para la aplicación
function showToast(message, type = 'success') {
    // Implementación de notificaciones
}

function confirmDelete(message) {
    return confirm(`¿Está seguro que desea eliminar ${message}?`);
}

// Formateo de números y fechas
function formatCurrency(amount) {
    return new Intl.NumberFormat('es-EC', {
        style: 'currency',
        currency: 'USD'
    }).format(amount);
}
```

## 📱 Responsive Design

### Bootstrap 5 Integration
```html
<!-- Layout principal con navegación responsive -->
<nav class="navbar navbar-expand-lg navbar-dark bg-primary">
    <div class="container">
        <a class="navbar-brand" href="/">
            <i class="bi bi-shop"></i> MicroStore
        </a>
        <button class="navbar-toggler" type="button" data-bs-toggle="collapse">
            <span class="navbar-toggler-icon"></span>
        </button>
        <div class="collapse navbar-collapse">
            <ul class="navbar-nav me-auto">
                <li class="nav-item">
                    <a class="nav-link" href="/">
                        <i class="bi bi-house"></i> Inicio
                    </a>
                </li>
                <li class="nav-item">
                    <a class="nav-link" href="/Productos">
                        <i class="bi bi-box"></i> Productos
                    </a>
                </li>
                <li class="nav-item">
                    <a class="nav-link" href="/Pedidos">
                        <i class="bi bi-cart"></i> Pedidos
                    </a>
                </li>
            </ul>
        </div>
    </div>
</nav>
```

### Características Responsive
- ✅ **Navegación colapsible** en dispositivos móviles
- ✅ **Tablas responsive** con scroll horizontal
- ✅ **Modales adaptables** a diferentes tamaños de pantalla
- ✅ **Grid system** de Bootstrap para layouts flexibles
- ✅ **Iconos escalables** con Bootstrap Icons

## 🔧 Configuración Técnica

### Program.cs
```csharp
var builder = WebApplication.CreateBuilder(args);

// Configurar Razor Pages
builder.Services.AddRazorPages();

// Configurar YARP Reverse Proxy
builder.Services.AddReverseProxy()
    .LoadFromConfig(builder.Configuration.GetSection("ReverseProxy"));

var app = builder.Build();

// Pipeline de middleware
if (!app.Environment.IsDevelopment())
{
    app.UseExceptionHandler("/Error");
}

app.UseStaticFiles();           // Archivos estáticos (CSS, JS, imágenes)
app.UseRouting();               // Enrutamiento

// Mapear Razor Pages ANTES que el proxy
app.MapRazorPages();

// Mapear ruta raíz explícitamente
app.MapGet("/", () => Results.Redirect("/Index"));

// YARP Reverse Proxy (debe ir al final)
app.MapReverseProxy();

app.Run();
```

### Razor Pages Configuration
```csharp
// En _ViewImports.cshtml
@using Microsoft.AspNetCore.Mvc
@using Microsoft.AspNetCore.Mvc.RazorPages
@namespace ApiGateway.Pages
@addTagHelper *, Microsoft.AspNetCore.Mvc.TagHelpers
```

### Layout Principal (`_Layout.cshtml`)
```html
<!DOCTYPE html>
<html lang="es">
<head>
    <meta charset="utf-8" />
    <meta name="viewport" content="width=device-width, initial-scale=1.0" />
    <title>@ViewData["Title"] - MicroStore</title>
    
    <!-- Bootstrap 5 CSS -->
    <link href="https://cdn.jsdelivr.net/npm/bootstrap@5.3.0/dist/css/bootstrap.min.css" rel="stylesheet">
    
    <!-- Bootstrap Icons -->
    <link href="https://cdn.jsdelivr.net/npm/bootstrap-icons@1.10.0/font/bootstrap-icons.css" rel="stylesheet">
    
    <!-- Estilos personalizados -->
    <link rel="stylesheet" href="~/css/site.css" asp-append-version="true" />
</head>
<body>
    <header>
        <!-- Navegación principal -->
    </header>
    
    <main class="container mt-4">
        @RenderBody()
    </main>
    
    <footer class="bg-light mt-5 py-4">
        <div class="container text-center">
            <p>&copy; 2025 - Sistema de Microservicios - Laboratorio de Arquitectura de Software</p>
        </div>
    </footer>

    <!-- Scripts -->
    <script src="https://cdn.jsdelivr.net/npm/bootstrap@5.3.0/dist/js/bootstrap.bundle.min.js"></script>
    <script src="https://code.jquery.com/jquery-3.7.0.min.js"></script>
    <script src="~/js/site.js" asp-append-version="true"></script>
    
    @await RenderSectionAsync("Scripts", required: false)
</body>
</html>
```

## 🔄 Integración con Microservicios

### Comunicación Frontend-Backend

#### Productos (JavaScript)
```javascript
// Cargar productos desde CatalogoService
function cargarProductos() {
    fetch('/catalogo/api/productos')
        .then(response => response.json())
        .then(productos => {
            mostrarProductos(productos);
        })
        .catch(error => {
            console.error('Error al cargar productos:', error);
            mostrarError('Error al cargar productos');
        });
}

// Crear nuevo producto
function crearProducto(producto) {
    fetch('/catalogo/api/productos', {
        method: 'POST',
        headers: {
            'Content-Type': 'application/json',
        },
        body: JSON.stringify(producto)
    })
    .then(response => response.json())
    .then(nuevoProducto => {
        bootstrap.Modal.getInstance(document.getElementById('nuevoProductoModal')).hide();
        cargarProductos(); // Recargar lista
        mostrarExito(`Producto "${nuevoProducto.nombre}" creado exitosamente`);
    })
    .catch(error => {
        console.error('Error al crear producto:', error);
        mostrarError('Error al crear producto');
    });
}
```

#### Pedidos (JavaScript)
```javascript
// Crear nuevo pedido con validación
function crearPedido() {
    const pedidoData = {
        items: itemsActuales.map(item => ({
            productoId: item.productoId,
            cantidad: item.cantidad
        }))
    };
    
    fetch('/pedido/api/pedidos', {
        method: 'POST',
        headers: {
            'Content-Type': 'application/json',
        },
        body: JSON.stringify(pedidoData)
    })
    .then(response => {
        if (!response.ok) {
            throw new Error(`HTTP ${response.status}: ${response.statusText}`);
        }
        return response.json();
    })
    .then(pedido => {
        bootstrap.Modal.getInstance(document.getElementById('nuevoPedidoModal')).hide();
        cargarPedidos(); // Recargar lista
        limpiarCarrito();
        mostrarExito(`Pedido #${pedido.id} creado exitosamente por $${pedido.total.toFixed(2)}`);
    })
    .catch(error => {
        console.error('Error al crear pedido:', error);
        mostrarError(`Error al crear pedido: ${error.message}`);
    });
}
```

### Manejo de Errores
```javascript
// Manejo global de errores de API
function manejarErrorApi(error, operacion) {
    console.error(`Error en ${operacion}:`, error);
    
    let mensaje = `Error en ${operacion}`;
    
    if (error instanceof TypeError) {
        mensaje += ': Problema de conectividad con el servidor';
    } else if (error.message) {
        mensaje += `: ${error.message}`;
    }
    
    mostrarError(mensaje);
}

// Sistema de notificaciones
function mostrarError(mensaje) {
    const alertDiv = document.createElement('div');
    alertDiv.className = 'alert alert-danger alert-dismissible fade show';
    alertDiv.innerHTML = `
        ${mensaje}
        <button type="button" class="btn-close" data-bs-dismiss="alert"></button>
    `;
    document.querySelector('main').prepend(alertDiv);
    
    // Auto-dismiss después de 5 segundos
    setTimeout(() => {
        alertDiv.remove();
    }, 5000);
}
```

## 🎨 UI/UX Features

### Componentes Interactivos

#### Modales Dinámicos
```javascript
// Modal para agregar/editar productos
function mostrarModalProducto(producto = null) {
    const modal = document.getElementById('productoModal');
    const form = modal.querySelector('form');
    
    if (producto) {
        // Modo edición
        form.querySelector('#productoId').value = producto.id;
        form.querySelector('#nombre').value = producto.nombre;
        form.querySelector('#precio').value = producto.precio;
        modal.querySelector('.modal-title').textContent = 'Editar Producto';
    } else {
        // Modo creación
        form.reset();
        modal.querySelector('.modal-title').textContent = 'Nuevo Producto';
    }
    
    new bootstrap.Modal(modal).show();
}
```

#### Carrito de Compras
```javascript
// Gestión del carrito en creación de pedidos
let itemsCarrito = [];

function agregarAlCarrito(producto) {
    const itemExistente = itemsCarrito.find(item => item.productoId === producto.id);
    
    if (itemExistente) {
        itemExistente.cantidad++;
    } else {
        itemsCarrito.push({
            productoId: producto.id,
            nombre: producto.nombre,
            precio: producto.precio,
            cantidad: 1
        });
    }
    
    actualizarVistaCarrito();
    calcularTotal();
}

function actualizarVistaCarrito() {
    const carritoContainer = document.getElementById('itemsCarrito');
    
    if (itemsCarrito.length === 0) {
        carritoContainer.innerHTML = '<p class="text-muted">No hay items en el carrito</p>';
        return;
    }
    
    let html = '';
    itemsCarrito.forEach(item => {
        html += `
            <div class="card mb-2">
                <div class="card-body p-2">
                    <div class="d-flex justify-content-between align-items-center">
                        <div>
                            <strong>${item.nombre}</strong><br>
                            <small class="text-muted">$${item.precio.toFixed(2)} x ${item.cantidad}</small>
                        </div>
                        <div class="btn-group btn-group-sm">
                            <button class="btn btn-outline-secondary" onclick="cambiarCantidad(${item.productoId}, ${item.cantidad - 1})">-</button>
                            <span class="btn btn-outline-secondary">${item.cantidad}</span>
                            <button class="btn btn-outline-secondary" onclick="cambiarCantidad(${item.productoId}, ${item.cantidad + 1})">+</button>
                            <button class="btn btn-outline-danger" onclick="removerDelCarrito(${item.productoId})">
                                <i class="bi bi-trash"></i>
                            </button>
                        </div>
                    </div>
                </div>
            </div>
        `;
    });
    
    carritoContainer.innerHTML = html;
}
```

### Validación de Formularios
```javascript
// Validación en tiempo real
function validarFormularioProducto() {
    const nombre = document.getElementById('nombre').value.trim();
    const precio = parseFloat(document.getElementById('precio').value);
    
    let isValid = true;
    let errores = [];
    
    if (!nombre || nombre.length < 2) {
        errores.push('El nombre debe tener al menos 2 caracteres');
        isValid = false;
    }
    
    if (isNaN(precio) || precio <= 0) {
        errores.push('El precio debe ser un número mayor a 0');
        isValid = false;
    }
    
    const botonGuardar = document.getElementById('btnGuardarProducto');
    botonGuardar.disabled = !isValid;
    
    // Mostrar errores
    const errorContainer = document.getElementById('erroresValidacion');
    if (errores.length > 0) {
        errorContainer.innerHTML = `
            <div class="alert alert-danger">
                <ul class="mb-0">
                    ${errores.map(error => `<li>${error}</li>`).join('')}
                </ul>
            </div>
        `;
    } else {
        errorContainer.innerHTML = '';
    }
    
    return isValid;
}
```

## 🧪 Testing de la Interfaz

### Pruebas Manuales
```bash
# URLs para testing
curl http://localhost:5000/                     # Página principal
curl http://localhost:5000/Productos            # Gestión de productos  
curl http://localhost:5000/Pedidos              # Gestión de pedidos

# APIs a través del gateway
curl http://localhost:5000/catalogo/api/productos
curl http://localhost:5000/pedido/api/pedidos
```

### Casos de Prueba UI

1. **Navegación Principal**
   - ✅ Todos los enlaces funcionan
   - ✅ Diseño responsive en móvil/desktop
   - ✅ Iconos se cargan correctamente

2. **Gestión de Productos**
   - ✅ Carga inicial de productos
   - ✅ Crear producto nuevo
   - ✅ Editar producto existente
   - ✅ Eliminar producto con confirmación
   - ✅ Validación de formularios

3. **Gestión de Pedidos**
   - ✅ Listar pedidos existentes
   - ✅ Crear pedido con múltiples productos
   - ✅ Ver detalles completos del pedido
   - ✅ Cálculo correcto de totales
   - ✅ Validación de productos inexistentes

## 📦 Docker Configuration

### Dockerfile
```dockerfile
FROM mcr.microsoft.com/dotnet/sdk:9.0 AS build
WORKDIR /src

COPY ["ApiGateway.csproj", "./"]
RUN dotnet restore "./ApiGateway.csproj"

COPY . .
RUN dotnet publish "ApiGateway.csproj" -c Release -o /app/publish

FROM mcr.microsoft.com/dotnet/aspnet:9.0 AS runtime
WORKDIR /app

ENV ASPNETCORE_URLS=http://+:80

COPY --from=build /app/publish .

ENTRYPOINT ["dotnet", "ApiGateway.dll"]
```

### Docker Compose
```yaml
apigateway:
  build:
    context: ./ApiGateway
    dockerfile: Dockerfile
  depends_on:
    - catalogo
    - pedido
  environment:
    - ASPNETCORE_URLS=http://+:80
    - ReverseProxy__Clusters__catalogo__Destinations__c1__Address=http://catalogo:80/
    - ReverseProxy__Clusters__pedido__Destinations__p1__Address=http://pedido:80/
  ports:
    - "5000:80"
  networks:
    - microservices-net
```

## 🔒 Seguridad y Configuración

### Configuración de Producción
```csharp
// Configuraciones adicionales para producción
if (app.Environment.IsProduction())
{
    app.UseHsts();                    // HTTP Strict Transport Security
    app.UseHttpsRedirection();        // Redirección HTTPS
}

// Headers de seguridad
app.Use(async (context, next) =>
{
    context.Response.Headers.Add("X-Frame-Options", "DENY");
    context.Response.Headers.Add("X-Content-Type-Options", "nosniff");
    context.Response.Headers.Add("X-XSS-Protection", "1; mode=block");
    await next();
});
```

### CORS Configuration
```csharp
// Para APIs cross-origin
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

## 🐛 Solución de Problemas

### Problemas Comunes

1. **YARP no enruta correctamente**
   ```
   HTTP 404 en /catalogo/api/productos
   ```
   **Solución:** Verificar orden de middleware, Razor Pages debe ir antes que YARP.

2. **Archivos estáticos no cargan**
   ```
   404 en /css/site.css
   ```
   **Solución:** Verificar que `app.UseStaticFiles()` esté configurado antes del routing.

3. **JavaScript errors**
   ```
   TypeError: Cannot read property 'json' of undefined
   ```
   **Solución:** Verificar que los microservicios backend estén funcionando.

### Debug y Desarrollo
```bash
# Ejecutar en modo desarrollo con hot reload
dotnet watch run

# Ver logs detallados de YARP
{
  "Logging": {
    "LogLevel": {
      "Yarp": "Information"
    }
  }
}
```

## 📊 Performance y Optimización

### Optimizaciones Implementadas
- ✅ **CDN para Bootstrap** - Carga más rápida de CSS/JS
- ✅ **Minificación automática** - Archivos CSS/JS optimizados
- ✅ **Caching de archivos estáticos** - Headers de cache apropiados
- ✅ **Lazy loading** - Carga bajo demanda de datos

### Métricas de Rendimiento
```javascript
// Medición de tiempo de carga de páginas
performance.mark('page-start');
window.addEventListener('load', () => {
    performance.mark('page-end');
    performance.measure('page-load', 'page-start', 'page-end');
    const measure = performance.getEntriesByName('page-load')[0];
    console.log(`Página cargada en ${measure.duration}ms`);
});
```

## 📚 Documentación Adicional

- **README Principal:** [../README.md](../README.md)
- **CatalogoService:** [../CatalogoService/README.md](../CatalogoService/README.md)
- **PedidoService:** [../PedidoService/README.md](../PedidoService/README.md)
- **Bootstrap 5 Docs:** https://getbootstrap.com/docs/5.3/
- **YARP Documentation:** https://microsoft.github.io/reverse-proxy/

---

**Última actualización:** Agosto 2025  
**Versión:** 1.0  
**Autor:** Laboratorio de Arquitectura de Software
