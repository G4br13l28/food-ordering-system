# Esquema de Base de Datos - Food Ordering System

## Diagrama de Relaciones entre Entidades

```
┌─────────────────┐    ┌─────────────────┐    ┌─────────────────┐
│    Customer     │    │   Restaurant    │    │ DeliveryDriver  │
├─────────────────┤    ├─────────────────┤    ├─────────────────┤
│ Id (PK)         │    │ Id (PK)         │    │ Id (PK)         │
│ FirstName       │    │ Name            │    │ FirstName       │
│ LastName        │    │ Description     │    │ LastName        │
│ Email           │    │ Email           │    │ Email           │
│ PhoneNumber     │    │ PhoneNumber     │    │ PhoneNumber     │
│ Street          │    │ Street          │    │ LicenseNumber   │
│ City            │    │ City            │    │ VehicleType     │
│ State           │    │ State           │    │ VehiclePlate    │
│ ZipCode         │    │ ZipCode         │    │ Status          │
│ Country         │    │ Country         │    │                 │
└─────────────────┘    │ CuisineType     │    └─────────────────┘
                       │ OpeningTime     │            │
                       │ ClosingTime     │            │
                       │ Status          │            │
                       └─────────────────┘            │
                               │                       │
                               │                       │
                               ▼                       │
                    ┌─────────────────┐               │
                    │      Menu       │               │
                    ├─────────────────┤               │
                    │ Id (PK)         │               │
                    │ RestaurantId(FK)│               │
                    │ Name            │               │
                    │ Description     │               │
                    └─────────────────┘               │
                               │                       │
                               │                       │
                               ▼                       │
                    ┌─────────────────┐               │
                    │    MenuItem     │               │
                    ├─────────────────┤               │
                    │ Id (PK)         │               │
                    │ Name            │               │
                    │ Description     │               │
                    │ Price           │               │
                    │ Category        │               │
                    │ IsAvailable     │               │
                    │ ImageUrl        │               │
                    └─────────────────┘               │
                               │                       │
                               │                       │
                               ▼                       │
┌─────────────────────────────────────────────────┐   │
│                   Order                         │   │
├─────────────────────────────────────────────────┤   │
│ Id (PK)                                         │   │
│ OrderNumber                                     │   │
│ CustomerId (FK) - nullable                      │   │
│ RestaurantId (FK) - nullable                    │   │
│ DeliveryDriverId (FK) - nullable                │◄──┘
│ CustomerName                                    │
│ CustomerPhone - nullable                        │
│ CustomerEmail - nullable                        │
│ OrderType                                       │
│ Status                                          │
│ TotalAmount                                     │
│ DeliveryAddress - nullable                      │
│ EstimatedDeliveryTime - nullable                │
│ DeliveryTime - nullable                         │
│ Notes - nullable                                │
│ CancellationReason - nullable                   │
└─────────────────────────────────────────────────┘
                        │
                        │
                        ▼
                ┌─────────────────┐
                │   OrderItem     │
                ├─────────────────┤
                │ Id (PK)         │
                │ MenuItemId (FK) │◄───┐
                │ ItemName        │    │
                │ UnitPrice       │    │
                │ Quantity        │    │
                │ SpecialInstr.   │    │
                │ TotalPrice (calc)│    │
                └─────────────────┘    │
                        │              │
                        │              │
                        ▼              │
                ┌─────────────────┐    │
                │     Payment     │    │
                ├─────────────────┤    │
                │ Id (PK)         │    │
                │ OrderId (FK)    │    │
                │ PaymentMethod   │    │
                │ Amount          │    │
                │ Status          │    │
                │ TransactionId   │    │
                │ PaymentGateway  │    │
                │ ProcessedAt     │    │
                │ FailureReason   │    │
                └─────────────────┘    │
                                       │
        ┌──────────────────────────────┘
        │
        └─────────► MenuItem (referencia directa)
```

## Entidades y Relaciones

### 1. **Customer** (Cliente)
- **Propósito**: Almacena información de clientes registrados
- **Campos principales**:
  - Información personal (FirstName, LastName, Email, PhoneNumber)
  - Dirección completa (Street, City, State, ZipCode, Country)
- **Relaciones**:
  - Uno a muchos con Order (opcional)

### 2. **Restaurant** (Restaurante)
- **Propósito**: Información de restaurantes en el sistema
- **Campos principales**:
  - Información básica (Name, Description, Email, PhoneNumber)
  - Dirección (Street, City, State, ZipCode, Country)
  - Operaciones (CuisineType, OpeningTime, ClosingTime, Status)
- **Relaciones**:
  - Uno a muchos con Menu
  - Uno a muchos con Order (opcional)

### 3. **Menu** (Menú)
- **Propósito**: Menús específicos de cada restaurante
- **Campos principales**: Name, Description
- **Relaciones**:
  - Muchos a uno con Restaurant (FK: RestaurantId)
  - Uno a muchos con MenuItem

### 4. **MenuItem** (Artículo de Menú)
- **Propósito**: Artículos específicos dentro de un menú
- **Campos principales**: Name, Description, Price, Category, IsAvailable, ImageUrl
- **Relaciones**:
  - Pertenece a Menu (relación implícita por agregado)

### 5. **MenuItem** (Artículo de Menú) - **ACTUALIZADO**
- **Propósito**: Artículos específicos dentro de un menú de restaurante
- **Campos principales**: Name, Description, Price, Category, IsAvailable, ImageUrl
- **Relaciones**:
  - Pertenece a Menu (relación implícita por agregado)
  - Uno a muchos con OrderItem (referencia directa)

### 6. **Order** (Pedido)
- **Propósito**: Pedidos realizados por clientes
- **Campos principales**:
  - Identificación (OrderNumber)
  - Referencias opcionales (CustomerId, RestaurantId, DeliveryDriverId)
  - Información del cliente (CustomerName, CustomerPhone, CustomerEmail)
  - Estado y tipo (OrderType, Status)
  - Montos (TotalAmount)
  - Entrega (DeliveryAddress, EstimatedDeliveryTime, DeliveryTime)
  - Observaciones (Notes, CancellationReason)
- **Relaciones**:
  - Muchos a uno con Customer (opcional)
  - Muchos a uno con Restaurant (opcional)
  - Muchos a uno con DeliveryDriver (opcional)
  - Uno a muchos con OrderItem
  - Uno a uno con Payment

### 7. **OrderItem** (Artículo de Pedido) - **ACTUALIZADO**
- **Propósito**: Artículos individuales dentro de un pedido
- **Campos principales**:
  - Referencia al menú (MenuItemId)
  - Información del artículo (ItemName, UnitPrice, Quantity)
  - Personalizaciones (SpecialInstructions)
  - Cálculos (TotalPrice)
- **Relaciones**:
  - Muchos a uno con Order (relación implícita por agregado)
  - Muchos a uno con MenuItem (FK: MenuItemId)

### 8. **Payment** (Pago)
- **Propósito**: Gestión de pagos por pedidos
- **Campos principales**:
  - Información del pago (PaymentMethod, Amount, Status)
  - Transacción (TransactionId, PaymentGateway, ProcessedAt)
  - Manejo de errores (FailureReason)
- **Relaciones**:
  - Muchos a uno con Order (FK: OrderId)

### 9. **DeliveryDriver** (Conductor de Entrega)
- **Propósito**: Información de conductores de entrega
- **Campos principales**:
  - Información personal (FirstName, LastName, Email, PhoneNumber)
  - Información profesional (LicenseNumber, VehicleType, VehiclePlate, Status)
- **Relaciones**:
  - Uno a muchos con Order (opcional)

## Enums y Estados

### OrderType
- Pickup (Recoger)
- Delivery (Entrega)

### OrderStatus
- Pending (Pendiente)
- Confirmed (Confirmado)
- Preparing (Preparando)
- Ready (Listo)
- OutForDelivery (En Entrega)
- Delivered (Entregado)
- Cancelled (Cancelado)

### PaymentStatus
- Pending (Pendiente)
- Processing (Procesando)
- Completed (Completado)
- Failed (Fallido)
- Refunded (Reembolsado)
- Cancelled (Cancelado)

### PaymentMethod
- CreditCard (Tarjeta de Crédito)
- DebitCard (Tarjeta de Débito)
- Cash (Efectivo)
- DigitalWallet (Billetera Digital)

### RestaurantStatus
- Active (Activo)
- Inactive (Inactivo)
- Suspended (Suspendido)

### DriverStatus
- Available (Disponible)
- Busy (Ocupado)
- Offline (Desconectado)

## ✅ PROBLEMA DE DISEÑO RESUELTO

### Solución Implementada: Opción 2 - Eliminación del Catalog
Se ha **resuelto la inconsistencia crítica** que existía en el diseño:

#### Problema Original:
1. **CreateOrderCommand** usaba `MenuItemId` para crear pedidos
2. **Order.AddOrderItem()** usaba `CatalogId` para almacenar items
3. **NO existía relación** entre MenuItem y Catalog
4. **NO había handler/mapper** que convirtiera MenuItemId → CatalogId

#### Solución Aplicada:
**Se eliminó completamente el agregado Catalog** y se simplificó el modelo:

```
OrderItem ──► MenuItemId (FK) [directo a MenuItem]
```

#### Beneficios de esta solución:
- **Consistencia**: Flujo directo de CreateOrderCommand → Order → OrderItem → MenuItem
- **Simplicidad**: Eliminación de complejidad innecesaria
- **Autonomía**: Cada restaurante maneja sus propios items completamente
- **Sin duplicación**: No hay datos redundantes entre Catalog y MenuItem

## Características del Diseño

### Agregados DDD (Domain-Driven Design) - **ACTUALIZADO**
El sistema utiliza el patrón de agregados:
- **Order Aggregate**: Order + OrderItem
- **Menu Aggregate**: Menu + MenuItem
- **Customer Aggregate**: Customer
- **Restaurant Aggregate**: Restaurant
- **Payment Aggregate**: Payment
- **DeliveryDriver Aggregate**: DeliveryDriver

**Cambio implementado**: Se eliminó el Catalog Aggregate. Ahora OrderItem referencia directamente a MenuItem.

### Value Objects - **ACTUALIZADO**
Cada entidad utiliza Value Objects para sus IDs:
- OrderId, CustomerId, RestaurantId, MenuId, MenuItemId
- PaymentId, DeliveryDriverId

**Cambio**: Se eliminó CatalogId ya que el agregado Catalog fue removido.

### Relaciones Opcionales
- Los pedidos pueden existir sin cliente registrado (guest orders)
- Los pedidos pueden no estar asociados a un restaurante específico
- Los conductores se asignan solo cuando el pedido está listo para entrega

### Auditoría
Todas las entidades principales heredan de `BaseAuditableEntity` que incluye:
- CreatedAt, UpdatedAt
- CreatedBy, UpdatedBy
- Campos de auditoría automática

### ✅ Estado Actual
**La inconsistencia ha sido completamente resuelta**. El sistema ahora tiene un flujo coherente y funcional:

1. **CreateOrderCommand** recibe `MenuItemId`
2. **Order.AddOrderItem()** trabaja con `MenuItemId`
3. **OrderItem** almacena `MenuItemId` con referencia directa a MenuItem
4. **Flujo completo**: Restaurant → Menu → MenuItem → OrderItem → Order

El sistema está **listo para implementación** con esta arquitectura simplificada y consistente.