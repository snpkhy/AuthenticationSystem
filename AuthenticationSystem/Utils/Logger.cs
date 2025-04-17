using System.IO;

namespace AuthenticationSystem.Utils;

public static class Logger
{
	public static void LogInfo(string message)
	{
		var loggerDirectory = Path.Combine(AppDomain.CurrentDomain.BaseDirectory, @"Logger");

		if (!Directory.Exists(loggerDirectory))
		{
			Directory.CreateDirectory(loggerDirectory);
		}

		var loggerFilePath = Path.Combine(loggerDirectory, "logs.txt");

		using (StreamWriter writer = new StreamWriter(File.Open(loggerFilePath, FileMode.Append)))
		{
			writer.WriteLine($"{DateTime.Now}: {message}");
		}
	}
}