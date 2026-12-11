using System.Formats.Tar;
using System.IO.Compression;
using System.Security.Cryptography;
using System.Runtime.InteropServices;

public static class Decrypt
{
	const int MaxTagAndNonceSize = 28;
	const int keySize = 32;
	const int saltSize = 16;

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

	public static void DecryptKey(string fileName)
	{
		string decryptPath = Path.Combine(Directory.GetCurrentDirectory(), fileName.Replace(".enc", ".dec"));

		string filePath = Path.Combine(Directory.GetCurrentDirectory(), fileName);

		byte[] ciphertext = File.ReadAllBytes(filePath);

		byte[] key = new byte[keySize];

		try {
			string keyPath = Path.Combine(Directory.GetCurrentDirectory(), "key");
			key = File.ReadAllBytes(keyPath);
		} catch {
			Console.Error.WriteLine("Error: No key found - ensure the key is located in the same directory");
			Environment.Exit(1);
		}

		byte[] nonce = new byte[AesGcm.NonceByteSizes.MaxSize];
		Array.Copy(ciphertext, 0, nonce, 0, AesGcm.NonceByteSizes.MaxSize);

		byte[] tag = new byte[AesGcm.TagByteSizes.MaxSize];
		Array.Copy(ciphertext, ciphertext.Length - AesGcm.TagByteSizes.MaxSize, tag, 0, AesGcm.TagByteSizes.MaxSize);

		byte[] cipher = new byte[ciphertext.Length - MaxTagAndNonceSize];
		Array.Copy(ciphertext, AesGcm.NonceByteSizes.MaxSize, cipher, 0, cipher.Length);

		using var aes = new AesGcm(key, AesGcm.TagByteSizes.MaxSize);

		byte[] plaintextBytes = new byte[ciphertext.Length - MaxTagAndNonceSize];

		aes.Decrypt(nonce, cipher, tag, plaintextBytes);

		File.WriteAllBytes(decryptPath, plaintextBytes);

		fileName = fileName.Replace (".enc", ".dec");

		ExtractArchive(fileName);
	}

	public static void DecryptPass(string fileName)
	{
		string decryptPath = Path.Combine(Directory.GetCurrentDirectory(), fileName.Replace(".enc", ".dec"));

		string filePath = Path.Combine(Directory.GetCurrentDirectory(), fileName);

		byte[] ciphertext = File.ReadAllBytes(filePath);

		byte[] salt = new byte[saltSize];
		Array.Copy(ciphertext, 0, salt, 0, saltSize);

		(byte[] key, byte[] salt) kdf = Pbkdf2Key.Create(salt);

		byte[] nonce = new byte[AesGcm.NonceByteSizes.MaxSize];
		Array.Copy(ciphertext, saltSize, nonce, 0, AesGcm.NonceByteSizes.MaxSize);

		byte[] tag = new byte[AesGcm.TagByteSizes.MaxSize];
		Array.Copy(ciphertext, ciphertext.Length - AesGcm.TagByteSizes.MaxSize, tag, 0, AesGcm.TagByteSizes.MaxSize);

		byte[] cipher = new byte[ciphertext.Length - MaxTagAndNonceSize - saltSize];
		Array.Copy(ciphertext, AesGcm.NonceByteSizes.MaxSize + saltSize, cipher, 0, cipher.Length);

		using var aes = new AesGcm(kdf.key, AesGcm.TagByteSizes.MaxSize);

		byte[] plaintextBytes = new byte[ciphertext.Length - MaxTagAndNonceSize - saltSize];

		aes.Decrypt(nonce, cipher, tag, plaintextBytes);

		File.WriteAllBytes(decryptPath, plaintextBytes);

		fileName = fileName.Replace (".enc", ".dec");

		ExtractArchive(fileName);
	}
}
