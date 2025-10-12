# 🚀 Guía de inicio rápido - FOS gRPC Service con Docker

## ⚡ TL;DR - Ejecutar ahora

```bash
docker-compose up --build
```

El servicio estará disponible en **http://localhost:8080**

---

## ✅ Pre-requisitos (5 minutos)

### 1. Configurar SQL Server

Ejecuta este script en **SQL Server Management Studio (SSMS)**:

```sql
-- Habilitar autenticación SQL
-- Ve a: Server Properties → Security → "SQL Server and Windows Authentication mode"
-- Luego reinicia SQL Server service

-- Crear usuario (si no existe)
USE [master]
GO
IF NOT EXISTS (SELECT * FROM sys.server_principals WHERE name = 'fosuser')
BEGIN
    CREATE LOGIN [fosuser] WITH PASSWORD=N'YourSecurePassword123!', CHECK_POLICY=OFF
END
GO

USE [FosSystem]
GO
IF NOT EXISTS (SELECT * FROM sys.database_principals WHERE name = 'fosuser')
BEGIN
    CREATE USER [fosuser] FOR LOGIN [fosuser]
    ALTER ROLE [db_owner] ADD MEMBER [fosuser]
END
GO
```

### 2. Habilitar TCP/IP

1. Abre **SQL Server Configuration Manager**
2. **SQL Server Network Configuration** → **Protocols for MSSQLSERVER**
3. Click derecho en **TCP/IP** → **Enable**
4. **Reinicia SQL Server service** (services.msc)

### 3. Abrir puerto en Firewall (PowerShell como Admin)

```powershell
New-NetFirewallRule -DisplayName "SQL Server" -Direction Inbound -Protocol TCP -LocalPort 1433 -Action Allow
```

---

## 🐳 Ejecutar con Docker

```bash
# Opción 1: Ver logs en tiempo real
docker-compose up --build

# Opción 2: Ejecutar en segundo plano
docker-compose up -d --build

# Ver logs
docker-compose logs -f fos-grpc-service

# Detener
docker-compose down
```

---

## 🧪 Verificar que funciona

### Con navegador
Abre: http://localhost:8080

### Con grpcurl (instalar primero: `choco install grpcurl`)

```bash
# Listar servicios
grpcurl -plaintext localhost:8080 list

# Health check
grpcurl -plaintext localhost:8080 common.CommonService/HealthCheck
```

---

## 🐛 ¿Problemas?

### SQL Server no conecta

```bash
# Verificar logs del contenedor
docker logs fos-grpc --tail=50

# Entrar al contenedor y probar conexión
docker exec -it fos-grpc /bin/bash
apt-get update && apt-get install -y telnet
telnet host.docker.internal 1433
# Si conecta: verás pantalla en blanco ✅
# Si no conecta: error de conexión ❌
```

### Checklist de debugging

- [ ] SQL Server service está corriendo (services.msc)
- [ ] TCP/IP está habilitado en SQL Server Configuration Manager
- [ ] Firewall permite puerto 1433
- [ ] Usuario `jonas` existe y tiene permisos
- [ ] Base de datos `FosSystem` existe

---

## 📚 Más información

- **Documentación completa**: [DOCKER-SETUP.md](DOCKER-SETUP.md)
- **Comandos útiles**: [docker-commands.md](docker-commands.md)
- **README general**: [README.md](README.md)

---

## 🎯 Configuración por defecto

```yaml
Servidor: host.docker.internal (tu localhost)
Base de datos: FosSystem
Usuario: fosuser
Password: YourSecurePassword123!
Puerto: 8080 (HTTP)
```

⚠️ **Importante**: Cambia el password en el archivo de configuración:
`src/Presentation/FOS.Services.gRPC/appsettings.Docker.json`
