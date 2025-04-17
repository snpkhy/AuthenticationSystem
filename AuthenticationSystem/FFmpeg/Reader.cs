using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using FFmpeg.AutoGen;

namespace AuthenticationSystem.FFmpeg;

public sealed unsafe class Reader : IDisposable
{
	private readonly AVFormatContext* _pFormatContext;
	private AVPacket*                 _pPacket;
	private readonly int              _streamIndex;

	public Reader(string connectionString, out AVCodec* codec, AVDictionary* options)
	{
		AVCodec* pCodec = null;
		ffmpeg.avdevice_register_all();
		AVInputFormat* inputFormat = ffmpeg.av_find_input_format("dshow");
		if (inputFormat == null)
		{
			throw new ApplicationException("Could not find input format");
			return;
		}

		_pFormatContext = ffmpeg.avformat_alloc_context();

		var pFormatContext = _pFormatContext;
		ffmpeg.avformat_open_input(&pFormatContext, connectionString, inputFormat, &options).ThrowExceptionIfError();
		ffmpeg.avformat_find_stream_info(_pFormatContext, null).ThrowExceptionIfError();

		_streamIndex = ffmpeg.av_find_best_stream(_pFormatContext, AVMediaType.AVMEDIA_TYPE_VIDEO, -1, -1, &pCodec, 0);
		codec = pCodec;
		_pPacket = ffmpeg.av_packet_alloc();
	}
	public bool TryReadNextPacket(out AVPacket packet)
	{
		int error;
		do
		{
			ffmpeg.av_packet_unref(_pPacket);
			error = ffmpeg.av_read_frame(_pFormatContext, _pPacket);

			if (error == ffmpeg.AVERROR_EOF)
			{
				packet = new AVPacket();
				return false;
			}

			error.ThrowExceptionIfError();
		} while (_pPacket->stream_index != _streamIndex);

		var clonnedPacket = ffmpeg.av_packet_clone(_pPacket);
		packet = *clonnedPacket;

		return true;
	}
	public void Dispose()
	{
		var pPacket = _pPacket;
		ffmpeg.av_packet_free(&pPacket);

		var pFormatContext = _pFormatContext;
		ffmpeg.avformat_close_input(&pFormatContext);
	}
	public AVCodecParameters* GetCodecParameters()
	{
		return _pFormatContext->streams[_streamIndex]->codecpar;
	}
}