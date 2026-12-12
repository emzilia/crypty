using System.Security.Cryptography;

public enum KeyType { Password, KeyFile}

public static class ProcessArgs
{
    const string help =
    @"Usage: crypty [operand] [filename]
Encrypts files with AES-GCM encryption using a password or keyfile
Directories are archived with zip or tar before encryption.
  Operands:
    -e,  --encrypt        encrypts filename to filename.enc with a password
    -d,  --decrypt        decrypts filename to filename.dec with a password
    -ek, --encrypt-key    encrypts filename to filename.enc with a keyfile
    -dk, --decrypt-key    decrypts filename to filename.dec with a keyfile
    -h,  --hash           provides the SHA3-256 hash of a file";

    private static int CheckCryptoSupport(string operand)
    {
        if (!AesGcm.IsSupported)
        {
            Console.Error.WriteLine("Error: AES-GCM isn't supported on this platform");
            return 1;
        }

        if (operand == "-h" || operand == "--hash")
        {
            if (!SHA3_256.IsSupported)
            {
                Console.Error.WriteLine("Error: SHA3-256 isn't supported on this platform");
                return 1;
            }
        }

		return 0;
    }

    public static int Run(string[] args)
    {
        if (args.Length != 2)
        {
            Console.WriteLine(help);
            return 1;
        }

        string operand = args[0];
        string fileName = args[1];

		bool isDir = false;

		 if (Directory.Exists(fileName)) {
			 isDir = true;
		 } else if (File.Exists(fileName)) {
			 isDir = false;
		 } else {
			Console.Error.WriteLine("Error: Unable to load file");
			return 1;
		 }

        if (CheckCryptoSupport(operand) != 0) return 1;

        try
        {
            switch (operand)
            {
                case "-ek":
                case "--encrypt-key":
                    Encrypt.Encryption(fileName, KeyType.KeyFile, isDir);
                    break;
                case "-e":
                case "--encrypt":
                    Encrypt.Encryption(fileName, KeyType.Password, isDir);
                    break;
                case "-dk":
                case "--decrypt-key":
                    Decrypt.Decryption(fileName, KeyType.KeyFile);
                    break;
                case "-d":
                case "--decrypt":
                    Decrypt.Decryption(fileName, KeyType.Password);
                    break;
                case "-h":
                case "--hash":
                    Hash.HashFile(fileName);
                    break;
                default:
                    Console.WriteLine(help);
                    break;
            }
			
			return 0;
        }
        catch (AuthenticationTagMismatchException)
        {
            Console.Error.WriteLine("Error: Authentication tag mismatch - Incorrect key / file pair or possible file corruption");
            return 1;
        }
        catch (CryptographicException)
        {
            Console.Error.WriteLine("Error: Encryption failed)");
            return 1;
        }
        catch (UnauthorizedAccessException)
        {
            Console.Error.WriteLine("Error: Insufficient permissions for selected file or current directory key path");
            return 1;
        }
    }
}
