using System.Text;
using System.Security.Cryptography;

public static class Pbkdf2Key
{
	const int keySize = 32;
	const int saltSize = 16;
	
	public static (byte[], byte[]) Create(byte[]? salt = null)
	{
		if (salt is null) {
			salt = new byte[saltSize];
			using RandomNumberGenerator rng = RandomNumberGenerator.Create();
			rng.GetBytes(salt);
		}
		
		string pwd = "";
		ConsoleKeyInfo enteredKey;

		Console.Write("Enter file password: ");
		while ((enteredKey = Console.ReadKey(true)).Key != ConsoleKey.Enter) {
			if (enteredKey.Key == ConsoleKey.Backspace && pwd.Length > 0) {
				pwd = pwd.Remove(pwd.Length - 1);
				Console.Write("\b \b");
			} else if (enteredKey.Key != ConsoleKey.Backspace) {
				pwd += enteredKey.KeyChar;
				Console.Write("*");
			}
		}
		Console.WriteLine();

		byte[] pwdBytes = Encoding.Unicode.GetBytes(pwd);

		pwd = pwd.Remove(0);

		byte[] key = Rfc2898DeriveBytes.Pbkdf2(pwdBytes, salt, 100000, HashAlgorithmName.SHA3_256, keySize);

		return (key, salt);
	}
}
