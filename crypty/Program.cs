public static class Program
{
	static void Main(string[] args)
	{
		int exitCode = ProcessArgs.Run(args);

		Environment.Exit(exitCode);
	}
}
