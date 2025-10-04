namespace InexaAuth.Shareds.AppSettings;

public static class AppSettingKeys
{
	public static class JwtToken
	{
		public const string Issuer = "JwtToken:Issuer";
		public const string Audience = "JwtToken:Audience";
		public const string SecretBase64 = "JwtToken:SecretBase64";
		public const string TokenValidityMinutes = "JwtToken:TokenValidityMinutes";
		public const string RefreshWindowMinutes = "JwtToken:RefreshWindowMinutes";
	}

	public static class MailSettings
	{
		public const string DisplayName = "MailSettings:DisplayName";
		public const string From = "MailSettings:From";
		public const string UserName = "MailSettings:UserName";
		public const string Password = "MailSettings:Password";
		public const string Host = "MailSettings:Host";
		public const string Port = "MailSettings:Port";
	}

	public static class RootAdmin
	{
		public const string Email = "RootAdmin:Email";
	}

	public static class Elasticsearch
	{
		public const string NodeUris = "Elasticsearch:NodeUris";
		public const string ConnectionUsername = "Elasticsearch:ConnectionUsername";
		public const string ConnectionPassword = "Elasticsearch:ConnectionPassword";
	}
}
