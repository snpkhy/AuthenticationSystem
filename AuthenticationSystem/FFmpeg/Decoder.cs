using System;
using System.Collections.Generic;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using ControlzEx.Standard;
using FFmpeg.AutoGen;

namespace AuthenticationSystem.FFmpeg;

public unsafe class Decoder
{
	private readonly AVCodecContext* _pCodecContext;
	private AVFrame*                 _pFrame;
	private AVFrame*                 _receivedFrame;

	public string CodecName          { get; set; }
	public Size FrameSize            { get; set; }
	public AVPixelFormat PixelFormat { get; set; }

	public Decoder(AVCodecParameters* parameters, AVCodec* codec)
	{
		AVCodec* _codec = codec;

		_pCodecContext = ffmpeg.avcodec_alloc_context3(_codec);

		ffmpeg.avcodec_parameters_to_context(_pCodecContext, parameters).ThrowExceptionIfError();
		ffmpeg.avcodec_open2(_pCodecContext, _codec, null).ThrowExceptionIfError();

		CodecName = ffmpeg.avcodec_get_name(_codec->id);
		FrameSize = new Size(_pCodecContext->width, _pCodecContext->height);
		PixelFormat = _pCodecContext->pix_fmt;

		_pFrame = ffmpeg.av_frame_alloc();
		_receivedFrame = ffmpeg.av_frame_alloc();
	}
	public bool TryDecodeNextFrame(out AVFrame frame, AVPacket packet)
	{
		int error;
		do
		{
			ffmpeg.avcodec_send_packet(_pCodecContext, &packet).ThrowExceptionIfError();
			error = ffmpeg.avcodec_receive_frame(_pCodecContext, _pFrame);
		} while (error == ffmpeg.AVERROR(ffmpeg.EAGAIN));

		error.ThrowExceptionIfError();
		
		frame = *_pFrame;
		return true;
	}
}