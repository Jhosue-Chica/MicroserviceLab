# INFORME DE LABORATORIO
## Implementación de Arquitectura de Microservicios con .NET 9 y Docker

---

### INFORMACIÓN DEL LABORATORIO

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
| **Tema:** | Implementación de una aplicación por microservicios |
| **Fecha de realización:** | 14 de Agosto de 2025 |

---

## 1. INTRODUCCIÓN

El presente informe documenta la implementación completa de una arquitectura de microservicios utilizando .NET 9, Entity Framework Core, y Docker. La práctica consistió en desarrollar dos microservicios independientes (CatalogoService y PedidoService) que se comunican entre sí a través de HTTP, junto con un API Gateway implementado con YARP (Yet Another Reverse Proxy) para unificar el acceso a los servicios.

Los microservicios representan un patrón arquitectónico que divide una aplicación en servicios pequeños e independientes, cada uno ejecutándose en su propio proceso y comunicándose mediante mecanismos ligeros, típicamente APIs HTTP. Esta arquitectura permite mayor escalabilidad, mantenibilidad y flexibilidad en el desarrollo de aplicaciones complejas.

*[Espacio para imagen: Diagrama de arquitectura general de microservicios]*

---

## 2. OBJETIVOS ALCANZADOS

### 2.1 Objetivos Principales

Durante el desarrollo del laboratorio se lograron cumplir todos los objetivos establecidos:

- **Construcción de microservicios independientes**: Se implementaron exitosamente dos servicios autónomos utilizando Minimal APIs de .NET 9, cada uno con responsabilidades específicas y bien definidas.

- **Persistencia de datos distribuida**: Se configuraron bases de datos separadas utilizando Entity Framework Core con SQL Server, implementando el patrón Database per Service, fundamental en arquitecturas de microservicios.

- **Comunicación entre servicios**: Se estableció comunicación HTTP entre PedidoService y CatalogoService para validación de productos, demostrando la integración entre servicios distribuidos.

- **Implementación de API Gateway**: Se configuró YARP como proxy reverso para centralizar el acceso a los microservicios, proporcionando un punto de entrada unificado.

- **Containerización completa**: Todos los servicios fueron dockerizados y orquestados mediante Docker Compose, facilitando el despliegue y la gestión del ecosistema completo.

*[Espacio para imagen: Captura de pantalla de la solución en Visual Studio]*

---

## 3. DESARROLLO E IMPLEMENTACIÓN

### 3.1 Configuración del Entorno de Desarrollo

El proyecto se inició creando una solución de Visual Studio con tres proyectos principales: CatalogoService, PedidoService y ApiGateway. Cada proyecto fue configurado como una aplicación web ASP.NET Core, utilizando .NET 9 como framework de desarrollo.

La estructura de la solución se organizó de manera que cada microservicio mantuviera su independencia, con sus propios modelos, contextos de base de datos y lógica de negocio. Esta separación es crucial para mantener el principio de autonomía de los microservicios.

*[Espacio para imagen: Estructura de carpetas del proyecto en el Explorador de Soluciones]*

### 3.2 Implementación de CatalogoService

El CatalogoService se desarrolló como el primer microservicio, encargado de la gestión del catálogo de productos. Se implementó utilizando Minimal APIs, un enfoque ligero introducido en .NET 6 que permite crear APIs con menos código ceremonial.

La base de datos CatalogoDb fue diseñada con una tabla Productos que incluye campos para Id, Nombre, Precio y FechaCreacion. Se utilizó Entity Framework Core para la gestión de datos, implementando operaciones CRUD completas (Create, Read, Update, Delete) a través de endpoints REST.

El modelo Producto se definió como una clase simple con propiedades para identificador, nombre y precio. El contexto de Entity Framework (CatalogoContext) se configuró para manejar la tabla de productos y las migraciones automáticas.

*[Espacio para imagen: Código del modelo Producto y CatalogoContext]*

### 3.3 Implementación de PedidoService

El PedidoService representa un microservicio más complejo que gestiona los pedidos del sistema. Este servicio demuestra la comunicación entre microservicios al validar la existencia de productos consultando al CatalogoService antes de crear un pedido.

La base de datos PedidoDb contiene dos tablas principales: Pedidos y PedidoItems. La tabla Pedidos almacena información general del pedido (fecha, total), mientras que PedidoItems mantiene el detalle de cada producto incluido en el pedido con cantidad y precio unitario al momento de la compra.

Una característica importante de este servicio es la implementación de un HttpClient configurado para comunicarse con CatalogoService. Antes de crear un pedido, el sistema valida que todos los productos existen y obtiene sus precios actuales, asegurando la consistencia de datos entre servicios.

*[Espacio para imagen: Diagrama de la base de datos PedidoDb con las relaciones entre tablas]*

### 3.4 Configuración del API Gateway

El API Gateway se implementó utilizando YARP (Yet Another Reverse Proxy), una biblioteca de Microsoft diseñada para crear proxies reversos de alto rendimiento. Este componente actúa como punto de entrada único para todos los microservicios, proporcionando enrutamiento, balanceo de carga y otras funcionalidades transversales.

La configuración de YARP se realizó en el archivo appsettings.json, definiendo rutas que mapean peticiones con prefijos específicos (/catalogo/, /pedido/) hacia los microservicios correspondientes. Esta configuración permite que los clientes accedan a todos los servicios a través de una única URL base.

Además del proxy reverso, se implementó una interfaz web utilizando Razor Pages para proporcionar una experiencia de usuario completa. La interfaz incluye páginas para gestión de productos y pedidos con funcionalidades CRUD implementadas mediante JavaScript y AJAX.

*[Espacio para imagen: Configuración YARP en appsettings.json]*

---

## 4. CONTAINERIZACIÓN Y ORQUESTACIÓN

### 4.1 Dockerización de los Servicios

Cada microservicio fue containerizado utilizando Docker con un enfoque de multi-stage build. Los Dockerfiles implementan una estrategia de dos etapas: una para compilación utilizando la imagen SDK de .NET 9, y otra para ejecución con la imagen runtime más ligera.

Esta estrategia optimiza el tamaño final de las imágenes, incluyendo únicamente los binarios necesarios para la ejecución y excluyendo las herramientas de desarrollo y código fuente. Cada contenedor se configuró para exponer el puerto 80 internamente y aceptar conexiones HTTP.

Los Dockerfiles también incluyen configuración de variables de entorno para las cadenas de conexión y URLs de servicios, permitiendo que los contenedores se adapten a diferentes entornos de despliegue sin necesidad de recompilar las imágenes.

*[Espacio para imagen: Dockerfile de uno de los microservicios]*

### 4.2 Orquestación con Docker Compose

La orquestación del sistema completo se realizó mediante Docker Compose, que permite definir y ejecutar aplicaciones multi-contenedor. El archivo docker-compose.yml define cuatro servicios principales: sqlserver, catalogo, pedido y apigateway.

SQL Server se configuró como un contenedor separado utilizando la imagen oficial de Microsoft SQL Server 2022. Este enfoque simula un entorno de producción donde la base de datos es un servicio independiente compartido por múltiples aplicaciones.

La configuración incluye una red personalizada (microservices-net) que permite la comunicación entre contenedores utilizando nombres de servicio como hostnames. Esto facilita la resolución de nombres y la comunicación entre microservicios sin depender de direcciones IP específicas.

*[Espacio para imagen: Archivo docker-compose.yml completo]*

---

## 5. CONFIGURACIÓN DE BASE DE DATOS

### 5.1 Diseño de la Base de Datos Distribuida

Se implementó el patrón "Database per Service", donde cada microservicio mantiene su propia base de datos independiente. Este enfoque asegura el desacoplamiento completo entre servicios y permite que cada uno evolucione independientemente sin afectar a los demás.

CatalogoDb se diseñó con una estructura simple que incluye la tabla Productos con campos esenciales para la gestión del catálogo. Se agregaron índices sobre campos frecuentemente consultados para optimizar el rendimiento de las búsquedas.

PedidoDb implementa un diseño más complejo con relaciones entre Pedidos y PedidoItems. La tabla PedidoItems incluye una columna calculada (Subtotal) que demuestra características avanzadas de SQL Server, y claves foráneas para mantener la integridad referencial.

*[Espacio para imagen: Esquemas de las bases de datos CatalogoDb y PedidoDb]*

### 5.2 Migraciones y Entity Framework Core

Entity Framework Core se configuró para manejar automáticamente la creación de bases de datos y aplicación de migraciones. Esta funcionalidad es especialmente útil en entornos containerizados donde las bases de datos pueden recrearse frecuentemente.

Los contextos de Entity Framework (CatalogoContext y PedidoContext) se configuraron con cadenas de conexión que apuntan al contenedor de SQL Server. La configuración incluye opciones de seguridad como TrustServerCertificate para permitir conexiones en entornos de desarrollo.

El sistema utiliza migraciones code-first, donde los modelos de datos se definen en código C# y Entity Framework genera automáticamente las estructuras de base de datos correspondientes. Esto asegura consistencia entre el código y la base de datos.

*[Espacio para imagen: Código de configuración de Entity Framework en Program.cs]*

---

## 6. INTERFAZ DE USUARIO Y EXPERIENCIA DEL USUARIO

### 6.1 Desarrollo de la Interfaz Web

Se desarrolló una interfaz web completa utilizando Razor Pages, Bootstrap 5 y JavaScript moderno. La interfaz proporciona una experiencia de usuario intuitiva para interactuar con los microservicios sin necesidad de herramientas adicionales como Postman.

La página principal presenta un dashboard con navegación hacia las diferentes secciones del sistema. Se implementaron páginas separadas para gestión de productos y pedidos, cada una con funcionalidades CRUD completas implementadas mediante JavaScript y llamadas AJAX a las APIs.

La interfaz utiliza componentes de Bootstrap como modales, tablas responsive y formularios validados para proporcionar una experiencia moderna y professional. Se incluyeron iconos de Bootstrap Icons para mejorar la usabilidad y comprensión visual.

*[Espacio para imagen: Captura de pantalla de la página principal del sistema]*

### 6.2 Gestión de Productos

La página de productos permite visualizar el catálogo completo en formato de tabla responsive. Los usuarios pueden agregar nuevos productos mediante un modal que incluye validación de formularios tanto del lado cliente como del servidor.

Las operaciones de edición y eliminación se implementaron con confirmaciones de usuario y retroalimentación visual inmediata. La página se actualiza dinámicamente sin necesidad de recargar completamente, proporcionando una experiencia fluida.

Se implementó manejo de errores robusto que muestra mensajes informativos cuando ocurren problemas de conectividad o validación. Esto es especialmente importante en arquitecturas distribuidas donde pueden ocurrir fallos de comunicación entre servicios.

*[Espacio para imagen: Página de gestión de productos con el modal de agregar producto abierto]*

### 6.3 Gestión de Pedidos

La funcionalidad de pedidos demuestra la comunicación entre microservicios desde la perspectiva del usuario final. Al crear un pedido, la interfaz obtiene la lista de productos disponibles del CatalogoService y permite al usuario seleccionar items y cantidades.

El sistema calcula automáticamente subtotales y totales, proporcionando retroalimentación inmediata sobre el costo del pedido. La validación de productos se realiza en tiempo real, asegurando que solo se pueden agregar productos existentes y disponibles.

La visualización de pedidos incluye una tabla con información resumida y funcionalidad para ver detalles completos de cada pedido, incluyendo todos los items y sus precios al momento de la compra.

*[Espacio para imagen: Página de gestión de pedidos mostrando la lista de pedidos existentes]*

---

## 7. COMUNICACIÓN ENTRE MICROSERVICIOS

### 7.1 Protocolo HTTP para Integración

La comunicación entre PedidoService y CatalogoService se implementó utilizando HTTP como protocolo de transporte. Esta decisión se basó en la simplicidad, universalidad y capacidad de debugging del protocolo HTTP en comparación con alternativas como gRPC o mensajería asíncrona.

Se configuró un HttpClient en PedidoService específicamente para comunicarse con CatalogoService. La configuración incluye la URL base del servicio de catálogo y manejo de timeouts apropiados para evitar que fallos de red afecten la experiencia del usuario.

El flujo de comunicación ocurre durante la creación de pedidos, donde PedidoService valida la existencia de cada producto y obtiene su precio actual antes de confirmar el pedido. Esto asegura consistencia de datos y previene pedidos con productos inexistentes.

*[Espacio para imagen: Código de configuración del HttpClient en PedidoService]*

### 7.2 Manejo de Errores y Resiliencia

Se implementaron patrones de manejo de errores para gestionar situaciones donde CatalogoService no está disponible o retorna errores. El sistema valida las respuestas HTTP y proporciona mensajes de error específicos cuando la comunicación falla.

Aunque no se implementaron patrones avanzados como Circuit Breaker o Retry, el código base está preparado para incorporar estas funcionalidades utilizando bibliotecas como Polly. El manejo actual incluye validación de códigos de respuesta HTTP y deserialización segura de JSON.

La comunicación entre servicios también considera la posibilidad de datos inconsistentes, donde un producto podría eliminarse del catálogo después de ser referenciado en un pedido. El sistema mantiene los precios históricos en PedidoItems para preservar la integridad del pedido.

*[Espacio para imagen: Logs de comunicación entre servicios en la consola de Docker]*

---

## 8. DESPLIEGUE Y PRUEBAS

### 8.1 Proceso de Despliegue

El despliegue del sistema se realizó completamente mediante contenedores Docker orquestados con Docker Compose. Este enfoque permite replicar exactamente el mismo entorno en diferentes máquinas y sistemas operativos, eliminando problemas de compatibilidad.

El proceso de construcción incluye la compilación automática de cada microservicio dentro de sus respectivos contenedores, la aplicación de migraciones de base de datos y la configuración de la red de comunicación entre servicios. Todo el proceso se automatiza con un simple comando docker-compose up.

La configuración incluye mapeo de puertos que permite acceder a cada servicio tanto individualmente como a través del API Gateway. Esto facilita el debugging y testing durante el desarrollo, mientras que en producción solo se expondría el puerto del API Gateway.

*[Espacio para imagen: Terminal mostrando el proceso de construcción de contenedores con docker-compose]*

### 8.2 Pruebas de Funcionalidad

Se realizaron pruebas exhaustivas de todas las funcionalidades implementadas, incluyendo operaciones CRUD en productos, creación de pedidos con validación de productos, y navegación a través de la interfaz web. Todas las pruebas se ejecutaron exitosamente.

Las pruebas incluyeron escenarios de error como intentar crear pedidos con productos inexistentes, validar respuestas de error apropiadas, y verificar que los datos se persisten correctamente en las bases de datos respectivas.

Se validó específicamente la comunicación entre microservicios verificando que PedidoService consulta correctamente a CatalogoService y que los precios se actualizan apropiadamente en los pedidos basándose en la información actual del catálogo.

*[Espacio para imagen: Captura de pantalla mostrando un pedido creado exitosamente con múltiples productos]*

### 8.3 Datos de Demostración

Para facilitar la demostración del sistema, se poblaron las bases de datos con datos de prueba realistas. El catálogo incluye 8 productos diversos (laptops, periféricos, dispositivos móviles) con precios variados que simulan un catálogo real de productos tecnológicos.

Se crearon 3 pedidos de demostración con diferentes combinaciones de productos para mostrar la funcionalidad completa del sistema. Estos pedidos incluyen múltiples items con cantidades variables, demostrando el cálculo correcto de subtotales y totales.

Los datos de demostración permiten explorar todas las funcionalidades del sistema sin necesidad de crear contenido desde cero, facilitando la evaluación y demostración de las capacidades implementadas.

*[Espacio para imagen: Página web mostrando la lista completa de productos en el catálogo]*

---

## 9. RESULTADOS OBTENIDOS

### 9.1 Sistema Funcional Completo

Se logró implementar exitosamente una arquitectura de microservicios completamente funcional que cumple con todos los objetivos establecidos. El sistema demuestra principios fundamentales de microservicios como autonomía de servicios, comunicación mediante APIs HTTP, y persistencia distribuida.

El API Gateway funciona correctamente como punto de entrada unificado, enrutando peticiones hacia los microservicios apropiados y proporcionando una experiencia de usuario coherente. La interfaz web permite interactuar con todos los servicios de manera intuitiva y professional.

La comunicación entre PedidoService y CatalogoService opera sin problemas, validando productos y manteniendo consistencia de datos entre servicios independientes. Esto demuestra patrones reales de integración utilizados en sistemas distribuidos de producción.

*[Espacio para imagen: Dashboard principal mostrando navegación entre diferentes secciones]*

### 9.2 Arquitectura Escalable y Mantenible

La arquitectura implementada sigue buenas prácticas de microservicios que facilitan el mantenimiento y evolución futura del sistema. Cada servicio puede desarrollarse, desplegarse y escalarse independientemente sin afectar a los demás componentes.

La containerización con Docker proporciona portabilidad y facilita el despliegue en diferentes entornos, desde desarrollo local hasta producción en la nube. La orquestación con Docker Compose simplifica la gestión del ecosistema completo de servicios.

El uso de .NET 9 y tecnologías modernas como Minimal APIs y Entity Framework Core asegura que el sistema utilice las mejores prácticas actuales de desarrollo, facilitando el mantenimiento y la incorporación de nuevas funcionalidades.

*[Espacio para imagen: Arquitectura final del sistema con todos los componentes funcionando]*

---

## 10. CONCLUSIONES

### 10.1 Logros Técnicos

La implementación exitosa de la arquitectura de microservicios demostró la viabilidad de utilizar .NET 9 y tecnologías modernas para construir sistemas distribuidos robustos y escalables. Se logró crear un ecosistema completo que incluye múltiples servicios independientes, comunicación entre servicios, persistencia distribuida y una interfaz de usuario moderna.

La utilización de Docker y Docker Compose facilitó significativamente el despliegue y la gestión del sistema, demostrando cómo la containerización simplifica la operación de arquitecturas complejas. El sistema puede ejecutarse de manera consistente en cualquier entorno que soporte Docker, eliminando problemas de compatibilidad y configuración.

### 10.2 Aprendizajes sobre Microservicios

El desarrollo del laboratorio proporcionó experiencia práctica con patrones y desafíos reales de microservicios, incluyendo la gestión de datos distribuidos, comunicación entre servicios, y coordinación de despliegues. Se comprendió la importancia del diseño cuidadoso de APIs para mantener contratos estables entre servicios.

La implementación del API Gateway demostró su valor como componente central para simplificar el acceso cliente y proporcionar funcionalidades transversales. YARP se mostró como una solución robusta y flexible para implementar proxies reversos en el ecosistema .NET.

---

## 11. RECOMENDACIONES

### 11.1 Mejoras Futuras

Para evolucionar el sistema hacia un entorno de producción, se recomienda implementar patrones de resiliencia como Circuit Breaker, Retry con backoff exponencial, y timeouts configurables en la comunicación entre servicios. Esto mejoraría la robustez del sistema ante fallos temporales de red o servicios.

Se sugiere implementar observabilidad completa mediante logging estructurado, métricas de aplicación y trazabilidad distribuida. Herramientas como OpenTelemetry, Prometheus y Grafana proporcionarían visibilidad necesaria para operar el sistema en producción de manera efectiva.

### 11.2 Escalabilidad y Seguridad

Para mejorar la escalabilidad, se recomienda implementar balanceadores de carga y configurar múltiples instancias de cada microservicio. El API Gateway podría configurarse con políticas de rate limiting y autenticación/autorización para proteger los servicios backend.

La implementación de un service mesh como Istio o Linkerd proporcionaría funcionalidades avanzadas de gestión de tráfico, seguridad y observabilidad sin requerir cambios en el código de los microservicios. Esto facilitaría la operación del sistema a mayor escala.

---

## 12. REFERENCIAS Y ANEXOS

### 12.1 Tecnologías Utilizadas

- **.NET 9**: Framework de desarrollo principal
- **Entity Framework Core 9.0.8**: ORM para gestión de datos
- **SQL Server 2022**: Sistema de gestión de base de datos
- **Docker**: Plataforma de containerización
- **Docker Compose**: Orquestación de contenedores
- **YARP (Yet Another Reverse Proxy)**: API Gateway
- **Bootstrap 5**: Framework CSS para interfaz de usuario
- **JavaScript/AJAX**: Funcionalidad del lado cliente

### 12.2 Estructura Final del Proyecto

```
MicroserviceLab/
├── CatalogoService/
│   ├── Models/
│   ├── Data/
│   ├── Dockerfile
│   └── Program.cs
├── PedidoService/
│   ├── Models/
│   ├── Data/
│   ├── Dockerfile
│   └── Program.cs
├── ApiGateway/
│   ├── Pages/
│   ├── wwwroot/
│   ├── Dockerfile
│   └── Program.cs
├── docker-compose.yml
└── MicroserviceLab.sln
```

*[Espacio para imagen: Captura final del sistema en funcionamiento completo]*

---

**Informe elaborado por:** [Nombre del estudiante]  
**Fecha:** 14 de Agosto de 2025  
**Curso:** Arquitectura de Software - Nivel 8  
**Docente:** Armando Ortiz
