# Comandos útiles de Docker - FOS gRPC Service

## Construir y ejecutar con docker-compose (RECOMENDADO)

```bash
# Construir y ejecutar en primer plano (ver logs directamente)
docker-compose up --build

# Construir y ejecutar en segundo plano (detached)
docker-compose up -d --build

# Ver logs en tiempo real
docker-compose logs -f fos-grpc-service

# Ver los últimos 100 logs
docker-compose logs --tail=100 fos-grpc-service

# Detener los contenedores sin eliminarlos
docker-compose stop

# Iniciar contenedores detenidos
docker-compose start

# Detener y eliminar contenedores
docker-compose down

# Reconstruir sin usar caché
docker-compose build --no-cache

# Ver estado de los servicios
docker-compose ps
```

## Construir y ejecutar con docker directo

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

# Ver logs en tiempo real
docker logs -f fos-grpc

# Ver logs con timestamp
docker logs -f --timestamps fos-grpc

# Ver los últimos 50 logs
docker logs --tail=50 fos-grpc

# Detener el contenedor
docker stop fos-grpc

# Iniciar el contenedor detenido
docker start fos-grpc

# Reiniciar el contenedor
docker restart fos-grpc

# Detener y eliminar
docker stop fos-grpc && docker rm fos-grpc
```

## Comandos de debugging y diagnóstico

```bash
# Entrar al contenedor en modo interactivo
docker exec -it fos-grpc /bin/bash

# Inspeccionar detalles del contenedor
docker inspect fos-grpc

# Ver variables de entorno configuradas
docker exec fos-grpc printenv

# Ver la connection string específica
docker exec fos-grpc printenv | grep -i connection

# Ver archivos de configuración
docker exec fos-grpc cat /app/appsettings.json
docker exec fos-grpc cat /app/appsettings.Docker.json

# Listar archivos en el directorio de la app
docker exec fos-grpc ls -la /app

# Ver uso de recursos del contenedor
docker stats fos-grpc

# Ver procesos corriendo en el contenedor
docker exec fos-grpc ps aux

# Ver información de la red
docker network inspect fos-network
```

### Probar conectividad a SQL Server desde el contenedor

```bash
# Entrar al contenedor
docker exec -it fos-grpc /bin/bash

# Una vez dentro, instalar herramientas de red
apt-get update && apt-get install -y iputils-ping telnet dnsutils curl

# Probar resolución de DNS
ping -c 4 host.docker.internal
nslookup host.docker.internal

# Probar conexión al puerto SQL Server
telnet host.docker.internal 1433
# Si conecta exitosamente, verás una pantalla en blanco
# Presiona Ctrl+C para salir

# Alternativa con curl (más confiable)
timeout 5 bash -c "</dev/tcp/host.docker.internal/1433" && echo "Puerto 1433 ABIERTO" || echo "Puerto 1433 CERRADO"

# Ver interfaces de red
ip addr show

# Salir del contenedor
exit
```

## Limpiar recursos de Docker

```bash
# Eliminar contenedores detenidos
docker container prune -f

# Eliminar imágenes no usadas (dangling)
docker image prune -f

# Eliminar todas las imágenes no usadas
docker image prune -a -f

# Eliminar volúmenes no usados
docker volume prune -f

# Eliminar redes no usadas
docker network prune -f

# Limpiar TODO (contenedores, imágenes, redes, volúmenes, build cache)
docker system prune -a --volumes -f

# Ver espacio usado por Docker
docker system df

# Ver información detallada de espacio
docker system df -v
```

## Comandos específicos para este proyecto

```bash
# Eliminar solo la imagen de este proyecto
docker rmi fos-grpc-service

# Reconstruir desde cero (sin caché)
docker-compose build --no-cache fos-grpc-service

# Forzar recreación de contenedores
docker-compose up -d --force-recreate

# Ver configuración efectiva de docker-compose (variables resueltas)
docker-compose config
```

## Probar el servicio gRPC

```bash
# Instalar grpcurl (herramienta CLI para gRPC)
# Windows (con chocolatey):
choco install grpcurl

# macOS (con homebrew):
brew install grpcurl

# Linux:
# Descargar desde https://github.com/fullstorydev/grpcurl/releases

# Listar todos los servicios disponibles
grpcurl -plaintext localhost:8080 list

# Describir un servicio específico
grpcurl -plaintext localhost:8080 describe customer.CustomerService

# Llamar a un método (ejemplo con Customer)
grpcurl -plaintext -d '{"id": "123"}' localhost:8080 customer.CustomerService/GetCustomer

# Llamar al health check
grpcurl -plaintext localhost:8080 common.CommonService/HealthCheck
```

## Solución rápida de problemas

```bash
# El contenedor no inicia o se detiene inmediatamente
docker logs fos-grpc --tail=100

# El servicio no responde en el puerto 8080
docker exec fos-grpc netstat -tuln | grep 8080

# Verificar que el contenedor tiene conexión de red
docker exec fos-grpc ping -c 4 google.com

# Reinicio completo (útil cuando algo no funciona)
docker-compose down
docker system prune -f
docker-compose up --build
```
