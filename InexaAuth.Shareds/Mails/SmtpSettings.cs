namespace InexaAuth.Shareds.Mails;

public class SmtpSettings
{
	public string? DisplayName { get; set; }
	public string? From { get; set; }
	public string? UserName { get; set; }
	public string? Password { get; set; }
	public string? Host { get; set; }

	public string? ReplayTo { get; set; }
	public string? ReplyToName { get; set; }

	public int Port { get; set; }
	public bool UseSSL { get; set; }
	public bool UseStartTls { get; set; }
	public string? ResentEmailName { get; internal set; }
	public string ResentEmail { get; internal set; }
}
