using FFmpegWapper;
using NAudio.CoreAudioApi;
using NAudio.Lame;
using NAudio.Wave;
using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Text;
using System.Threading;
using System.Threading.Tasks;

namespace RecordTool
{
    class Audio
    {

        public MMDeviceCollection AudioDeviceCollection;
        private string _FileName;
        private WasapiLoopbackCapture _WaveIn;
        private Stream _Stream;
        private WaveFileWriter _WaveFileWriter;
        private LameMP3FileWriter _mp3FileWriter;
        private WaveOut waveOut;
        public int index=0;

        FFmpegWapperClass ffmpeg;

        public Audio(FFmpegWapperClass _ffmpeg)
        {
            this.ffmpeg = _ffmpeg;
        }

        public void GetActiveRender()
        {
            this.AudioDeviceCollection = new MMDeviceEnumerator().EnumerateAudioEndPoints(DataFlow.Render, DeviceState.Active);

            AudioFileReader reader = new AudioFileReader("Silence_audio.mp3");

            waveOut = new WaveOut();
            waveOut.Init(reader);

        }


        public void RecordAudio1(string fileName, MMDevice device)
        {

            if (device == null)
                throw new ArgumentNullException(nameof(device));


            this._FileName = fileName;

            this._WaveIn = new WasapiLoopbackCapture(device);
            this._WaveIn.DataAvailable += this.WaveInOnDataAvailable;
            this._WaveIn.RecordingStopped += this.WaveInOnRecordingStopped;

            this._Stream = new FileStream(fileName, FileMode.Create, FileAccess.ReadWrite, FileShare.ReadWrite);
            NAudio.Lame.LameConfig conf = new NAudio.Lame.LameConfig();
            this._mp3FileWriter = new NAudio.Lame.LameMP3FileWriter(this._Stream, this._WaveIn.WaveFormat, 128);
        }

        public void RecordAudio2()
        {
            this.IsRecording = true;
            this._WaveIn.StartRecording();
        }


        public bool IsRecording
        {
            get;
            private set;
        }



        public void Stop()
        {
            try
            {
                this.IsRecording = false;
                this._WaveIn.StopRecording();
                this._Stream.Close();
            }
            catch (Exception ex)
            {

            }

        }



        private void WaveInOnRecordingStopped(object sender, StoppedEventArgs e)
        {

            if (this._WaveFileWriter != null)
            {
                this._WaveFileWriter.Close();
                this._WaveFileWriter = null;
            }

            if (this._Stream != null)
            {
                this._Stream.Close();
                this._Stream = null;
            }

            this.Dispose();

        }


        int byteMax = 1000;
        int readStreamoffSet = 0;

        private void WaveInOnDataAvailable(object sender, WaveInEventArgs e)
        {
            this._mp3FileWriter.Write(e.Buffer, 0, e.BytesRecorded);
            int readByte = 0;
            byte[] byteAry = null;

            this._mp3FileWriter.GetWriteByte(out byteAry, out readByte);

            List<byte> byte_buf = new List<byte>();

            for (int i = 0; i < readByte; byte_buf.Add(byteAry[i++])) ;



            if (readByte > 0)
            {
                this.ffmpeg.SetAudioBufferWapper(byte_buf.ToArray(), readByte, index);
                index++;
            }

        }

        public void SilenceAudioPlay()
        {
            waveOut.Play();
        }

        public void Dispose()
        {

            this._WaveIn.DataAvailable -= this.WaveInOnDataAvailable;
            this._WaveIn.RecordingStopped -= this.WaveInOnRecordingStopped;


            this._WaveIn?.Dispose();
            this._WaveFileWriter?.Dispose();
            this._Stream?.Dispose();

        }

    }

}
