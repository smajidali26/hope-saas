using Hope.Core.Entities.SaaS;
using Hope.Core.Entities;
using Hope.Application.DTOs.Requests;
using Hope.Application.DTOs.Responses;

namespace Hope.Application.Common.Interfaces.Payments;

/// <summary>
/// Payment gateway service interface for processing payments and subscriptions
/// </summary>
public interface IPaymentGatewayService
{
    /// <summary>
    /// Process a one-time payment
    /// </summary>
    Task<PaymentResultDto> ProcessPaymentAsync(PaymentRequestDto request, CancellationToken cancellationToken = default);

    /// <summary>
    /// Create a subscription with the payment gateway
    /// </summary>
    Task<SubscriptionResultDto> CreateSubscriptionAsync(CreateGatewaySubscriptionRequestDto request, CancellationToken cancellationToken = default);

    /// <summary>
    /// Update an existing subscription
    /// </summary>
    Task<SubscriptionResultDto> UpdateSubscriptionAsync(UpdateGatewaySubscriptionRequestDto request, CancellationToken cancellationToken = default);

    /// <summary>
    /// Cancel a subscription
    /// </summary>
    Task<SubscriptionResultDto> CancelSubscriptionAsync(string subscriptionId, CancellationToken cancellationToken = default);

    /// <summary>
    /// Handle webhook events from the payment gateway
    /// </summary>
    Task HandleWebhookAsync(WebhookEventDto webhookEvent, CancellationToken cancellationToken = default);

    /// <summary>
    /// Generate an invoice for a subscription
    /// </summary>
    Task<InvoiceResultDto> GenerateInvoiceAsync(Guid subscriptionId, CancellationToken cancellationToken = default);

    /// <summary>
    /// Get payment method for a customer
    /// </summary>
    Task<PaymentMethodResultDto> GetPaymentMethodAsync(string customerId, CancellationToken cancellationToken = default);

    /// <summary>
    /// Update payment method for a customer
    /// </summary>
    Task<PaymentMethodResultDto> UpdatePaymentMethodAsync(string customerId, PaymentMethodRequestDto request, CancellationToken cancellationToken = default);
}

/// <summary>
/// Stripe-specific payment gateway service
/// </summary>
public interface IStripePaymentService : IPaymentGatewayService
{
    /// <summary>
    /// Create a Stripe customer
    /// </summary>
    Task<CustomerResultDto> CreateCustomerAsync(CreateCustomerRequestDto request, CancellationToken cancellationToken = default);

    /// <summary>
    /// Create a payment intent for setup
    /// </summary>
    Task<PaymentIntentResultDto> CreateSetupIntentAsync(string customerId, CancellationToken cancellationToken = default);

    /// <summary>
    /// Retrieve Stripe subscription
    /// </summary>
    Task<StripeSubscriptionInfoDto> GetStripeSubscriptionAsync(string subscriptionId, CancellationToken cancellationToken = default);
}