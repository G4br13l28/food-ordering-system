# 🔒 Notas de Seguridad

## ⚠️ Importante: Configuración antes de usar

Este repositorio contiene archivos de configuración con **credenciales de ejemplo** que **DEBES** cambiar antes de usar en cualquier entorno.

## Archivos que debes configurar

### 1. `appsettings.json`
```json
"FosConnection": "Data Source=YOUR_SERVER_NAME;..."
```
**Reemplaza**: `YOUR_SERVER_NAME` con el nombre de tu servidor SQL Server local

### 2. `appsettings.Development.json`
```json
"FosConnection": "Data Source=YOUR_SERVER_NAME;..."
```
**Reemplaza**: `YOUR_SERVER_NAME` con el nombre de tu servidor SQL Server local

### 3. `appsettings.Docker.json`
```json
"FosConnection": "Data Source=host.docker.internal;...User Id=fosuser;Password=YourSecurePassword123!;..."
```
**Reemplaza**:
- `fosuser` con tu usuario SQL Server
- `YourSecurePassword123!` con tu password real

## 🚨 Nunca commitees credenciales reales

### Opción 1: Usar User Secrets (Recomendado para desarrollo)

```bash
cd src/Presentation/FOS.Services.gRPC

# Establecer la connection string en secrets
dotnet user-secrets set "ConnectionStrings:FosConnection" "Data Source=MiServidor;Initial Catalog=FosSystem;User Id=miusuario;Password=mipassword;Trust Server Certificate=True"
```

Los user secrets se guardan en tu perfil de usuario y **nunca** se commitean al repositorio.

### Opción 2: Usar archivo local (no commiteado)

Crea un archivo `appsettings.local.json` (ya está en .gitignore):

```json
{
  "ConnectionStrings": {
    "FosConnection": "TU_CONNECTION_STRING_REAL_AQUI"
  }
}
```

Luego actualiza `Program.cs` para cargarlo:
```csharp
builder.Configuration.AddJsonFile("appsettings.local.json", optional: true, reloadOnChange: true);
```

### Opción 3: Variables de entorno para Docker

1. Copia `.env.example` a `.env`
2. Edita `.env` con tus credenciales reales
3. El archivo `.env` está en `.gitignore` y no se subirá al repositorio

## Mejores prácticas de seguridad

### ✅ Hacer:

- Usar User Secrets para desarrollo local
- Usar Variables de entorno para Docker
- Usar Azure Key Vault / AWS Secrets Manager en producción
- Usar diferentes credenciales para cada entorno (Dev/Staging/Prod)
- Usar conexiones con SSL/TLS cuando sea posible
- Limitar permisos del usuario SQL Server (no usar `sa` en producción)

### ❌ NO Hacer:

- Commitear passwords o connection strings reales
- Usar el usuario `sa` en producción
- Usar la misma password en múltiples entornos
- Compartir credenciales por email o chat
- Dejar passwords por defecto en producción

## Verificar antes de commitear

Antes de hacer commit, verifica que no estés subiendo credenciales:

```bash
# Ver cambios antes de commitear
git diff

# Buscar posibles passwords en los archivos a commitear
git diff --cached | grep -i "password"
git diff --cached | grep -i "user id"

# Si encuentras credenciales, quítalas antes de commitear
```

## Si accidentalmente commiteaste credenciales

1. **Cambia las credenciales inmediatamente** en tu servidor
2. Limpia el historial de Git (considera usar `git filter-branch` o BFG Repo-Cleaner)
3. Fuerza push al repositorio remoto (si es tu repositorio privado)
4. Notifica a tu equipo si es un repositorio compartido

## Archivos protegidos por .gitignore

Los siguientes archivos están configurados para NO subirse al repositorio:

- `.env` y `.env.*` (excepto `.env.example`)
- `appsettings.*.local.json`
- `secrets.json`
- `docker-compose.override.yml`

## Para entornos de producción

En producción, usa servicios administrados de secretos:

### Azure:
```bash
# Azure Key Vault
az keyvault secret set --vault-name "my-vault" --name "FosConnection" --value "connection-string"
```

### AWS:
```bash
# AWS Secrets Manager
aws secretsmanager create-secret --name FosConnection --secret-string "connection-string"
```

### Docker Swarm:
```bash
# Docker Secrets
echo "connection-string" | docker secret create fos_connection -
```

### Kubernetes:
```bash
# Kubernetes Secrets
kubectl create secret generic fos-connection --from-literal=connection-string='connection-string'
```

## Contacto

Si descubres credenciales expuestas en este repositorio, por favor reporta inmediatamente al equipo de seguridad.
