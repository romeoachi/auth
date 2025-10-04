using InexaAuth.Shareds.Mails;
using MailKit.Net.Smtp;
using MailKit.Security;
using Microsoft.Extensions.Logging;
using Microsoft.Extensions.Options;
using MimeKit;

namespace InexaAuth.Shareds.Services.Mailings.Smtps;
internal sealed class SmptService(ILogger<SmptService> logger, IOptions<SmtpSettings> mailOptions) : ISmptService
{
	private readonly SmtpSettings _smtpSettings = mailOptions.Value;
	private SecureSocketOptions _secureSocketOptions = SecureSocketOptions.None;
	public async Task<string> SendMailAsync(MimeMessage message, CancellationToken cancellationToken)
	{
		using var smtpClient = new SmtpClient();
		try
		{
			await InitializeSmtpConnexion(smtpClient, cancellationToken);
			AddFinalMailSender(message);
			var response = await smtpClient.SendAsync(message);
			logger.LogInformation("Succes de l'envoie du mail : {reponse}", response);
			return response;
		}
		catch (Exception ex)
		{
			logger.LogError(ex, "Erreur survenue lors de l'envoi mail");
			throw;
		}
		finally
		{
			await smtpClient.DisconnectAsync(true, cancellationToken);
		}
	}


	#region Private Methods


	private void AddFinalMailSender(MimeMessage message)
	{
		if (message.From.Count != 0)
			return;
		message.From.Add(MailboxAddress.Parse(_smtpSettings.From));
	}

	private async Task InitializeSmtpConnexion(SmtpClient smtpClient, CancellationToken cancellationToken)
	{
		SetStocketSecureOptins();
		await smtpClient.ConnectAsync(_smtpSettings.Host, _smtpSettings.Port, _secureSocketOptions, cancellationToken);
		await smtpClient.AuthenticateAsync(_smtpSettings.UserName, _smtpSettings.Password, cancellationToken);
	}

	// 🔹 Initialise le protocole de sécurité
	private void SetStocketSecureOptins()
	{
		if (_smtpSettings.UseSSL)
			_secureSocketOptions = SecureSocketOptions.SslOnConnect;
		else if (_smtpSettings.UseStartTls)
			_secureSocketOptions = SecureSocketOptions.StartTls;
	}

	#endregion
}
