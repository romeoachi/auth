using Microsoft.Extensions.Configuration;
using System.Security.Cryptography;
using System.Text;

namespace InexaAuth.Shareds.Services.Encryption;
public class AesGcmEncryptionService : IEncryptionService
{
	private readonly byte[] _key;
	public AesGcmEncryptionService(IConfiguration configuration)
	{
		var keyBase64 = Environment.GetEnvironmentVariable("Encryption__MasterKey")
						?? configuration["Encryption:MasterKey"]
						?? throw new InvalidOperationException("Encryption master key missing.");
		_key = Convert.FromBase64String(keyBase64);
		if (_key.Length != 32) throw new InvalidOperationException("Master key must be 32 bytes (Base64).");
	}

	public string Encrypt(string plainText)
	{
		var plainBytes = Encoding.UTF8.GetBytes(plainText);
		var nonce = RandomNumberGenerator.GetBytes(12);
		var cipher = new byte[plainBytes.Length];
		var tag = new byte[16];
		using var aes = new AesGcm(_key);
		aes.Encrypt(nonce, plainBytes, cipher, tag);
		// Format: nonce(12) + tag(16) + cipher
		var result = new byte[nonce.Length + tag.Length + cipher.Length];
		Buffer.BlockCopy(nonce, 0, result, 0, nonce.Length);
		Buffer.BlockCopy(tag, 0, result, nonce.Length, tag.Length);
		Buffer.BlockCopy(cipher, 0, result, nonce.Length + tag.Length, cipher.Length);
		return Convert.ToBase64String(result);
	}

	public string Decrypt(string cipherText)
	{
		var data = Convert.FromBase64String(cipherText);
		var nonce = data[..12];
		var tag = data[12..28];
		var cipher = data[28..];
		var plain = new byte[cipher.Length];
		using var aes = new AesGcm(_key);
		aes.Decrypt(nonce, cipher, tag, plain);
		return Encoding.UTF8.GetString(plain);
	}
}


