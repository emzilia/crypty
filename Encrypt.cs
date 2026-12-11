using System.Formats.Tar;
using System.IO.Compression;
using System.Security.Cryptography;
using System.Runtime.InteropServices;

public static class Encrypt
{
	const int KeySize = 32;
	const int SaltSize = 16; 

	private static string CreateArchiveIfDir(string fileName)
	{
		if (Directory.Exists(fileName)) {
			if (RuntimeInformation.IsOSPlatform(OSPlatform.Windows)) {
				ZipFile.CreateFromDirectory(fileName, fileName + ".zip");
				fileName = fileName + ".zip";
			} else {
				TarFile.CreateFromDirectory(fileName, fileName + ".tar", false);
				fileName = fileName + ".tar";
			}
		}

		return fileName;
	}
	
	public static void Encryption(string fileName, KeyType keyType)
	{
		string keyPath;
		(byte[] key, byte[] salt) keySalt;
		
		if (keyType == KeyType.KeyFile) {
			keyPath = Path.Combine(Directory.GetCurrentDirectory(), "key");
			keySalt.key = new byte[KeySize];

			if (File.Exists(keyPath)) {
				keySalt.key = File.ReadAllBytes(keyPath);
			} else {
				RandomNumberGenerator.Fill(keySalt.key);
			}
			keySalt.salt = new byte[0];
		} else {
			keySalt = Pbkdf2Key.Create();
		}
		
		string plaintextPath = CreateArchiveIfDir(fileName);
		string ciphertextPath = plaintextPath + ".enc";

		using var aes = new AesGcm(keySalt.key, AesGcm.TagByteSizes.MaxSize);

		byte[] nonce = new byte[AesGcm.NonceByteSizes.MaxSize];
		RandomNumberGenerator.Fill(nonce);

		byte[] plaintextBytes = File.ReadAllBytes(plaintextPath);

		byte[] ciphertext = new byte[plaintextBytes.Length];

		byte[] tag = new byte[AesGcm.TagByteSizes.MaxSize];

		aes.Encrypt(nonce, plaintextBytes, ciphertext, tag);

		FileStream? cipherFile = File.Create(ciphertextPath);
		if (keyType == KeyType.Password) cipherFile.Write(keySalt.salt);
		cipherFile.Write(nonce);
		cipherFile.Write(ciphertext);
		cipherFile.Write(tag);
		cipherFile.Close();

		if (File.Exists(ciphertextPath) == true) {
			if (ciphertextPath.Contains(".zip") || ciphertextPath.Contains(".tar")) {
				if (File.Exists(plaintextPath)) File.Delete(plaintextPath);
			}
		}
	}
}
