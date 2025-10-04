using InexaAuth.Shareds.Binders;
using Microsoft.AspNetCore.Http;

namespace InexaAuth.Shareds.Mails;

public class MailData
{
	public string To { get; } = string.Empty;
	public string Bcc { get; } = string.Empty;
	public string Cc { get; } = string.Empty;

	public string From { get; private set; } = string.Empty;

	public string? DisplayName { get; } = string.Empty;

	public string? ReplyTo { get; private set; } = string.Empty;

	public string? ReplyToName { get; private set; } = string.Empty;


	public string Subject { get; } = string.Empty;

	public string Body { get; } = string.Empty;

	public MailFormat Format { get; private set; }

	public IFormFileCollection? Attachements { get; set; }

	public static MailData Get(MailFormat format = MailFormat.TEXT, params string[] content)
	{
		var mailData = MiniBinder.Bind<MailData>(content);
		mailData.Format = format;
		return mailData;
	}

	public static MailData Get(MailFormat format = MailFormat.TEXT, IFormFileCollection? attachements = null, params string[] content)
	{
		var mailData = MiniBinder.Bind<MailData>(content);
		mailData.Format = format;
		mailData.Attachements = attachements;
		return mailData;
	}

	public MailData()
	{

	}

	public void SetReplayTo(string? replyTo)
	{
		if (!string.IsNullOrWhiteSpace(replyTo))
			ReplyTo = replyTo;
	}

	public void SetReplayToName(string? replyToName)
	{
		if (!string.IsNullOrWhiteSpace(replyToName))
			ReplyToName = replyToName;
	}

	public void SetSender(string? mailModelSender)
	{
		if (!string.IsNullOrWhiteSpace(mailModelSender))
			From = mailModelSender;
	}
}
