using InexaAuth.Shareds.Mails;
using MimeKit;

namespace InexaAuth.Shareds.Services.Mailings.Mails;
public interface IEmailService
{
	Task<MimeMessage> GenerateMimeMessage(MailData mailData, CancellationToken ct);
}