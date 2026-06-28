using FFmpegWapper;
using System;

namespace RecordTool
{
    class Video
    {

        private FFmpegWapperClass ffmpeg;

        public Video(FFmpegWapperClass _ffmpeg)
        {
            this.ffmpeg = _ffmpeg;
        }

        public void StartRecord(string video_high, string video_width, string videoFileName)
        {
            this.ffmpeg.StartCaptureVideo(video_high, video_width, videoFileName);
        }

        public void StopRecord()
        {
            this.ffmpeg.StopCapture();
        }

        public void Transcord(string videoFileName, string audioFileName, string outputFileName)
        {
            this.ffmpeg.Transcord( videoFileName,  audioFileName,  outputFileName);
        }

    }
}
