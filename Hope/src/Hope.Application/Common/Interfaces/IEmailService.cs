namespace Hope.Application.Common.Interfaces;

/// <summary>
/// Email service interface
/// </summary>
public interface IEmailService
{
    /// <summary>
    /// Sends an email
    /// </summary>
    Task SendEmailAsync(string to, string subject, string body, bool isHtml = true, CancellationToken cancellationToken = default);

    /// <summary>
    /// Sends an email to multiple recipients
    /// </summary>
    Task SendEmailAsync(IEnumerable<string> to, string subject, string body, bool isHtml = true, CancellationToken cancellationToken = default);

    /// <summary>
    /// Sends an email using a template
    /// </summary>
    Task SendTemplateEmailAsync(string to, string templateName, object model, CancellationToken cancellationToken = default);

    /// <summary>
    /// Queues an email for later sending
    /// </summary>
    Task QueueEmailAsync(string to, string subject, string body, bool isHtml = true, CancellationToken cancellationToken = default);
}