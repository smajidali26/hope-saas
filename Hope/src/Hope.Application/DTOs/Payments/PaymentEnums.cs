namespace Hope.Application.DTOs.Payments;

/// <summary>
/// Payment intent status enumeration for gateway operations
/// </summary>
public enum PaymentIntentStatus
{
    RequiresPaymentMethod,
    RequiresConfirmation,
    RequiresAction,
    Processing,
    Succeeded,
    Canceled
}

/// <summary>
/// Payment method types supported by payment gateways
/// </summary>
public enum PaymentMethodType
{
    Card,
    BankAccount,
    Wallet,
    Cryptocurrency,
    Other
}

/// <summary>
/// Webhook event types from payment providers
/// </summary>
public enum WebhookEventType
{
    PaymentSucceeded,
    PaymentFailed,
    PaymentRefunded,
    SubscriptionCreated,
    SubscriptionUpdated,
    SubscriptionCanceled,
    InvoicePaid,
    InvoiceFailed,
    CustomerCreated,
    CustomerUpdated,
    PaymentMethodAttached,
    PaymentMethodDetached,
    Other
}

/// <summary>
/// Card brand types for payment methods
/// </summary>
public enum CardBrand
{
    Visa,
    Mastercard,
    AmericanExpress,
    Discover,
    JCB,
    DinersClub,
    UnionPay,
    Other,
    Unknown
}

/// <summary>
/// Payment provider types
/// </summary>
public enum PaymentProvider
{
    Stripe,
    PayPal,
    Square,
    Braintree,
    Other
}