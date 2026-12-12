using System.Security.Cryptography;

public static class Hash
{
	public static void HashFile(string fileName)
	{
		string plaintextPath = fileName;
		byte[] hash = new byte[256];

		var plaintextBytes = File.ReadAllBytes(fileName);

		using var sha3 = SHA3_256.Create();	
		
		hash = sha3.ComputeHash(plaintextBytes);

		Console.WriteLine(Convert.ToHexString(hash).ToLower());
	}
}
