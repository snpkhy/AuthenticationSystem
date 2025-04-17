using System.Collections.Concurrent;
using System.Drawing.Imaging;
using System.Drawing;
using System.IO;
using System.Text;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Threading;
using AuthenticationSystem.FFmpeg;
using FFmpeg.AutoGen;
using Decoder = AuthenticationSystem.FFmpeg.Decoder;
using SkiaSharp;

namespace AuthenticationSystem.ViewModels;

public class MainWindowViewModel : BindableBase
{
	private readonly IRegionManager   _regionManager;
	private ConcurrentQueue<AVPacket> _packets = new ConcurrentQueue<AVPacket>();
	private AVFrame                   _frame;

	public MainWindowViewModel(IRegionManager regionManager)
	{
		_regionManager = regionManager;
		MainWindowLoadedCommand = new DelegateCommand(MainWindowLoaded);
	}

	#region DelegateCommand MainWindowLoadedCommand 

	public DelegateCommand MainWindowLoadedCommand { get; }
	private unsafe void MainWindowLoaded()
	{
		//Dispatcher.CurrentDispatcher.InvokeAsync(() =>
		//{
		//	FFmpegBinariesHelper.RegisterFFmpegBinaries();
		//	DynamicallyLoadedBindings.Initialize();

		//	AVDictionary* options = null;
		//	ffmpeg.av_dict_set(&options, "rtsp_transport", "tcp", 0);

		//	string connectionString = @"video=ACER HD User Facing";

		//	Reader reader = new Reader(connectionString, out AVCodec* codec, options);
		//	Decoder decoder = new Decoder(reader.GetCodecParameters(), codec);

		//	FrameConverter frameConverter = new FrameConverter(decoder.FrameSize, decoder.PixelFormat, decoder.FrameSize, AVPixelFormat.AV_PIX_FMT_BGRA);

		//	Task readTask = Task.Factory.StartNew(() => Read(reader), TaskCreationOptions.LongRunning);
		//	Task decoderTask = Task.Factory.StartNew(() => Decode(decoder, frameConverter), TaskCreationOptions.LongRunning);
		//});

		_regionManager.RequestNavigate("ContentRegion", "LoginView");
	}
	private void Read(Reader reader)
	{
		int packetCount = 0;
		while (packetCount < 10)
		{
			reader.TryReadNextPacket(out AVPacket packet);
			_packets.Enqueue(packet);
			packetCount++;
		}
	}

	private unsafe void Decode(Decoder decoder, FrameConverter frameConverter)
	{
		AVPacket packet;
		int frameNumber = 0;

		while (frameNumber < 10)
		{
			if (_packets.Count > 0)
			{
				_packets.TryDequeue(out packet);
				decoder.TryDecodeNextFrame(out AVFrame frame, packet);
				_frame = frame;
				var convertedFrame = frameConverter.Convert(frame);
				WriteFrame(convertedFrame, frameNumber);
				frameNumber++;
				ffmpeg.av_packet_unref(&packet);
			}
			else
			{
				Thread.Sleep(40);
			}
		}
	}
	private unsafe void WriteFrame(AVFrame convertedFrame, int frameNumber)
	{
		var imageInfo = new SKImageInfo(convertedFrame.width, convertedFrame.height, SKColorType.Bgra8888, SKAlphaType.Opaque);
		using var bitmap = new SKBitmap();
		bitmap.InstallPixels(imageInfo, (IntPtr)convertedFrame.data[0]);
		using var stream = File.Create($"Frames/frame.{frameNumber:D8}.jpg");
		bitmap.Encode(stream, SKEncodedImageFormat.Jpeg, 90);
	}
	#endregion
}
