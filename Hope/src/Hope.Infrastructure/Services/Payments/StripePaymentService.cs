using Hope.Application.Common.Interfaces.Payments;
using Hope.Application.DTOs.Requests;
using Hope.Application.DTOs.Responses;
using Hope.Application.DTOs.Payments;
using Hope.Core.Entities.SaaS;
using Hope.Core.Entities;
using Hope.Infrastructure.Data;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.Logging;
using Stripe;
using System.Text.Json;

namespace Hope.Infrastructure.Services.Payments;

/// <summary>
/// Stripe payment service implementation
/// </summary>
public class StripePaymentService : IStripePaymentService
{
    private readonly HopeDbContext _context;
    private readonly IConfiguration _configuration;
    private readonly ILogger<StripePaymentService> _logger;
    private readonly string _stripeSecretKey;
    private readonly string _stripeWebhookSecret;

    public StripePaymentService(
        HopeDbContext context, 
        IConfiguration configuration, 
        ILogger<StripePaymentService> logger)
    {
        _context = context;
        _configuration = configuration;
        _logger = logger;
        
        _stripeSecretKey = _configuration["Stripe:SecretKey"] ?? throw new InvalidOperationException("Stripe secret key not configured");
        _stripeWebhookSecret = _configuration["Stripe:WebhookSecret"] ?? "";
        
        StripeConfiguration.ApiKey = _stripeSecretKey;
    }

    public async Task<PaymentResultDto> ProcessPaymentAsync(PaymentRequestDto request, CancellationToken cancellationToken = default)
    {
        ArgumentNullException.ThrowIfNull(request);

        try
        {
            var paymentIntentService = new PaymentIntentService();
            
            var createOptions = new PaymentIntentCreateOptions
            {
                Amount = (long)(request.Amount * 100), // Stripe uses cents
                Currency = request.Currency.ToLower(),
                Customer = request.CustomerId,
                PaymentMethod = request.PaymentMethodId,
                Description = request.Description,
                ConfirmationMethod = "manual",
                Confirm = true,
                Metadata = request.Metadata
            };

            var paymentIntent = await paymentIntentService.CreateAsync(createOptions, cancellationToken: cancellationToken);

            return new PaymentResultDto
            {
                Success = paymentIntent.Status == "succeeded",
                PaymentId = paymentIntent.Id,
                TransactionId = paymentIntent.Id,
                Status = MapStripePaymentStatus(paymentIntent.Status),
                Amount = request.Amount,
                Currency = request.Currency,
                ProcessedAt = DateTime.UtcNow,
                ErrorMessage = paymentIntent.Status != "succeeded" ? $"Payment status: {paymentIntent.Status}" : null
            };
        }
        catch (StripeException ex)
        {
            _logger.LogError(ex, "Stripe payment processing failed for customer {CustomerId}", request.CustomerId);
            return new PaymentResultDto
            {
                Success = false,
                ErrorMessage = ex.Message,
                Status = PaymentStatus.Failed.ToString(),
                Amount = request.Amount,
                Currency = request.Currency,
                ProcessedAt = DateTime.UtcNow
            };
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Payment processing failed for customer {CustomerId}", request.CustomerId);
            throw;
        }
    }

    public async Task<SubscriptionResultDto> CreateSubscriptionAsync(CreateGatewaySubscriptionRequestDto request, CancellationToken cancellationToken = default)
    {
        ArgumentNullException.ThrowIfNull(request);

        try
        {
            var subscriptionService = new SubscriptionService();
            
            var createOptions = new SubscriptionCreateOptions
            {
                Customer = request.CustomerId,
                Items = new List<SubscriptionItemOptions>
                {
                    new() { Price = request.PriceId }
                },
                DefaultPaymentMethod = request.PaymentMethodId,
                Metadata = request.Metadata
            };

            if (request.TrialPeriodDays > 0)
            {
                createOptions.TrialPeriodDays = request.TrialPeriodDays;
            }

            var subscription = await subscriptionService.CreateAsync(createOptions, cancellationToken: cancellationToken);

            return new SubscriptionResultDto
            {
                Success = true,
                SubscriptionId = subscription.Id,
                CustomerId = subscription.CustomerId,
                Status = MapStripeSubscriptionStatus(subscription.Status),
                CurrentPeriodStart = subscription.CurrentPeriodStart,
                CurrentPeriodEnd = subscription.CurrentPeriodEnd,
                TrialEnd = subscription.TrialEnd,
                Amount = subscription.Items.Data.FirstOrDefault()?.Price?.UnitAmount / 100m ?? 0,
                Currency = subscription.Items.Data.FirstOrDefault()?.Price?.Currency ?? "usd"
            };
        }
        catch (StripeException ex)
        {
            _logger.LogError(ex, "Stripe subscription creation failed for customer {CustomerId}", request.CustomerId);
            return new SubscriptionResultDto
            {
                Success = false,
                ErrorMessage = ex.Message,
                Status = SubscriptionStatus.Expired.ToString()
            };
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Subscription creation failed for customer {CustomerId}", request.CustomerId);
            throw;
        }
    }

    public async Task<SubscriptionResultDto> UpdateSubscriptionAsync(UpdateGatewaySubscriptionRequestDto request, CancellationToken cancellationToken = default)
    {
        ArgumentNullException.ThrowIfNull(request);

        try
        {
            var subscriptionService = new SubscriptionService();
            
            var updateOptions = new SubscriptionUpdateOptions
            {
                Metadata = request.Metadata,
                ProrationBehavior = request.ProrateBilling ? "create_prorations" : "none"
            };

            if (!string.IsNullOrEmpty(request.NewPriceId))
            {
                var subscription = await subscriptionService.GetAsync(request.SubscriptionId, cancellationToken: cancellationToken);
                var subscriptionItemId = subscription.Items.Data.FirstOrDefault()?.Id;

                if (subscriptionItemId != null)
                {
                    updateOptions.Items = new List<SubscriptionItemOptions>
                    {
                        new()
                        {
                            Id = subscriptionItemId,
                            Price = request.NewPriceId
                        }
                    };
                }
            }

            var updatedSubscription = await subscriptionService.UpdateAsync(request.SubscriptionId, updateOptions, cancellationToken: cancellationToken);

            return new SubscriptionResultDto
            {
                Success = true,
                SubscriptionId = updatedSubscription.Id,
                CustomerId = updatedSubscription.CustomerId,
                Status = MapStripeSubscriptionStatus(updatedSubscription.Status),
                CurrentPeriodStart = updatedSubscription.CurrentPeriodStart,
                CurrentPeriodEnd = updatedSubscription.CurrentPeriodEnd,
                Amount = updatedSubscription.Items.Data.FirstOrDefault()?.Price?.UnitAmount / 100m ?? 0,
                Currency = updatedSubscription.Items.Data.FirstOrDefault()?.Price?.Currency ?? "usd"
            };
        }
        catch (StripeException ex)
        {
            _logger.LogError(ex, "Stripe subscription update failed for subscription {SubscriptionId}", request.SubscriptionId);
            return new SubscriptionResultDto
            {
                Success = false,
                ErrorMessage = ex.Message,
                Status = SubscriptionStatus.Expired.ToString()
            };
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Subscription update failed for subscription {SubscriptionId}", request.SubscriptionId);
            throw;
        }
    }

    public async Task<SubscriptionResultDto> CancelSubscriptionAsync(string subscriptionId, CancellationToken cancellationToken = default)
    {
        ArgumentException.ThrowIfNullOrWhiteSpace(subscriptionId);

        try
        {
            var subscriptionService = new SubscriptionService();
            var cancelOptions = new SubscriptionCancelOptions();

            var subscription = await subscriptionService.CancelAsync(subscriptionId, cancelOptions, cancellationToken: cancellationToken);

            return new SubscriptionResultDto
            {
                Success = true,
                SubscriptionId = subscription.Id,
                CustomerId = subscription.CustomerId,
                Status = MapStripeSubscriptionStatus(subscription.Status),
                CurrentPeriodStart = subscription.CurrentPeriodStart,
                CurrentPeriodEnd = subscription.CurrentPeriodEnd
            };
        }
        catch (StripeException ex)
        {
            _logger.LogError(ex, "Stripe subscription cancellation failed for subscription {SubscriptionId}", subscriptionId);
            return new SubscriptionResultDto
            {
                Success = false,
                ErrorMessage = ex.Message,
                Status = SubscriptionStatus.Expired.ToString()
            };
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Subscription cancellation failed for subscription {SubscriptionId}", subscriptionId);
            throw;
        }
    }

    public async Task HandleWebhookAsync(WebhookEventDto webhookEvent, CancellationToken cancellationToken = default)
    {
        ArgumentNullException.ThrowIfNull(webhookEvent);

        try
        {
            _logger.LogInformation("Processing Stripe webhook event: {EventType} with ID: {EventId}", 
                webhookEvent.Type, webhookEvent.Id);

            switch (webhookEvent.Type)
            {
                case "invoice.payment_succeeded":
                    await HandleInvoicePaymentSucceededAsync(webhookEvent, cancellationToken);
                    break;

                case "invoice.payment_failed":
                    await HandleInvoicePaymentFailedAsync(webhookEvent, cancellationToken);
                    break;

                case "customer.subscription.updated":
                    await HandleSubscriptionUpdatedAsync(webhookEvent, cancellationToken);
                    break;

                case "customer.subscription.deleted":
                    await HandleSubscriptionDeletedAsync(webhookEvent, cancellationToken);
                    break;

                default:
                    _logger.LogInformation("Unhandled webhook event type: {EventType}", webhookEvent.Type);
                    break;
            }
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Error processing webhook event {EventType} with ID {EventId}", 
                webhookEvent.Type, webhookEvent.Id);
            throw;
        }
    }

    public async Task<InvoiceResultDto> GenerateInvoiceAsync(Guid subscriptionId, CancellationToken cancellationToken = default)
    {
        try
        {
            // Get subscription from database
            var subscription = await _context.Subscriptions
                .Include(s => s.Organization)
                .FirstOrDefaultAsync(s => s.Id == subscriptionId, cancellationToken);

            if (subscription == null)
            {
                return new InvoiceResultDto
                {
                    Success = false,
                    ErrorMessage = "Subscription not found"
                };
            }

            var invoiceService = new InvoiceService();
            var createOptions = new InvoiceCreateOptions
            {
                Customer = subscription.ExternalCustomerId,
                AutoAdvance = true
            };

            var invoice = await invoiceService.CreateAsync(createOptions, cancellationToken: cancellationToken);
            var finalizedInvoice = await invoiceService.FinalizeInvoiceAsync(invoice.Id, cancellationToken: cancellationToken);

            return new InvoiceResultDto
            {
                Success = true,
                InvoiceId = finalizedInvoice.Id,
                Amount = finalizedInvoice.AmountDue / 100m,
                Currency = finalizedInvoice.Currency,
                Status = MapStripeInvoiceStatus(finalizedInvoice.Status),
                DueDate = finalizedInvoice.DueDate ?? DateTime.UtcNow.AddDays(30),
                DownloadUrl = finalizedInvoice.InvoicePdf
            };
        }
        catch (StripeException ex)
        {
            _logger.LogError(ex, "Stripe invoice generation failed for subscription {SubscriptionId}", subscriptionId);
            return new InvoiceResultDto
            {
                Success = false,
                ErrorMessage = ex.Message
            };
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Invoice generation failed for subscription {SubscriptionId}", subscriptionId);
            throw;
        }
    }

    public async Task<PaymentMethodResultDto> GetPaymentMethodAsync(string customerId, CancellationToken cancellationToken = default)
    {
        ArgumentException.ThrowIfNullOrWhiteSpace(customerId);

        try
        {
            var paymentMethodService = new PaymentMethodService();
            var listOptions = new PaymentMethodListOptions
            {
                Customer = customerId,
                Type = "card"
            };

            var paymentMethods = await paymentMethodService.ListAsync(listOptions, cancellationToken: cancellationToken);
            var defaultPaymentMethod = paymentMethods.Data.FirstOrDefault();

            if (defaultPaymentMethod == null)
            {
                return new PaymentMethodResultDto
                {
                    Success = false,
                    ErrorMessage = "No payment method found"
                };
            }

            return new PaymentMethodResultDto
            {
                Success = true,
                PaymentMethodId = defaultPaymentMethod.Id,
                Type = defaultPaymentMethod.Type,
                Card = defaultPaymentMethod.Card != null ? new CardDetailsResponseDto
                {
                    Brand = defaultPaymentMethod.Card.Brand,
                    Last4 = defaultPaymentMethod.Card.Last4,
                    ExpMonth = (int)defaultPaymentMethod.Card.ExpMonth,
                    ExpYear = (int)defaultPaymentMethod.Card.ExpYear,
                    Country = defaultPaymentMethod.Card.Country
                } : null,
                IsDefault = true
            };
        }
        catch (StripeException ex)
        {
            _logger.LogError(ex, "Failed to get payment method for customer {CustomerId}", customerId);
            return new PaymentMethodResultDto
            {
                Success = false,
                ErrorMessage = ex.Message
            };
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Error getting payment method for customer {CustomerId}", customerId);
            throw;
        }
    }

    public async Task<PaymentMethodResultDto> UpdatePaymentMethodAsync(string customerId, PaymentMethodRequestDto request, CancellationToken cancellationToken = default)
    {
        ArgumentException.ThrowIfNullOrWhiteSpace(customerId);
        ArgumentNullException.ThrowIfNull(request);

        try
        {
            var paymentMethodService = new PaymentMethodService();
            var createOptions = new PaymentMethodCreateOptions
            {
                Type = request.Type,
                Metadata = request.Metadata
            };

            var paymentMethod = await paymentMethodService.CreateAsync(createOptions, cancellationToken: cancellationToken);
            
            var attachOptions = new PaymentMethodAttachOptions
            {
                Customer = customerId
            };

            await paymentMethodService.AttachAsync(paymentMethod.Id, attachOptions, cancellationToken: cancellationToken);

            return new PaymentMethodResultDto
            {
                Success = true,
                PaymentMethodId = paymentMethod.Id,
                Type = paymentMethod.Type,
                IsDefault = false
            };
        }
        catch (StripeException ex)
        {
            _logger.LogError(ex, "Failed to update payment method for customer {CustomerId}", customerId);
            return new PaymentMethodResultDto
            {
                Success = false,
                ErrorMessage = ex.Message
            };
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Error updating payment method for customer {CustomerId}", customerId);
            throw;
        }
    }

    public async Task<CustomerResultDto> CreateCustomerAsync(CreateCustomerRequestDto request, CancellationToken cancellationToken = default)
    {
        ArgumentNullException.ThrowIfNull(request);

        try
        {
            var customerService = new CustomerService();
            var createOptions = new CustomerCreateOptions
            {
                Email = request.Email,
                Name = request.Name,
                Phone = request.Phone,
                Metadata = request.Metadata
            };

            if (request.Address != null)
            {
                createOptions.Address = new AddressOptions
                {
                    Line1 = request.Address.Line1,
                    Line2 = request.Address.Line2,
                    City = request.Address.City,
                    State = request.Address.State,
                    PostalCode = request.Address.PostalCode,
                    Country = request.Address.Country
                };
            }

            var customer = await customerService.CreateAsync(createOptions, cancellationToken: cancellationToken);

            return new CustomerResultDto
            {
                Success = true,
                CustomerId = customer.Id,
                Email = customer.Email,
                Name = customer.Name
            };
        }
        catch (StripeException ex)
        {
            _logger.LogError(ex, "Failed to create Stripe customer for {Email}", request.Email);
            return new CustomerResultDto
            {
                Success = false,
                ErrorMessage = ex.Message,
                Email = request.Email,
                Name = request.Name
            };
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Error creating Stripe customer for {Email}", request.Email);
            throw;
        }
    }

    public async Task<PaymentIntentResultDto> CreateSetupIntentAsync(string customerId, CancellationToken cancellationToken = default)
    {
        ArgumentException.ThrowIfNullOrWhiteSpace(customerId);

        try
        {
            var setupIntentService = new SetupIntentService();
            var createOptions = new SetupIntentCreateOptions
            {
                Customer = customerId,
                Usage = "off_session"
            };

            var setupIntent = await setupIntentService.CreateAsync(createOptions, cancellationToken: cancellationToken);

            return new PaymentIntentResultDto
            {
                Success = true,
                PaymentIntentId = setupIntent.Id,
                ClientSecret = setupIntent.ClientSecret,
                Status = PaymentIntentStatus.RequiresPaymentMethod.ToString()
            };
        }
        catch (StripeException ex)
        {
            _logger.LogError(ex, "Failed to create setup intent for customer {CustomerId}", customerId);
            return new PaymentIntentResultDto
            {
                Success = false,
                ErrorMessage = ex.Message
            };
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Error creating setup intent for customer {CustomerId}", customerId);
            throw;
        }
    }

    public async Task<StripeSubscriptionInfoDto> GetStripeSubscriptionAsync(string subscriptionId, CancellationToken cancellationToken = default)
    {
        ArgumentException.ThrowIfNullOrWhiteSpace(subscriptionId);

        try
        {
            var subscriptionService = new SubscriptionService();
            var subscription = await subscriptionService.GetAsync(subscriptionId, cancellationToken: cancellationToken);

            return new StripeSubscriptionInfoDto
            {
                Id = subscription.Id,
                CustomerId = subscription.CustomerId,
                Status = MapStripeSubscriptionStatus(subscription.Status),
                CurrentPeriodStart = subscription.CurrentPeriodStart,
                CurrentPeriodEnd = subscription.CurrentPeriodEnd,
                TrialEnd = subscription.TrialEnd,
                Amount = subscription.Items.Data.FirstOrDefault()?.Price?.UnitAmount / 100m ?? 0,
                Currency = subscription.Items.Data.FirstOrDefault()?.Price?.Currency ?? "usd",
                PriceId = subscription.Items.Data.FirstOrDefault()?.Price?.Id
            };
        }
        catch (StripeException ex)
        {
            _logger.LogError(ex, "Failed to get Stripe subscription {SubscriptionId}", subscriptionId);
            throw;
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Error getting Stripe subscription {SubscriptionId}", subscriptionId);
            throw;
        }
    }

    // Private helper methods for webhook handling and status mapping

    private async Task HandleInvoicePaymentSucceededAsync(WebhookEventDto webhookEvent, CancellationToken cancellationToken)
    {
        var eventData = JsonSerializer.Deserialize<JsonElement>(JsonSerializer.Serialize(webhookEvent.Data));
        var invoiceId = eventData.GetProperty("object").GetProperty("id").GetString();
        
        _logger.LogInformation("Processing successful payment for invoice {InvoiceId}", invoiceId);
        // Update subscription status, create payment record, etc.
        await Task.CompletedTask;
    }

    private async Task HandleInvoicePaymentFailedAsync(WebhookEventDto webhookEvent, CancellationToken cancellationToken)
    {
        var eventData = JsonSerializer.Deserialize<JsonElement>(JsonSerializer.Serialize(webhookEvent.Data));
        var invoiceId = eventData.GetProperty("object").GetProperty("id").GetString();
        
        _logger.LogWarning("Processing failed payment for invoice {InvoiceId}", invoiceId);
        // Handle failed payment, send notifications, etc.
        await Task.CompletedTask;
    }

    private async Task HandleSubscriptionUpdatedAsync(WebhookEventDto webhookEvent, CancellationToken cancellationToken)
    {
        var eventData = JsonSerializer.Deserialize<JsonElement>(JsonSerializer.Serialize(webhookEvent.Data));
        var subscriptionId = eventData.GetProperty("object").GetProperty("id").GetString();
        
        _logger.LogInformation("Processing subscription update for {SubscriptionId}", subscriptionId);
        // Update subscription in database
        await Task.CompletedTask;
    }

    private async Task HandleSubscriptionDeletedAsync(WebhookEventDto webhookEvent, CancellationToken cancellationToken)
    {
        var eventData = JsonSerializer.Deserialize<JsonElement>(JsonSerializer.Serialize(webhookEvent.Data));
        var subscriptionId = eventData.GetProperty("object").GetProperty("id").GetString();
        
        _logger.LogInformation("Processing subscription deletion for {SubscriptionId}", subscriptionId);
        // Update subscription status to cancelled in database
        await Task.CompletedTask;
    }

    private static string MapStripePaymentStatus(string stripeStatus) => stripeStatus switch
    {
        "succeeded" => PaymentStatus.Completed.ToString(),
        "pending" => PaymentStatus.Pending.ToString(),
        "processing" => PaymentStatus.Pending.ToString(),
        "requires_action" => PaymentStatus.Pending.ToString(),
        "requires_payment_method" => PaymentStatus.Failed.ToString(),
        "canceled" => PaymentStatus.Cancelled.ToString(),
        _ => PaymentStatus.Failed.ToString()
    };

    private static string MapStripeSubscriptionStatus(string stripeStatus) => stripeStatus switch
    {
        "active" => SubscriptionStatus.Active.ToString(),
        "trialing" => SubscriptionStatus.Trial.ToString(),
        "past_due" => SubscriptionStatus.Suspended.ToString(),
        "canceled" => SubscriptionStatus.Cancelled.ToString(),
        "unpaid" => SubscriptionStatus.Suspended.ToString(),
        _ => SubscriptionStatus.Expired.ToString()
    };

    private static string MapStripeInvoiceStatus(string stripeStatus) => stripeStatus switch
    {
        "draft" => InvoiceStatus.Draft.ToString(),
        "open" => InvoiceStatus.Pending.ToString(),
        "paid" => InvoiceStatus.Paid.ToString(),
        "uncollectible" => InvoiceStatus.Overdue.ToString(),
        "void" => InvoiceStatus.Cancelled.ToString(),
        _ => InvoiceStatus.Draft.ToString()
    };
}