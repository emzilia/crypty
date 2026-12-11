using System.Formats.Tar;
using System.IO.Compression;
using System.Security.Cryptography;
using System.Runtime.InteropServices;

public static class Decrypt
{
	const int MaxTagAndNonceSize = 28;
	const int KeySize = 32;
	const int SaltSize = 16;

	private static void ExtractArchive(string fileName)
	{
		if (fileName.Contains(".zip") || fileName.Contains(".tar")) {
			if (RuntimeInformation.IsOSPlatform(OSPlatform.Windows))
			{
				ZipFile.ExtractToDirectory(fileName, fileName.Replace(".zip", ""), true);
			} else {
				string newDir = fileName.Replace(".tar", "");
				Directory.CreateDirectory(newDir);
				TarFile.ExtractToDirectory(fileName, Path.Combine(Directory.GetCurrentDirectory(), newDir), true);
			}
			if (File.Exists(fileName)) File.Delete(fileName);
		}
	}

	public static void Decryption(string fileName, KeyType keyType)
	{
		byte[] salt = new byte[SaltSize];
		(byte[] key, byte[] salt) keySalt;
		
		string decryptPath = Path.Combine(Directory.GetCurrentDirectory(), fileName.Replace(".enc", ".dec"));

		string filePath = Path.Combine(Directory.GetCurrentDirectory(), fileName);

		byte[] ciphertext = File.ReadAllBytes(filePath);

		if (keyType == KeyType.KeyFile) {
			try {
				string keyPath = Path.Combine(Directory.GetCurrentDirectory(), "key");
				keySalt.key = File.ReadAllBytes(keyPath);
			} catch {
				Console.Error.WriteLine("Error: No key found - ensure the key is located in the same directory");
				Environment.Exit(1);
				return;
			}
		} else {
			Array.Copy(ciphertext, 0, salt, 0, SaltSize);
			keySalt = Pbkdf2Key.Create(salt);
		}

		byte[] nonce = new byte[AesGcm.NonceByteSizes.MaxSize];
		Array.Copy(ciphertext, SaltSize, nonce, 0, AesGcm.NonceByteSizes.MaxSize);

		byte[] tag = new byte[AesGcm.TagByteSizes.MaxSize];
		Array.Copy(ciphertext, ciphertext.Length - AesGcm.TagByteSizes.MaxSize, tag, 0, AesGcm.TagByteSizes.MaxSize);

		byte[] cipher = new byte[ciphertext.Length - MaxTagAndNonceSize - SaltSize];
		Array.Copy(ciphertext, AesGcm.NonceByteSizes.MaxSize + SaltSize, cipher, 0, cipher.Length);

		using var aes = new AesGcm(keySalt.key, AesGcm.TagByteSizes.MaxSize);

		if (keyType == KeyType.KeyFile) {
			byte[] plaintextBytes = new byte[ciphertext.Length - MaxTagAndNonceSize];
			aes.Decrypt(nonce, cipher, tag, plaintextBytes);
			File.WriteAllBytes(decryptPath, plaintextBytes);
		} else {
			byte[] plaintextBytes = new byte[ciphertext.Length - MaxTagAndNonceSize - SaltSize];
			aes.Decrypt(nonce, cipher, tag, plaintextBytes);
			File.WriteAllBytes(decryptPath, plaintextBytes);
		}

		fileName = fileName.Replace (".enc", ".dec");

		ExtractArchive(fileName);
	}
}
