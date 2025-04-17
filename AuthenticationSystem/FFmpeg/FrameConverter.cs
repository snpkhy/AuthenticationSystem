using FFmpeg.AutoGen;
using System.Drawing;
using System.Runtime.InteropServices;

namespace AuthenticationSystem.FFmpeg;

public sealed unsafe class FrameConverter : IDisposable
{
	private readonly IntPtr         _convertedFrameBuffer;
	private readonly Size           _destinationSize;
	private          byte_ptrArray4 _dstData;
	private readonly int_array4     _dstLinesize;
	private          SwsContext*    _pSwsContext;

	public FrameConverter(Size sourceSize, AVPixelFormat sourcePixelFormat, Size destinationSize,
		AVPixelFormat destinationPixelFormat)
	{
		_destinationSize = destinationSize;

		_pSwsContext = ffmpeg.sws_getContext(sourceSize.Width, sourceSize.Height, sourcePixelFormat,
			destinationSize.Width, destinationSize.Height, destinationPixelFormat, ffmpeg.SWS_BILINEAR, null, null, null);

		var convertedFrameBufferSize = ffmpeg.av_image_get_buffer_size(destinationPixelFormat, destinationSize.Width,
			destinationSize.Height, 1);

		_convertedFrameBuffer = Marshal.AllocHGlobal(convertedFrameBufferSize);

		_dstData = new byte_ptrArray4();
		_dstLinesize = new int_array4();

		ffmpeg.av_image_fill_arrays(ref _dstData, ref _dstLinesize, (byte*)_convertedFrameBuffer, destinationPixelFormat,
			destinationSize.Width, destinationSize.Height, 1);
	}
	public void Dispose()
	{
		Marshal.FreeHGlobal(_convertedFrameBuffer);
		ffmpeg.sws_freeContext(_pSwsContext);
	}
	public AVFrame Convert(AVFrame sourceFrame)
	{
		ffmpeg.sws_scale(_pSwsContext, sourceFrame.data, sourceFrame.linesize, 0, sourceFrame.height, _dstData,
			_dstLinesize);

		var data = new byte_ptrArray8();
		data.UpdateFrom(_dstData);
		var linesize = new int_array8();
		linesize.UpdateFrom(_dstLinesize);

		return new AVFrame
		{
			data = data,
			linesize = linesize,
			width = _destinationSize.Width,
			height = _destinationSize.Height,
		};
	}
}