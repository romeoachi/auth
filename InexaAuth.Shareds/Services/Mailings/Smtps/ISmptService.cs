using MimeKit;

namespace InexaAuth.Shareds.Services.Mailings.Smtps;
public interface ISmptService
{
	Task<string> SendMailAsync(MimeMessage message, CancellationToken cancellationToken);
}