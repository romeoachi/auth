using InexaAuth.Shareds.Mails;
using InexaAuth.Shareds.Services.Mailings.Mails;
using InexaAuth.Shareds.Services.Mailings.Smtps;
using Microsoft.AspNetCore.Http;

namespace InexaAuth.Shareds.Services.Mailings.Senders;

internal class EmailSender(IEmailService emailService, ISmptService smptService) : IEmailSender
{
	public async Task<string> SendAsync(MailFormat format = MailFormat.TEXT, params string[] valueskeys)
	{
		var mailData = MailData.Get(format, valueskeys);
		var mimeMessage = await emailService.GenerateMimeMessage(mailData, CancellationToken.None);
		return await smptService.SendMailAsync(mimeMessage, CancellationToken.None);
	}

	public async Task<string> SendAsync(MailFormat format = MailFormat.TEXT, IFormFileCollection? attachements = null, params string[] valueskeys)
	{
		var mailData = MailData.Get(format, attachements, valueskeys);
		var mimeMessage = await emailService.GenerateMimeMessage(mailData, CancellationToken.None);
		return await smptService.SendMailAsync(mimeMessage, CancellationToken.None);
	}
}
