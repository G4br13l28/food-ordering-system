using FOS.Domain.Events.Customer;
using FOS.Domain.Events.Restaurant;
using FOS.Domain.Events.Menu;
using FOS.Domain.Events.Order;
using FOS.Domain.Events.Payment;
using FOS.Domain.Events.DeliveryDriver;

namespace FOS.Domain.Events;

/// <summary>
/// Index of all Domain Events in the system for easy reference and documentation
/// </summary>
public static class DomainEventsIndex
{
    #region Customer Aggregate Events
    /// <summary>
    /// Fired when a new customer registers in the system
    /// Use cases: Welcome email, loyalty program enrollment, analytics
    /// </summary>
    public const string CUSTOMER_REGISTERED = nameof(CustomerRegisteredEvent);

    /// <summary>
    /// Fired when customer information is updated
    /// Use cases: Profile sync, notification preferences update
    /// </summary>
    public const string CUSTOMER_UPDATED = nameof(CustomerUpdatedEvent);

    /// <summary>
    /// Fired when customer changes their delivery address
    /// Use cases: Delivery zone validation, location-based offers
    /// </summary>
    public const string CUSTOMER_ADDRESS_CHANGED = nameof(CustomerAddressChangedEvent);
    #endregion

    #region Restaurant Aggregate Events
    /// <summary>
    /// Fired when a new restaurant joins the platform
    /// Use cases: Admin notification, onboarding workflow, directory update
    /// </summary>
    public const string RESTAURANT_REGISTERED = nameof(RestaurantRegisteredEvent);

    /// <summary>
    /// Fired when restaurant status changes (active/inactive/suspended)
    /// Use cases: Search index update, customer notifications, order blocking
    /// </summary>
    public const string RESTAURANT_STATUS_CHANGED = nameof(RestaurantStatusChangedEvent);

    /// <summary>
    /// Fired when restaurant updates their information
    /// Use cases: Directory sync, customer app updates
    /// </summary>
    public const string RESTAURANT_UPDATED = nameof(RestaurantUpdatedEvent);
    #endregion

    #region Menu Aggregate Events
    /// <summary>
    /// Fired when a restaurant creates a new menu
    /// Use cases: Search index update, recommendation engine update
    /// </summary>
    public const string MENU_CREATED = nameof(MenuCreatedEvent);

    /// <summary>
    /// Fired when a new item is added to a menu
    /// Use cases: Search indexing, recommendation updates, analytics
    /// </summary>
    public const string MENU_ITEM_ADDED = nameof(MenuItemAddedEvent);

    /// <summary>
    /// Fired when menu item details are updated (price, description, etc.)
    /// Use cases: Price alerts, search index update, customer notifications
    /// </summary>
    public const string MENU_ITEM_UPDATED = nameof(MenuItemUpdatedEvent);

    /// <summary>
    /// Fired when menu item availability changes
    /// Use cases: Customer notifications, search filtering, order validation
    /// </summary>
    public const string MENU_ITEM_AVAILABILITY_CHANGED = nameof(MenuItemAvailabilityChangedEvent);
    #endregion

    #region Order Aggregate Events
    /// <summary>
    /// Fired when a new order is created (but not yet confirmed)
    /// Use cases: Inventory reservation, analytics, fraud detection
    /// </summary>
    public const string ORDER_CREATED = nameof(OrderCreatedEvent);

    /// <summary>
    /// Fired when an order is confirmed by the customer
    /// Use cases: Payment processing, restaurant notification, preparation start
    /// </summary>
    public const string ORDER_CONFIRMED = nameof(OrderConfirmedEvent);

    /// <summary>
    /// Fired when order status changes (pending → confirmed → preparing, etc.)
    /// Use cases: Customer notifications, ETA updates, driver assignment
    /// </summary>
    public const string ORDER_STATUS_UPDATED = nameof(OrderUpdateEvent);

    /// <summary>
    /// Fired when an order is cancelled
    /// Use cases: Payment refund, inventory release, analytics, notifications
    /// </summary>
    public const string ORDER_CANCELLED = nameof(OrderCancelEvent);

    /// <summary>
    /// Fired when order is ready for pickup
    /// Use cases: Customer SMS/push notification, restaurant workflow
    /// </summary>
    public const string ORDER_READY_FOR_PICKUP = nameof(OrderReadyForPickupEvent);

    /// <summary>
    /// Fired when order is ready for delivery
    /// Use cases: Driver assignment, dispatch system, customer notification
    /// </summary>
    public const string ORDER_READY_FOR_DELIVERY = nameof(OrderReadyForDeliveryEvent);

    /// <summary>
    /// Fired when order is successfully delivered
    /// Use cases: Payment finalization, customer feedback request, analytics
    /// </summary>
    public const string ORDER_DELIVERED = nameof(OrderDeliveredEvent);
    #endregion

    #region Payment Aggregate Events
    /// <summary>
    /// Fired when payment process is initiated
    /// Use cases: Fraud detection, payment gateway logging, customer notifications
    /// </summary>
    public const string PAYMENT_INITIATED = nameof(PaymentInitiatedEvent);

    /// <summary>
    /// Fired when payment is being processed by gateway
    /// Use cases: Order hold, customer notifications, timeout handling
    /// </summary>
    public const string PAYMENT_PROCESSING = nameof(PaymentProcessingEvent);

    /// <summary>
    /// Fired when payment is successfully completed
    /// Use cases: Order confirmation, invoice generation, analytics
    /// </summary>
    public const string PAYMENT_COMPLETED = nameof(PaymentCompletedEvent);

    /// <summary>
    /// Fired when payment fails
    /// Use cases: Order cancellation, retry mechanisms, customer notification
    /// </summary>
    public const string PAYMENT_FAILED = nameof(PaymentFailedEvent);

    /// <summary>
    /// Fired when payment is refunded
    /// Use cases: Customer notification, accounting, analytics
    /// </summary>
    public const string PAYMENT_REFUNDED = nameof(PaymentRefundedEvent);
    #endregion

    #region DeliveryDriver Aggregate Events
    /// <summary>
    /// Fired when a new driver registers in the system
    /// Use cases: Background check initiation, onboarding workflow, admin notification
    /// </summary>
    public const string DRIVER_REGISTERED = nameof(DriverRegisteredEvent);

    /// <summary>
    /// Fired when driver status changes (available/busy/offline)
    /// Use cases: Dispatch optimization, workload balancing, availability tracking
    /// </summary>
    public const string DRIVER_STATUS_CHANGED = nameof(DriverStatusChangedEvent);

    /// <summary>
    /// Fired when driver is assigned to an order
    /// Use cases: Customer notifications, GPS tracking start, order updates
    /// </summary>
    public const string DRIVER_ASSIGNED_TO_ORDER = nameof(DriverAssignedToOrderEvent);

    /// <summary>
    /// Fired when driver starts delivery (picks up from restaurant)
    /// Use cases: Customer ETA notifications, GPS tracking, order status update
    /// </summary>
    public const string DELIVERY_STARTED = nameof(DeliveryStartedEvent);

    /// <summary>
    /// Fired when delivery is completed
    /// Use cases: Driver availability update, customer feedback, payment finalization
    /// </summary>
    public const string DELIVERY_COMPLETED = nameof(DeliveryCompletedEvent);
    #endregion

    /// <summary>
    /// Returns all domain event type names for reflection or configuration
    /// </summary>
    public static string[] GetAllEventNames()
    {
        return new[]
        {
            // Customer Events
            CUSTOMER_REGISTERED,
            CUSTOMER_UPDATED,
            CUSTOMER_ADDRESS_CHANGED,

            // Restaurant Events
            RESTAURANT_REGISTERED,
            RESTAURANT_STATUS_CHANGED,
            RESTAURANT_UPDATED,

            // Menu Events
            MENU_CREATED,
            MENU_ITEM_ADDED,
            MENU_ITEM_UPDATED,
            MENU_ITEM_AVAILABILITY_CHANGED,

            // Order Events
            ORDER_CREATED,
            ORDER_CONFIRMED,
            ORDER_STATUS_UPDATED,
            ORDER_CANCELLED,
            ORDER_READY_FOR_PICKUP,
            ORDER_READY_FOR_DELIVERY,
            ORDER_DELIVERED,

            // Payment Events
            PAYMENT_INITIATED,
            PAYMENT_PROCESSING,
            PAYMENT_COMPLETED,
            PAYMENT_FAILED,
            PAYMENT_REFUNDED,

            // Delivery Events
            DRIVER_REGISTERED,
            DRIVER_STATUS_CHANGED,
            DRIVER_ASSIGNED_TO_ORDER,
            DELIVERY_STARTED,
            DELIVERY_COMPLETED
        };
    }
}