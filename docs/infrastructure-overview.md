# Documentación de Infraestructura - Food Ordering System

## 🏗️ Arquitectura General

El proyecto implementa una **Arquitectura Limpia (Clean Architecture)** basada en **Domain-Driven Design (DDD)** con las siguientes capas:

```
┌─────────────────────────────────────────────────────────┐
│                    Presentation Layer                   │
│                  (FOS.Services.gRPC)                   │
├─────────────────────────────────────────────────────────┤
│                   Application Layer                     │
│         (FOS.Application.Interface + UseCases)         │
├─────────────────────────────────────────────────────────┤
│                     Domain Layer                        │
│                   (FOS.Domain)                         │
├─────────────────────────────────────────────────────────┤
│                 Infrastructure Layer                    │
│          (FOS.Persistence + FOS.Infrastructure)        │
└─────────────────────────────────────────────────────────┘
```

## 📁 Estructura del Proyecto

### src/Dominio/FOS.Domain
**Capa de Dominio** - Núcleo del negocio, sin dependencias externas.

#### Agregados Implementados:
```
FOS.Domain/
├── Commons/                    # Clases base comunes
│   ├── BaseEntity.cs          # Entidad base
│   ├── BaseAuditableEntity.cs # Entidad con auditoría
│   └── BaseEvent.cs           # Evento base
├── CustomerAggregate/          # 👤 Gestión de clientes
│   ├── Customer.cs
│   └── ValueObjects/
│       └── CustomerId.cs
├── RestaurantAggregate/        # 🏪 Gestión de restaurantes
│   ├── Restaurant.cs
│   ├── Enums/RestaurantStatus.cs
│   └── ValueObjects/RestaurantId.cs
├── MenuAggregate/              # 📋 Gestión de menús
│   ├── Menu.cs
│   ├── Entities/MenuItem.cs
│   └── ValueObjects/
│       ├── MenuId.cs
│       └── MenuItemId.cs
├── OrderAggregate/             # 🛒 Gestión de pedidos
│   ├── Order.cs               # Agregado raíz
│   ├── Entities/OrderItem.cs  # Entidad hija
│   ├── Enums/OrderStatus.cs
│   └── ValueObjects/OrderId.cs
├── PaymentAggregate/           # 💳 Gestión de pagos
│   ├── Payment.cs
│   ├── Enums/
│   │   ├── PaymentStatus.cs
│   │   └── PaymentMethod.cs
│   └── ValueObjects/PaymentId.cs
├── DeliveryDriverAggregate/    # 🚚 Gestión de conductores
│   ├── DeliveryDriver.cs
│   ├── Enums/DriverStatus.cs
│   └── ValueObjects/DeliveryDriverId.cs
├── Events/                     # 📢 Eventos de dominio (27 eventos)
│   ├── Customer/               # Eventos de cliente
│   │   ├── CustomerRegisteredEvent.cs
│   │   ├── CustomerUpdatedEvent.cs
│   │   └── CustomerAddressChangedEvent.cs
│   ├── Restaurant/             # Eventos de restaurante
│   │   ├── RestaurantRegisteredEvent.cs
│   │   ├── RestaurantStatusChangedEvent.cs
│   │   └── RestaurantUpdatedEvent.cs
│   ├── Menu/                   # Eventos de menú
│   │   ├── MenuCreatedEvent.cs
│   │   ├── MenuItemAddedEvent.cs
│   │   ├── MenuItemUpdatedEvent.cs
│   │   └── MenuItemAvailabilityChangedEvent.cs
│   ├── Order/                  # Eventos de pedido
│   │   ├── OrderCreatedEvent.cs
│   │   ├── OrderConfirmedEvent.cs
│   │   ├── OrderUpdateEvent.cs
│   │   ├── OrderCancelEvent.cs
│   │   ├── OrderReadyForPickupEvent.cs
│   │   ├── OrderReadyForDeliveryEvent.cs
│   │   └── OrderDeliveredEvent.cs
│   ├── Payment/                # Eventos de pago
│   │   ├── PaymentInitiatedEvent.cs
│   │   ├── PaymentProcessingEvent.cs
│   │   ├── PaymentCompletedEvent.cs
│   │   ├── PaymentFailedEvent.cs
│   │   └── PaymentRefundedEvent.cs
│   ├── DeliveryDriver/         # Eventos de conductor
│   │   ├── DriverRegisteredEvent.cs
│   │   ├── DriverStatusChangedEvent.cs
│   │   ├── DriverAssignedToOrderEvent.cs
│   │   ├── DeliveryStartedEvent.cs
│   │   └── DeliveryCompletedEvent.cs
│   └── DomainEventsIndex.cs    # Índice de todos los eventos
└── Enums/                      # 📋 Enumeraciones globales
    └── OrderType.cs
```

#### 🔧 Características del Dominio:
- ✅ **Value Objects** para todos los IDs (type safety)
- ✅ **Domain Events** para comunicación entre agregados
- ✅ **Invariantes de negocio** protegidas en cada agregado
- ✅ **Rich Domain Model** con comportamientos encapsulados
- ✅ **Auditoría automática** (CreatedAt, UpdatedAt, CreatedBy, UpdatedBy)

#### 📈 Cambios Recientes:
- ❌ **Eliminado**: Catalog Aggregate (simplificación)
- ✅ **Actualizado**: OrderItem ahora referencia directamente MenuItem
- ✅ **Flujo coherente**: Restaurant → Menu → MenuItem → OrderItem → Order

### src/Application/
**Capa de Aplicación** - Orquestación y casos de uso.

#### FOS.Application.Interface
```
Application.Interface/
└── Persistence/
    └── IFoodOrderingDbContext.cs  # Contrato para persistencia
```

#### FOS.Application.UseCases
Implementa el **patrón CQRS** con **MediatR**:

```
Application.UseCases/
├── Commons/                    # 🔧 Servicios comunes
│   └── Mappings/
│       └── MappingsProfile.cs  # ✅ AutoMapper completo (28 mappings)
├── DependencyInjection.cs     # ✅ Configuración DI (MediatR + AutoMapper)
└── Features/
    ├── Customers/              # 👤 Gestión de clientes
    │   ├── Commands/
    │   │   ├── CreateCustomerCommand.cs
    │   │   ├── UpdateCustomerCommand.cs
    │   │   └── DeleteCustomerCommand.cs
    │   └── Queries/
    │       ├── GetCustomerByIdQuery.cs
    │       └── GetAllCustomersQuery.cs
    ├── Restaurants/            # 🏪 Gestión de restaurantes
    │   ├── Commands/
    │   └── Queries/
    ├── Menus/                  # 📋 Gestión de menús
    │   ├── Commands/
    │   └── Queries/
    ├── Orders/                 # 🛒 Gestión de pedidos
    │   ├── Commands/
    │   │   └── CreateOrderCommand.cs  # ✅ Usa MenuItemId
    │   ├── Handlers/
    │   │   ├── Commands/
    │   │   └── Queries/
    │   └── Queries/
    ├── Payments/               # 💳 Gestión de pagos
    │   ├── Commands/
    │   ├── Handlers/
    │   └── Queries/
    └── DeliveryDrivers/        # 🚚 Gestión de conductores
        ├── Commands/
        └── Queries/
```

#### 🔧 Características de la Aplicación:
- ✅ **CQRS**: Separación clara Commands/Queries
- ✅ **MediatR**: Desacoplamiento y pipeline behaviors configurado
- ✅ **AutoMapper**: Configurado con 28 mappings completos
- ✅ **Dependency Injection**: Configuración centralizada en DependencyInjection.cs
- ✅ **Handlers**: 36 handlers implementados (20 Commands + 16 Queries)
- ✅ **Validation**: Preparado para FluentValidation
- ✅ **Error Handling**: NotFoundException implementada en handlers
- ❌ **Pendiente**: Behaviors para logging, validation, etc.
- ❌ **Pendiente**: DTOs de respuesta específicos

### src/Infraestructure/
**Capa de Infraestructura** - Implementaciones concretas.

#### FOS.Persistence
```
Persistence/
├── Context/
│   └── FoodOrderingDbContext.cs      # DbContext principal
├── Configurations/                   # Entity Framework configurations
│   ├── OrderConfiguration.cs         # ✅ Actualizado para MenuItemId
│   ├── PaymentConfiguration.cs
│   ├── CustomerConfiguration.cs
│   ├── RestaurantConfiguration.cs
│   ├── MenuConfiguration.cs
│   └── DeliveryDriverConfiguration.cs
├── Interceptors/
│   └── AuditableEntitySaveChangesInterceptor.cs  # Auditoría automática
├── Migrations/                       # Migraciones EF
│   ├── 20250928031424_CreateInitialSchema.cs
│   ├── 20250928213133_AddNewAggregates.cs
│   └── 20250929161137_FinalSchemaWithoutCatalog.cs
└── Seeders/
    └── DatabaseSeeder.cs             # ✅ Actualizado sin Catalog
```

#### 🔧 Características de Persistencia:
- ✅ **Entity Framework Core 8.0**
- ✅ **SQL Server** como provider
- ✅ **Value Object Conversions** automáticas
- ✅ **Auditoría automática** via interceptors
- ✅ **Configuraciones explícitas** por entidad
- ✅ **Migraciones** con Code First
- ✅ **Seed Data** para desarrollo
- ❌ **Pendiente**: Repository Pattern (opcional)
- ❌ **Pendiente**: Unit of Work Pattern (opcional)

#### FOS.Infrastructure
```
Infrastructure/
└── [Otros servicios de infraestructura]
```
*Preparado para servicios externos (email, storage, etc.)*

### src/Presentation/
**Capa de Presentación** - Interfaces externas.

#### FOS.Services.gRPC
```
Services.gRPC/
├── Program.cs              # ⚠️ Configuración básica
├── appsettings.json        # Configuración
├── appsettings.Development.json
└── Dockerfile              # Containerización
```

#### 🔧 Estado de gRPC:
- ✅ **Estructura básica** configurada
- ✅ **Dependency Injection** para Persistence
- ❌ **Pendiente**: Definición de servicios .proto
- ❌ **Pendiente**: Implementación de servicios gRPC
- ❌ **Pendiente**: Mapeo DTO ↔ Domain Models
- ❌ **Pendiente**: Error handling
- ❌ **Pendiente**: Logging y métricas

## 🗄️ Base de Datos

### Esquema Actual (Post-Refactoring):
```sql
-- Entidades principales
Tables: Orders, OrderItems, Payments, Customers, Restaurants,
        Menus, DeliveryDrivers

-- Relaciones clave:
OrderItems.MenuItemId → MenuItem (FK) ✅
Orders.CustomerId → Customer (FK, nullable)
Orders.RestaurantId → Restaurant (FK, nullable)
Orders.DeliveryDriverId → DeliveryDriver (FK, nullable)
Payments.OrderId → Order (FK)
Menus.RestaurantId → Restaurant (FK)
```

### 📊 Estado de Migraciones:
- ✅ **Esquema inicial** creado
- ✅ **Agregados nuevos** añadidos
- ✅ **Catalog eliminado** y OrderItem actualizado
- ⚠️ **Nota**: Para ambientes nuevos, recomendado recrear BD desde cero

## 🔧 Configuración y Dependencias

### Tecnologías Implementadas:
- ✅ **.NET 8.0**
- ✅ **Entity Framework Core 8.0**
- ✅ **SQL Server**
- ✅ **MediatR** (CQRS)
- ✅ **Clean Architecture**
- ✅ **Domain-Driven Design**

### Paquetes NuGet Principales:
```xml
<!-- Domain -->
- Sin dependencias externas ✅

<!-- Application -->
- MediatR ✅
- AutoMapper ✅
- FluentValidation (pendiente)

<!-- Infrastructure -->
- Microsoft.EntityFrameworkCore.SqlServer ✅
- Microsoft.EntityFrameworkCore.Tools ✅

<!-- Presentation -->
- Grpc.AspNetCore (pendiente)
```

## 🎯 Estado de Implementación

### ✅ COMPLETADO:
1. **Arquitectura limpia** establecida
2. **Agregados de dominio** implementados (6 agregados)
3. **Domain Events** implementados (27 eventos organizados)
4. **Value Objects** y tipos seguros
5. **Configuración EF Core** completa
6. **Migraciones** funcionales
7. **Auditoría automática** implementada
8. **Problema Catalog-Menu** resuelto
9. **Base de datos** sincronizada
10. **AutoMapper** configurado con 28 mappings completos
11. **Dependency Injection** configurado (MediatR + AutoMapper)
12. **Handlers implementados** - 36 handlers completos:
    - **Customer**: 3 Commands + 3 Queries
    - **Restaurant**: 4 Commands + 3 Queries
    - **Menu**: 6 Commands + 4 Queries
    - **Order**: 4 Commands + 4 Queries
    - **Payment**: 1 Commands + 1 Queries (principales)
    - **DeliveryDriver**: 2 Commands + 1 Queries (principales)

### ⚠️ EN PROGRESO:
- **Documentación** actualizada ✅

### ❌ PENDIENTE:
1. **Servicios gRPC** (.proto definitions)
2. **DTOs** de respuesta (Response models)
3. **Validaciones** con FluentValidation
4. **Error handling** global centralizado
5. **Logging** y observabilidad
6. **Authentication/Authorization**
7. **Testing** (Unit + Integration)
8. **Docker Compose** para desarrollo
9. **CI/CD Pipeline**

## 🚀 Próximos Pasos

### Prioridad Alta:
1. **Definir contratos gRPC** (.proto files)
2. **Crear servicios gRPC** básicos
3. **Configurar DTOs** de respuesta
4. **Implementar validaciones** FluentValidation

### Prioridad Media:
1. **Implementar error handling** global
2. **Configurar logging** y observabilidad
3. **Crear tests unitarios**
4. **Pipeline behaviors** para MediatR

### Prioridad Baja:
1. **Authentication/Authorization**
2. **Métricas y monitoring**
3. **Performance optimizations**
4. **Documentation API**

---

## 📞 Arquitectura Funcional

El sistema está diseñado para ser **altamente escalable** y **mantenible**, siguiendo las mejores prácticas de:

- **Clean Architecture**: Separación clara de responsabilidades
- **DDD**: Modelado rico del dominio del negocio
- **CQRS**: Optimización para lectura y escritura
- **Event Sourcing**: Preparado para eventos de dominio
- **Microservices Ready**: Fácil separación en servicios independientes

La infraestructura actual proporciona una **base sólida** para el desarrollo del servicio gRPC de pedidos de comida.