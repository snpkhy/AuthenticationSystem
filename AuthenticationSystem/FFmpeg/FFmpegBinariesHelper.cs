using FFmpeg.AutoGen;
using System.IO;

namespace AuthenticationSystem.FFmpeg;

public class FFmpegBinariesHelper
{
	private static readonly string? FFmpegPath = Path.Combine(AppDomain.CurrentDomain.BaseDirectory, "Autogen");

	internal static void RegisterFFmpegBinaries()
	{
		ffmpeg.RootPath = FFmpegPath;
	}
}