using Hope.Application.Common.Interfaces;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.Logging;
using MailKit.Net.Smtp;
using MailKit.Security;
using MimeKit;
using System.Text.Json;

namespace Hope.Infrastructure.Services.Communications;

/// <summary>
/// Email service implementation using MailKit for SMTP
/// </summary>
public class EmailService : IEmailService
{
    private readonly IConfiguration _configuration;
    private readonly ILogger<EmailService> _logger;
    private readonly EmailConfiguration _emailConfig;

    public EmailService(IConfiguration configuration, ILogger<EmailService> logger)
    {
        _configuration = configuration;
        _logger = logger;
        _emailConfig = _configuration.GetSection("Email").Get<EmailConfiguration>() ?? new EmailConfiguration();
    }

    public async Task SendEmailAsync(string to, string subject, string body, bool isHtml = true, CancellationToken cancellationToken = default)
    {
        ArgumentException.ThrowIfNullOrWhiteSpace(to, nameof(to));
        ArgumentException.ThrowIfNullOrWhiteSpace(subject, nameof(subject));
        ArgumentException.ThrowIfNullOrWhiteSpace(body, nameof(body));

        await SendEmailAsync(new[] { to }, subject, body, isHtml, cancellationToken);
    }

    public async Task SendEmailAsync(IEnumerable<string> to, string subject, string body, bool isHtml = true, CancellationToken cancellationToken = default)
    {
        ArgumentNullException.ThrowIfNull(to);
        ArgumentException.ThrowIfNullOrWhiteSpace(subject, nameof(subject));
        ArgumentException.ThrowIfNullOrWhiteSpace(body, nameof(body));

        var recipients = to.ToList();
        if (!recipients.Any())
        {
            throw new ArgumentException("At least one recipient is required", nameof(to));
        }

        try
        {
            var message = new MimeMessage();
            
            // Set sender
            message.From.Add(new MailboxAddress(_emailConfig.SenderName, _emailConfig.SenderEmail));
            
            // Set recipients
            foreach (var recipient in recipients)
            {
                if (MailboxAddress.TryParse(recipient, out var mailboxAddress))
                {
                    message.To.Add(mailboxAddress);
                }
                else
                {
                    _logger.LogWarning("Invalid email address: {Email}", recipient);
                }
            }

            if (!message.To.Any())
            {
                throw new ArgumentException("No valid recipients found", nameof(to));
            }

            message.Subject = subject;

            // Create body
            var bodyBuilder = new BodyBuilder();
            if (isHtml)
            {
                bodyBuilder.HtmlBody = body;
            }
            else
            {
                bodyBuilder.TextBody = body;
            }

            message.Body = bodyBuilder.ToMessageBody();

            // Send email
            using var client = new SmtpClient();
            
            await client.ConnectAsync(_emailConfig.SmtpHost, _emailConfig.SmtpPort, 
                _emailConfig.UseSsl ? SecureSocketOptions.SslOnConnect : SecureSocketOptions.StartTls, 
                cancellationToken);

            if (!string.IsNullOrEmpty(_emailConfig.Username))
            {
                await client.AuthenticateAsync(_emailConfig.Username, _emailConfig.Password, cancellationToken);
            }

            await client.SendAsync(message, cancellationToken);
            await client.DisconnectAsync(true, cancellationToken);

            _logger.LogInformation("Email sent successfully to {Recipients} with subject: {Subject}", 
                string.Join(", ", recipients), subject);
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Failed to send email to {Recipients} with subject: {Subject}", 
                string.Join(", ", recipients), subject);
            throw;
        }
    }

    public async Task SendTemplateEmailAsync(string to, string templateName, object model, CancellationToken cancellationToken = default)
    {
        ArgumentException.ThrowIfNullOrWhiteSpace(to, nameof(to));
        ArgumentException.ThrowIfNullOrWhiteSpace(templateName, nameof(templateName));
        ArgumentNullException.ThrowIfNull(model);

        try
        {
            var template = await LoadEmailTemplateAsync(templateName, cancellationToken);
            if (template == null)
            {
                throw new InvalidOperationException($"Email template '{templateName}' not found");
            }

            // Simple template rendering - replace placeholders with model properties
            var renderedSubject = RenderTemplate(template.Subject, model);
            var renderedBody = RenderTemplate(template.Body, model);

            await SendEmailAsync(to, renderedSubject, renderedBody, template.IsHtml, cancellationToken);

            _logger.LogInformation("Template email '{Template}' sent successfully to {Recipient}", templateName, to);
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Failed to send template email '{Template}' to {Recipient}", templateName, to);
            throw;
        }
    }

    public async Task QueueEmailAsync(string to, string subject, string body, bool isHtml = true, CancellationToken cancellationToken = default)
    {
        // For now, just send immediately. In a production environment, 
        // this would queue the email in a background job system like Hangfire
        _logger.LogInformation("Queueing email for background processing to {Recipient}", to);
        
        // This would typically be:
        // await _backgroundJobClient.EnqueueAsync(() => SendEmailAsync(to, subject, body, isHtml, CancellationToken.None));
        
        // For Phase 1, send immediately
        await SendEmailAsync(to, subject, body, isHtml, cancellationToken);
    }

    private string RenderTemplate(string template, object model)
    {
        var result = template;
        var modelType = model.GetType();
        var properties = modelType.GetProperties();

        foreach (var property in properties)
        {
            var placeholder = $"{{{property.Name}}}";
            var value = property.GetValue(model)?.ToString() ?? "";
            result = result.Replace(placeholder, value);
        }

        return result;
    }

    private async Task<EmailTemplate?> LoadEmailTemplateAsync(string templateName, CancellationToken cancellationToken)
    {
        try
        {
            // Load from embedded resources or file system
            var templatePath = Path.Combine("Templates", "Email", $"{templateName}.json");
            
            if (!File.Exists(templatePath))
            {
                _logger.LogWarning("Email template file not found: {TemplatePath}", templatePath);
                return null;
            }

            var templateJson = await File.ReadAllTextAsync(templatePath, cancellationToken);
            var template = JsonSerializer.Deserialize<EmailTemplate>(templateJson, new JsonSerializerOptions
            {
                PropertyNameCaseInsensitive = true
            });

            return template;
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Error loading email template: {TemplateName}", templateName);
            return null;
        }
    }
}

/// <summary>
/// Email configuration settings
/// </summary>
public class EmailConfiguration
{
    public string SmtpHost { get; set; } = "localhost";
    public int SmtpPort { get; set; } = 587;
    public bool UseSsl { get; set; } = true;
    public string Username { get; set; } = "";
    public string Password { get; set; } = "";
    public string SenderEmail { get; set; } = "noreply@hopesaas.com";
    public string SenderName { get; set; } = "Hope SaaS Platform";
}

/// <summary>
/// Email template model
/// </summary>
public class EmailTemplate
{
    public string Subject { get; set; } = "";
    public string Body { get; set; } = "";
    public bool IsHtml { get; set; } = true;
    public string Category { get; set; } = "";
    public string Description { get; set; } = "";
}