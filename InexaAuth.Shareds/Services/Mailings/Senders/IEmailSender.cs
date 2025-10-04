using InexaAuth.Shareds.Mails;
using Microsoft.AspNetCore.Http;

namespace InexaAuth.Shareds.Services.Mailings.Senders;

public interface IEmailSender
{
	Task<string> SendAsync(MailFormat format, params string[] valueskeys);
	Task<string> SendAsync(MailFormat format, IFormFileCollection? attachements = null, params string[] valueskeys);
}
