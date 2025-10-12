# Configuración de Docker para conectar a SQL Server local

## Requisitos previos

### 1. Habilitar autenticación SQL Server (no solo Windows Authentication)

1. Abre **SQL Server Management Studio (SSMS)**
2. Click derecho en el servidor → **Properties** → **Security**
3. Selecciona **"SQL Server and Windows Authentication mode"**
4. Click **OK**
5. **Reinicia el servicio de SQL Server**:
   - Abre **Services** (services.msc)
   - Busca "SQL Server (MSSQLSERVER)" o tu instancia
   - Click derecho → **Restart**

### 2. Crear un usuario SQL Server

Ejecuta este script en SSMS (o usa un usuario existente como `sa`):

```sql
USE [master]
GO

-- Crear login (si no existe)
IF NOT EXISTS (SELECT * FROM sys.server_principals WHERE name = 'fosuser')
BEGIN
    CREATE LOGIN [fosuser] WITH PASSWORD=N'YourSecurePassword123!',
    DEFAULT_DATABASE=[FosSystem],
    CHECK_POLICY=OFF
END
GO

USE [FosSystem]
GO

-- Crear usuario en la base de datos
IF NOT EXISTS (SELECT * FROM sys.database_principals WHERE name = 'fosuser')
BEGIN
    CREATE USER [fosuser] FOR LOGIN [fosuser]
END
GO

-- Asignar permisos de db_owner
ALTER ROLE [db_owner] ADD MEMBER [fosuser]
GO
```

### 3. Habilitar TCP/IP en SQL Server

1. Abre **SQL Server Configuration Manager**
2. Navega a **SQL Server Network Configuration** → **Protocols for MSSQLSERVER** (o tu instancia)
3. Click derecho en **TCP/IP** → **Enable**
4. Click derecho en **TCP/IP** → **Properties** → **IP Addresses**
5. Desplázate hasta **IPAll** y verifica que **TCP Port** sea **1433**
6. Click **OK** y **reinicia el servicio de SQL Server**

### 4. Configurar Firewall de Windows

Si usas el firewall de Windows, necesitas abrir el puerto 1433:

```powershell
# Ejecutar como Administrador en PowerShell
New-NetFirewallRule -DisplayName "SQL Server" -Direction Inbound -Protocol TCP -LocalPort 1433 -Action Allow
```

O manualmente:
1. Panel de Control → Sistema y seguridad → Firewall de Windows → Configuración avanzada
2. Reglas de entrada → Nueva regla
3. Tipo: Puerto → TCP → Puerto específico: 1433
4. Permitir la conexión → Siguiente → Finalizar

## Configuración de ejemplo

El proyecto necesita configurarse con credenciales válidas:
- **Usuario**: `fosuser` (o el que hayas creado)
- **Password**: `YourSecurePassword123!` (cámbialo por tu password real)
- **Base de datos**: `FosSystem`
- **Servidor**: `host.docker.internal` (resuelve a tu localhost desde Docker)

### Archivo de configuración

Edita `src/Presentation/FOS.Services.gRPC/appsettings.Docker.json`:
```json
{
  "ConnectionStrings": {
    "FosConnection": "Data Source=host.docker.internal;Initial Catalog=FosSystem;User Id=fosuser;Password=YourSecurePassword123!;Trust Server Certificate=True;TrustServerCertificate=True"
  }
}
```

⚠️ **Importante**: Reemplaza `fosuser` y `YourSecurePassword123!` con tus credenciales reales antes de ejecutar el contenedor.

## Cómo ejecutar

### Opción 1: Usar docker-compose (Recomendado)

```bash
# Construir y ejecutar en segundo plano
docker-compose up -d --build

# Ver logs en tiempo real
docker-compose logs -f fos-grpc-service

# Detener los servicios
docker-compose down
```

### Opción 2: Usar docker run directo

```bash
# Construir la imagen
docker build -t fos-grpc-service -f src/Presentation/FOS.Services.gRPC/Dockerfile .

# Ejecutar el contenedor
docker run -d \
  -p 8080:8080 \
  --name fos-grpc \
  --add-host host.docker.internal:host-gateway \
  -e ASPNETCORE_ENVIRONMENT=Docker \
  -e ASPNETCORE_URLS=http://+:8080 \
  fos-grpc-service

# Ver logs
docker logs -f fos-grpc

# Detener y eliminar
docker stop fos-grpc && docker rm fos-grpc
```

### Opción 3: Sobrescribir connection string con variable de entorno

Si quieres usar credenciales diferentes sin modificar archivos:

```bash
docker-compose up -d --build
# O con docker run:
docker run -d \
  -p 8080:8080 \
  --name fos-grpc \
  --add-host host.docker.internal:host-gateway \
  -e ASPNETCORE_ENVIRONMENT=Docker \
  -e ASPNETCORE_URLS=http://+:8080 \
  -e "ConnectionStrings__FosConnection=Data Source=host.docker.internal;Initial Catalog=FosSystem;User Id=TU_USUARIO;Password=TU_PASSWORD;Trust Server Certificate=True" \
  fos-grpc-service
```

## Verificar conexión

### 1. Verificar logs del contenedor

```bash
# Con docker-compose
docker-compose logs -f fos-grpc-service

# Con docker directo
docker logs -f fos-grpc
```

### 2. Probar el servicio gRPC

El servicio estará disponible en:
- **HTTP**: `http://localhost:8080`
- **gRPC Reflection**: Puedes usar herramientas como [grpcurl](https://github.com/fullstorydev/grpcurl) o [BloomRPC](https://github.com/bloomrpc/bloomrpc)

```bash
# Listar servicios disponibles (requiere grpcurl instalado)
grpcurl -plaintext localhost:8080 list

# Llamar al servicio de health check (si está configurado)
grpcurl -plaintext localhost:8080 common.CommonService/HealthCheck
```

### 3. Verificar conectividad desde el contenedor

Si hay problemas de conexión, entra al contenedor para debugging:

```bash
# Entrar al contenedor
docker exec -it fos-grpc /bin/bash

# Instalar herramientas de red
apt-get update && apt-get install -y iputils-ping telnet

# Probar resolución DNS
ping host.docker.internal

# Probar conexión a SQL Server
telnet host.docker.internal 1433
# Si conecta, verás algo como "Connected to host.docker.internal"
# Presiona Ctrl+] y luego "quit" para salir
```

## Solución de problemas comunes

### Error: "Cannot connect to SQL Server"

**Causas posibles**:
1. SQL Server no está corriendo
   - Verifica: `services.msc` → SQL Server (MSSQLSERVER)

2. TCP/IP no está habilitado
   - Verifica en SQL Server Configuration Manager

3. Firewall bloqueando el puerto 1433
   - Ejecuta el comando PowerShell mencionado arriba

4. Usuario o contraseña incorrectos
   - Verifica las credenciales en SSMS

### Error: "Login failed for user 'fosuser'"

- El usuario no existe o no tiene permisos
- Verifica que el usuario y password en appsettings.Docker.json sean correctos
- Ejecuta nuevamente el script de creación de usuario de la sección 2

### Error: "A network-related or instance-specific error occurred"

- SQL Server no está escuchando en TCP/IP
- Verifica que el puerto 1433 esté configurado en TCP/IP Properties

### El contenedor se ejecuta pero no responde

```bash
# Ver todos los logs desde el inicio
docker logs fos-grpc

# Verificar que el proceso está corriendo
docker exec fos-grpc ps aux

# Verificar variables de entorno
docker exec fos-grpc printenv | grep -i connection
```

## Notas importantes

### ⚠️ Puntos clave para recordar:

1. **`host.docker.internal`** es un hostname especial que Docker resuelve a la IP de tu máquina host
2. **NO uses `localhost` o `127.0.0.1`** desde dentro del contenedor - se refieren al contenedor mismo, no a tu máquina
3. **Autenticación de Windows no funciona desde Docker** - debes usar usuario/password SQL Server
4. **El puerto 8081 (HTTPS)** está comentado en docker-compose.yml porque requiere certificados adicionales
5. En **Linux/Mac**, `--add-host host.docker.internal:host-gateway` es necesario (ya incluido en los comandos)

### 🔒 Seguridad

Para producción, **NO incluyas contraseñas en archivos de configuración**. Usa en su lugar:
- Variables de entorno
- Docker secrets
- Azure Key Vault / AWS Secrets Manager
- Kubernetes secrets
