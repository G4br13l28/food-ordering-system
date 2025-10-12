# Food Ordering System (FOS) - gRPC Service

Sistema de pedidos de comida implementado con arquitectura limpia (Clean Architecture) y comunicación gRPC.

## ⚠️ Configuración Importante

**Antes de ejecutar este proyecto**, debes configurar las credenciales de base de datos en los archivos de configuración. Los archivos actuales contienen valores de ejemplo que deben ser reemplazados.

Ver: **[SECURITY-NOTES.md](SECURITY-NOTES.md)** para detalles de seguridad.

## 🚀 Inicio rápido

### Requisitos
- Docker Desktop
- SQL Server local (para desarrollo)
- .NET 8.0 SDK (para desarrollo local)

### Ejecutar con Docker

```bash
# 1. Configura tus credenciales en appsettings.Docker.json
# 2. Asegúrate de tener SQL Server corriendo localmente
# 3. Ejecuta el servicio con docker-compose
docker-compose up --build

# El servicio estará disponible en http://localhost:8080
```

## 📚 Documentación

- **[QUICK-START.md](QUICK-START.md)** - Guía rápida de inicio (⚡ empieza aquí)
- **[DOCKER-SETUP.md](DOCKER-SETUP.md)** - Guía completa para configurar Docker con SQL Server local
- **[docker-commands.md](docker-commands.md)** - Comandos útiles de Docker
- **[SECURITY-NOTES.md](SECURITY-NOTES.md)** - Notas importantes de seguridad y configuración y debugging

## 🏗️ Arquitectura

```
food-ordering-system/
├── src/
│   ├── Domain/               # Capa de dominio (entidades, value objects, agregados)
│   │   └── FOS.Domain/
│   ├── Application/          # Capa de aplicación (casos de uso, interfaces)
│   │   ├── FOS.Application.Interface/
│   │   └── FOS.Application.UseCases/
│   ├── Infrastructure/       # Capa de infraestructura (persistencia, servicios externos)
│   │   ├── FOS.Persistence/
│   │   └── FOS.Infrastructure/
│   └── Presentation/         # Capa de presentación (API gRPC)
│       └── FOS.Services.gRPC/
│           └── Protos/       # Archivos .proto
├── docker-compose.yml
└── Dockerfile
```

## 🔧 Configuración

### Configuración de Docker

- **Base de datos**: FosSystem
- **Usuario SQL**: fosuser (configurable en appsettings.Docker.json)
- **Servidor**: host.docker.internal (resuelve a localhost del host)
- **Puerto**: 8080 (HTTP)

⚠️ **Nota**: Debes editar `src/Presentation/FOS.Services.gRPC/appsettings.Docker.json` con tus credenciales de SQL Server antes de ejecutar.

### Variables de entorno

El proyecto usa `appsettings.Docker.json` para configuración de Docker. Para usar variables de entorno, copia `.env.example` a `.env` y actualiza `docker-compose.yml`.

## 📦 Servicios gRPC disponibles

- **CustomerService** - Gestión de clientes
- **RestaurantService** - Gestión de restaurantes
- **MenuService** - Gestión de menús y productos
- **OrderService** - Gestión de pedidos
- **PaymentService** - Gestión de pagos
- **DeliveryDriverService** - Gestión de conductores de entrega
- **CommonService** - Servicios comunes (health check, status)

## 🧪 Probar el servicio

### Con grpcurl

```bash
# Listar servicios disponibles
grpcurl -plaintext localhost:8080 list

# Health check
grpcurl -plaintext localhost:8080 common.CommonService/HealthCheck

# Obtener un cliente
grpcurl -plaintext -d '{"id": "123"}' localhost:8080 customer.CustomerService/GetCustomer
```

### Con herramientas GUI

- [BloomRPC](https://github.com/bloomrpc/bloomrpc)
- [Postman](https://www.postman.com/) (soporta gRPC)
- [grpcui](https://github.com/fullstorydev/grpcui)

## 🛠️ Desarrollo local (sin Docker)

```bash
# Restaurar dependencias
dotnet restore

# Compilar
dotnet build

# Ejecutar
cd src/Presentation/FOS.Services.gRPC
dotnet run
```

La aplicación usará `appsettings.Development.json` que está configurado para conectarse a SQL Server con autenticación de Windows.

## 🐛 Solución de problemas

Si tienes problemas de conexión a SQL Server desde Docker:

1. Verifica que SQL Server esté corriendo
2. Asegúrate de que TCP/IP está habilitado en SQL Server Configuration Manager
3. Verifica el firewall (puerto 1433)
4. Revisa los logs: `docker-compose logs -f`

Más detalles en [DOCKER-SETUP.md](DOCKER-SETUP.md)

## 📝 Comandos útiles

```bash
# Ver logs
docker-compose logs -f fos-grpc-service

# Reconstruir sin caché
docker-compose build --no-cache

# Entrar al contenedor
docker exec -it fos-grpc /bin/bash

# Ver todos los comandos disponibles
cat docker-commands.md
```

## 📄 Licencia

[Especificar licencia]

## 👥 Contribuidores

[Lista de contribuidores]
