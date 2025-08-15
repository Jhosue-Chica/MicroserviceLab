# 🏪 MicroStore - Arquitectura de Microservicios

> **Laboratorio de Arquitectura de Software - Universidad Católica del Ecuador**  
> **Docente:** Armando Ortiz | **Período:** 2025S0 | **Nivel:** 8

## 📋 Información del Proyecto

| Campo | Valor |
|-------|-------|
| **Práctica N°:** | 5 |
| **Tema:** | Implementación de una aplicación por microservicios |
| **Tecnologías:** | .NET 9, Entity Framework Core, Docker, YARP |
| **Base de Datos:** | SQL Server 2022 |

## 🏗️ Arquitectura del Sistema

```mermaid
graph TB
    Client[Cliente Web] --> Gateway[API Gateway :5000]
    Gateway --> Catalogo[CatalogoService :5001]
    Gateway --> Pedido[PedidoService :5002]
    Catalogo --> CatalogoDB[(CatalogoDb)]
    Pedido --> PedidoDB[(PedidoDb)]
    Pedido -.->|HTTP Client| Catalogo
    SQL[SQL Server :1433] --> CatalogoDB
    SQL --> PedidoDB
```

## 🚀 Inicio Rápido

### Prerrequisitos
- [Docker](https://www.docker.com/get-started) y Docker Compose
- [.NET 9 SDK](https://dotnet.microsoft.com/download/dotnet/9.0) (para desarrollo)
- [Visual Studio 2022](https://visualstudio.microsoft.com/) o [VS Code](https://code.visualstudio.com/)

### 🔧 Instalación y Ejecución

1. **Clonar el repositorio**
   ```bash
   git clone <repository-url>
   cd MicroserviceLab
   ```

2. **Levantar todos los servicios**
   ```bash
   docker-compose up --build
   ```

3. **Acceder a la aplicación**
   - **Aplicación Web:** http://localhost:5000
   - **API Gateway:** http://localhost:5000
   - **CatalogoService:** http://localhost:5001
   - **PedidoService:** http://localhost:5002
   - **SQL Server:** localhost:1433

### 🎯 URLs de Acceso

| Servicio | URL | Descripción |
|----------|-----|-------------|
| **MicroStore App** | http://localhost:5000 | Interfaz principal del usuario |
| **Gestión de Productos** | http://localhost:5000/Productos | CRUD de productos |
| **Gestión de Pedidos** | http://localhost:5000/Pedidos | CRUD de pedidos |
| **API Catálogo** | http://localhost:5000/catalogo/api/productos | API REST del catálogo |
| **API Pedidos** | http://localhost:5000/pedido/api/pedidos | API REST de pedidos |
| **Swagger Catálogo** | http://localhost:5001/swagger | Documentación API Catálogo |
| **Swagger Pedidos** | http://localhost:5002/swagger | Documentación API Pedidos |

## 🔗 Microservicios

### 📦 [CatalogoService](./CatalogoService/README.md)
**Puerto:** 5001 | **Base de Datos:** CatalogoDb

Gestiona el catálogo de productos del sistema.

**Funcionalidades:**
- ✅ CRUD completo de productos
- ✅ Validación de datos
- ✅ API REST con Swagger
- ✅ Persistencia con Entity Framework Core

**Endpoints principales:**
- `GET /api/productos` - Listar todos los productos
- `POST /api/productos` - Crear nuevo producto
- `GET /api/productos/{id}` - Obtener producto por ID
- `PUT /api/productos/{id}` - Actualizar producto
- `DELETE /api/productos/{id}` - Eliminar producto

### 🛒 [PedidoService](./PedidoService/README.md)
**Puerto:** 5002 | **Base de Datos:** PedidoDb

Gestiona los pedidos y se comunica con CatalogoService para validar productos.

**Funcionalidades:**
- ✅ Creación de pedidos con validación de productos
- ✅ Comunicación HTTP con CatalogoService
- ✅ Cálculo automático de totales
- ✅ Persistencia de items de pedido

**Endpoints principales:**
- `GET /api/pedidos` - Listar todos los pedidos
- `POST /api/pedidos` - Crear nuevo pedido
- `GET /api/pedidos/{id}` - Obtener pedido por ID

### 🌐 [ApiGateway](./ApiGateway/README.md)
**Puerto:** 5000 | **Proxy:** YARP

Punto de entrada unificado con interfaz web y proxy reverso.

**Funcionalidades:**
- ✅ Proxy reverso con YARP
- ✅ Interfaz web con Razor Pages
- ✅ Enrutamiento automático a microservicios
- ✅ UI moderna con Bootstrap 5

## 🗄️ Base de Datos

### Esquema CatalogoDb
```sql
Productos
├── Id (int, PK, Identity)
├── Nombre (nvarchar(200))
├── Precio (decimal(18,2))
└── FechaCreacion (datetime2)
```

### Esquema PedidoDb
```sql
Pedidos
├── Id (int, PK, Identity)
├── Fecha (datetime2)
└── Total (decimal(18,2))

PedidoItems
├── PedidoId (int, PK, FK)
├── ProductoId (int, PK)
├── Cantidad (int)
├── PrecioUnitario (decimal(18,2))
└── Subtotal (calculated column)
```

## 🔄 Flujo de Comunicación

1. **Cliente** accede a la interfaz web a través del **API Gateway**
2. **API Gateway** enruta las peticiones a los microservicios correspondientes
3. **PedidoService** valida productos consultando **CatalogoService** vía HTTP
4. Cada servicio persiste datos en su base de datos independiente
5. Las respuestas se retornan al cliente a través del **API Gateway**

## 🛠️ Desarrollo Local

### Ejecutar sin Docker
```bash
# Terminal 1 - SQL Server (requiere Docker)
docker run -e 'ACCEPT_EULA=Y' -e 'SA_PASSWORD=1234@SQL' -p 1433:1433 mcr.microsoft.com/mssql/server:2022-latest

# Terminal 2 - CatalogoService
cd CatalogoService
dotnet run

# Terminal 3 - PedidoService  
cd PedidoService
dotnet run

# Terminal 4 - ApiGateway
cd ApiGateway
dotnet run
```

### Comandos Útiles

```bash
# Ver logs de todos los servicios
docker-compose logs -f

# Ver logs de un servicio específico
docker-compose logs -f catalogo

# Reconstruir un servicio específico
docker-compose up --build apigateway

# Limpiar contenedores y volúmenes
docker-compose down -v
docker system prune -f
```

## 🧪 Datos de Prueba

El sistema incluye datos de demostración precargados:

### Productos Disponibles
- Laptop ($999.99)
- Mouse ($25.50)
- Teclado Mecánico ($89.99)
- Monitor 24 pulgadas ($299.99)
- Auriculares Gaming ($129.50)
- Webcam HD ($59.99)
- Disco SSD 500GB ($79.99)
- Memoria RAM 16GB ($149.99)
- Smartphone ($699.99)
- Tablet 10 pulgadas ($349.99)

### Pedidos de Ejemplo
- **Pedido #1:** 2x Teclado + 1x Monitor + 1x Webcam = $529.98
- **Pedido #2:** 1x Auriculares + 1x SSD = $229.48
- **Pedido #3:** 1x Smartphone + 1x Tablet = $1049.97

## 🔍 Testing

### Probar APIs manualmente

```bash
# Listar productos
curl http://localhost:5000/catalogo/api/productos

# Crear producto
curl -X POST http://localhost:5000/catalogo/api/productos \
  -H "Content-Type: application/json" \
  -d '{"nombre": "Nuevo Producto", "precio": 99.99}'

# Crear pedido
curl -X POST http://localhost:5000/pedido/api/pedidos \
  -H "Content-Type: application/json" \
  -d '{"items": [{"productoId": 1, "cantidad": 2}]}'
```

## 📊 Monitoreo

### Estado de los Servicios
```bash
# Verificar que todos los contenedores estén ejecutándose
docker ps

# Verificar conectividad de los servicios
curl http://localhost:5000/catalogo/api/productos
curl http://localhost:5000/pedido/api/pedidos
```

### Health Checks
- **CatalogoService:** http://localhost:5001/api/productos
- **PedidoService:** http://localhost:5002/api/pedidos
- **API Gateway:** http://localhost:5000

## 🚨 Solución de Problemas

### Problemas Comunes

1. **Puerto en uso**
   ```bash
   # Verificar puertos ocupados
   netstat -ano | findstr :5000
   # Cambiar puertos en docker-compose.yml si es necesario
   ```

2. **Error de conexión a base de datos**
   ```bash
   # Verificar que SQL Server esté ejecutándose
   docker logs microservicelab-sqlserver-1
   # Esperar unos segundos más para que SQL Server inicie completamente
   ```

3. **Servicios no se comunican**
   ```bash
   # Verificar la red de Docker
   docker network ls
   docker network inspect microservicelab_microservices-net
   ```

4. **Limpiar y reiniciar**
   ```bash
   docker-compose down -v
   docker system prune -f
   docker-compose up --build
   ```

## 📁 Estructura del Proyecto

```
MicroserviceLab/
├── 📁 CatalogoService/          # Microservicio de catálogo
│   ├── 📁 Models/               # Modelos de datos
│   ├── 📁 Data/                 # Contexto EF Core
│   ├── 📄 Dockerfile            # Container del servicio
│   ├── 📄 Program.cs            # Punto de entrada
│   └── 📄 README.md             # Documentación específica
├── 📁 PedidoService/            # Microservicio de pedidos
│   ├── 📁 Models/               # Modelos de datos
│   ├── 📁 Data/                 # Contexto EF Core
│   ├── 📄 Dockerfile            # Container del servicio
│   ├── 📄 Program.cs            # Punto de entrada
│   └── 📄 README.md             # Documentación específica
├── 📁 ApiGateway/               # API Gateway y UI
│   ├── 📁 Pages/                # Razor Pages
│   ├── 📁 wwwroot/              # Archivos estáticos
│   ├── 📄 Dockerfile            # Container del gateway
│   ├── 📄 Program.cs            # Configuración YARP
│   └── 📄 README.md             # Documentación específica
├── 📄 docker-compose.yml       # Orquestación de servicios
├── 📄 MicroserviceLab.sln      # Solución de Visual Studio
├── 📄 README.md                 # Este archivo
└── 📄 Informe_Microservicios.md # Informe académico
```

## 🎓 Información Académica

### Objetivos del Laboratorio
- ✅ Implementar arquitectura de microservicios
- ✅ Utilizar .NET 9 con Minimal APIs
- ✅ Configurar persistencia distribuida con EF Core
- ✅ Implementar comunicación HTTP entre servicios
- ✅ Configurar API Gateway con YARP
- ✅ Containerizar con Docker y Docker Compose

### Conceptos Implementados
- **Database per Service:** Cada microservicio tiene su propia BD
- **API Gateway Pattern:** Punto de entrada unificado
- **Service Communication:** HTTP síncrono entre servicios
- **Containerization:** Todos los servicios containerizados
- **Distributed Data:** Datos distribuidos entre servicios

## 🤝 Contribución

Este es un proyecto académico. Para contribuir:

1. Fork el proyecto
2. Crea una rama feature (`git checkout -b feature/nueva-funcionalidad`)
3. Commit tus cambios (`git commit -am 'Agrega nueva funcionalidad'`)
4. Push a la rama (`git push origin feature/nueva-funcionalidad`)
5. Crea un Pull Request

## 📜 Licencia

Este proyecto es para fines educativos como parte del curso de Arquitectura de Software.

---

## 📞 Soporte

**Docente:** Armando Ortiz  
**Curso:** Arquitectura de Software - Nivel 8  
**Universidad:** Universidad Católica del Ecuador  
**Período:** 2025S0

Para problemas técnicos, revisar la sección de [Solución de Problemas](#-solución-de-problemas) o consultar los READMEs específicos de cada servicio.

---

*⭐ Si este proyecto te fue útil para aprender microservicios, dale una estrella!*
