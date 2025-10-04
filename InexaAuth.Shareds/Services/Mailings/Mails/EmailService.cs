using InexaAuth.Shareds.Helpers.Strings;
using InexaAuth.Shareds.Mails;
using Microsoft.Extensions.Logging;
using Microsoft.Extensions.Options;

using MimeKit;

namespace InexaAuth.Shareds.Services.Mailings.Mails;

public class EmailService(ILogger<EmailService> logger, IOptions<SmtpSettings> optionSettings) : IEmailService
{
	private readonly SmtpSettings _smtpSettings = optionSettings.Value;

	public async Task<MimeMessage> GenerateMimeMessage(MailData mailData, CancellationToken ct)
	{
		var mail = new MimeMessage();
		#region Sender / Receiver

		var currentFrom = !string.IsNullOrWhiteSpace(mailData.From) ? mailData.From : _smtpSettings.From;
		mail.From.AddRange(currentFrom.GetListFrom().Select(from => MailboxAddress.Parse(from)));


		if (string.IsNullOrWhiteSpace(mailData.From))
		{
			logger.LogCritical("La configuration de votre service de messagerie n'est pas correcte. Veuillez revoir la configuration.");
			throw new InvalidOperationException("Le service de message est inacessible. Veuillez contacter le service support pour résoudre le problème.");
		}


		if (string.IsNullOrWhiteSpace(mailData.To))
		{
			logger.LogCritical("Le ou les expéditeurs du mail ne sont pas renseigné(s). Veuillez contacter le support.");
			throw new InvalidOperationException("Vérifier si vous avez renseigné l'expéditeur");
		}
		mail.To.AddRange(mailData.To.GetListFrom().Select(mail => MailboxAddress.Parse(mail)));

		if (mail.To.Count == 1)
		{
			if (!string.IsNullOrWhiteSpace(mailData.DisplayName))
				mail.To[0].Name = mailData.DisplayName;
		}


		if (!string.IsNullOrWhiteSpace(mailData.Bcc))
			mail.Bcc.AddRange(mailData.Bcc.GetListFrom().Select(mail => MailboxAddress.Parse(mail)));

		if (!string.IsNullOrWhiteSpace(mailData.Cc))
			mail.Cc.AddRange(mailData.To.GetListFrom().Select(mail => MailboxAddress.Parse(mail)));


		mail.ReplyTo.Add(new MailboxAddress(mailData.ReplyToName ?? _smtpSettings.ResentEmailName,
				mailData.ReplyTo ?? _smtpSettings.ResentEmail));



		#endregion

		#region Content

		var bodyBuilder = new BodyBuilder();
		mail.Subject = mailData.Subject;

		switch (mailData.Format)
		{
			case MailFormat.HTML:
				bodyBuilder.HtmlBody = mailData.Body;
				break;

			case MailFormat.TEXT:
				bodyBuilder.TextBody = mailData.Body;
				break;
		}


		if (mailData.Attachements != null)
		{
			foreach (var attachement in mailData.Attachements)
			{
				if (attachement.Length <= 0) continue;
				byte[] attachementFileByteArray;
				using (var memoryStream = new MemoryStream())
				{
					await attachement.CopyToAsync(memoryStream, ct);
					attachementFileByteArray = memoryStream.ToArray();
				}

				bodyBuilder.Attachments.Add(attachement.FileName, attachementFileByteArray, ContentType.Parse(attachement.ContentType));
			}
		}

		mail.Body = bodyBuilder.ToMessageBody();
		return mail;
		#endregion

	}
}
