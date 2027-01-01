using System;
using System.Linq;
using System.Threading;
using System.Threading.Tasks;
using MailKit;
using MailKit.Net.Smtp;
using MailKit.Security;
using Microsoft.Extensions.Logging;
using Microsoft.Extensions.Options;
using MimeKit;
using Modaresen.Application.Abstractions;

namespace Modaresen.Infrastructure.Email;

public class SmtpEmailSender : IEmailSender
{
	private readonly SmtpOptions _options;

	private readonly ILogger<SmtpEmailSender> _logger;

	public bool IsConfigured
	{
		get
		{
			if (!string.IsNullOrWhiteSpace(_options.Host))
			{
				return !string.IsNullOrWhiteSpace(_options.FromAddress);
			}
			return false;
		}
	}

	public SmtpEmailSender(IOptions<SmtpOptions> options, ILogger<SmtpEmailSender> logger)
	{
		_options = options.Value;
		_logger = logger;
	}

	public async Task SendAsync(string to, string subject, string htmlBody, CancellationToken cancellationToken = default(CancellationToken))
	{
		if (!IsConfigured)
		{
			throw new InvalidOperationException("SMTP is not configured");
		}
		MimeMessage message = new MimeMessage();
		message.From.Add((InternetAddress)new MailboxAddress(_options.FromName, _options.FromAddress));
		message.To.Add((InternetAddress)(object)MailboxAddress.Parse(to));
		message.Subject = subject;
		message.Body = new BodyBuilder
		{
			HtmlBody = htmlBody
		}.ToMessageBody();
		SmtpClient client = new SmtpClient();
		try
		{
			await ((MailService)client).ConnectAsync(_options.Host, _options.Port, _options.Port == 465 ? SecureSocketOptions.SslOnConnect : SecureSocketOptions.StartTls, cancellationToken);
			if (!string.IsNullOrWhiteSpace(_options.Username))
			{
				await ((MailService)client).AuthenticateAsync(_options.Username, _options.Password, cancellationToken);
			}
			await ((MailTransport)client).SendAsync(message, cancellationToken, (ITransferProgress)null);
			await ((MailService)client).DisconnectAsync(true, cancellationToken);
			_logger.LogInformation("verification mail sent to {Domain}", to.Split('@').LastOrDefault());
		}
		catch (Exception ex)
		{
			_logger.LogError(ex, "smtp send failed");
			try
			{
				System.IO.File.AppendAllText(System.IO.Path.Combine(AppContext.BaseDirectory, "smtp-error.txt"), DateTimeOffset.UtcNow.ToString("O") + " " + ex.GetType().FullName + ": " + ex.Message + System.Environment.NewLine);
			}
			catch
			{
			}
		}
		finally
		{
			((IDisposable)client)?.Dispose();
		}
	}
}
