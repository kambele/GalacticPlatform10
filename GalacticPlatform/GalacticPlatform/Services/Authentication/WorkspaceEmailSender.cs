using System.Data.Entity;
using System.Net;
using System.Net.Mail;
using BSAB_RegulatGen;
using Microsoft.AspNetCore.Identity.UI.Services;

namespace ThePlatformCore.Services.Authentication;

internal sealed class WorkspaceEmailSender(IHttpContextAccessor accessor) : IEmailSender
{
    internal async Task<bool> IsConfiguredAsync()
    {
        var settings = await ReadSettingsAsync();
        return settings != null && !string.IsNullOrWhiteSpace(settings.Host) && MailAddress.TryCreate(settings.FromEmail, out _);
    }

    public async Task SendEmailAsync(string email, string subject, string htmlMessage)
    {
        var settings = await ReadSettingsAsync();
        if (settings == null || string.IsNullOrWhiteSpace(settings.Host) || string.IsNullOrWhiteSpace(settings.FromEmail))
            throw new InvalidOperationException("Account email is not configured for the selected application.");

        var port = int.TryParse(settings.Port, out var configuredPort) && configuredPort is > 0 and <= 65535
            ? configuredPort : 587;
        var connectionType = settings.ConnectionType?.Trim().ToUpperInvariant();
        using var smtp = new SmtpClient(settings.Host, port)
        {
            UseDefaultCredentials = false,
            EnableSsl = connectionType is "SSL" or "TLS" or "STARTTLS"
        };
        if (!string.IsNullOrWhiteSpace(settings.Username))
            smtp.Credentials = new NetworkCredential(settings.Username, settings.Password);

        using var message = new MailMessage
        {
            From = new MailAddress(settings.FromEmail, settings.FromName),
            Subject = subject,
            Body = ApplyTemplate(settings.Template, htmlMessage),
            IsBodyHtml = true
        };
        message.To.Add(email);
        using var timeout = CancellationTokenSource.CreateLinkedTokenSource(accessor.HttpContext?.RequestAborted ?? CancellationToken.None);
        timeout.CancelAfter(TimeSpan.FromSeconds(10));
        await smtp.SendMailAsync(message, timeout.Token);
    }

    private async Task<MailSettings?> ReadSettingsAsync()
    {
        var request = accessor.HttpContext;
        var connection = request?.Session.GetString("ConnectionString");
        if (string.IsNullOrWhiteSpace(connection)) return null;

        using var db = new BSABEntities(connection);
        return await db.system_setting.AsNoTracking().Where(item => !item.is_deleted).OrderBy(item => item.id)
            .Select(item => new MailSettings
            {
                Host = item.smtp_host, Port = item.smtp_port, FromEmail = item.smtp_from_email_address, FromName = item.smtp_from_name,
                Username = item.smtp_username, Password = item.smtp_password, ConnectionType = item.smtp_connection_type, Template = item.email_template
            }).FirstOrDefaultAsync(request!.RequestAborted);
    }

    private static string ApplyTemplate(string? template, string html)
    {
        if (string.IsNullOrWhiteSpace(template)) return html;
        foreach (var token in new[] { "{{CONTENT}}", "[[CONTENT]]", "{CONTENT}", "[CONTENT]" })
        {
            if (template.Contains(token, StringComparison.OrdinalIgnoreCase))
                return template.Replace(token, html, StringComparison.OrdinalIgnoreCase);
        }

        return html;
    }

    private sealed class MailSettings
    {
        public string? Host { get; set; }
        public string? Port { get; set; }
        public string? FromEmail { get; set; }
        public string? FromName { get; set; }
        public string? Username { get; set; }
        public string? Password { get; set; }
        public string? ConnectionType { get; set; }
        public string? Template { get; set; }
    }
}
