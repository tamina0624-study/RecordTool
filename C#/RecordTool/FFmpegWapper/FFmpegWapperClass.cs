using System;
using System.Diagnostics;
using System.Runtime.InteropServices;
using System.Threading.Tasks;

namespace FFmpegWapper
{
 
    public class FFmpegWapperClass
    {
        
        [DllImport("ffmpeg.dll", CallingConvention = CallingConvention.Cdecl)]
        private static extern Int32 SetRecordStopFlg(Int32 value);
        [DllImport("ffmpeg.dll", CallingConvention = CallingConvention.Cdecl)]
        public static extern int secondMain(int argc, IntPtr[] argv);

        [DllImport("ffmpeg.dll", CallingConvention = CallingConvention.Cdecl)]
        public static extern void SetAudioBuffer(IntPtr buf, int size,int index);

        [DllImport("ffmpeg2.dll", CallingConvention = CallingConvention.Cdecl, EntryPoint = "secondMain")]
        public static extern int secondMain2(int argc, IntPtr[] argv);


        int ReacordStopped = 0;

        private static IntPtr StringToByteArray(string s)
        {
            byte[] buf = System.Text.Encoding.GetEncoding("utf-8").GetBytes(s);
            IntPtr p = new IntPtr();
            byte[] b = new byte[buf.Length + 1];

            int i;
            for (i = 0; i < buf.Length; i++)
            {
                b[i] = buf[i];
            }
                 

            b[buf.Length] = 0;
            p = Marshal.AllocCoTaskMem(buf.Length + 1);
            Marshal.Copy(b, 0, p, buf.Length + 1);
            return p;
        }

        private static IntPtr ByteArrayToPointer(byte[] s,int byteSize)
        {
            IntPtr p = new IntPtr();
            byte[] b = new byte[byteSize + 1];
            int i;
            for (i = 0; i < s.Length; i++)
                b[i] = s[i];
            b[byteSize] = 0;
            p = Marshal.AllocCoTaskMem(byteSize + 1);
            Marshal.Copy(b, 0, p, byteSize + 1);
            return p;
        }


        public void SetAudioBufferWapper(byte[] buf, int size,int index)
        {
            IntPtr p = ByteArrayToPointer(buf, size);
            SetAudioBuffer(p, size,index);
        }

        
        public void StartCaptureVideo(string video_high,string video_width,string videoFileNmae)
        {
            //string ffmpeg_args = $"ffmpeg.exe -video_size {video_width}x{video_high} -framerate 30 -f gdigrab -i desktop  -vcodec libx264 -pix_fmt yuv420p  {videoFileNmae} ";
            string ffmpeg_args = $"ffmpeg.exe -video_size {video_width}x{video_high} -framerate 30 -f gdigrab -i desktop -f mp3 -i CSharpMemory -vcodec libx264 -pix_fmt yuv420p -acodec copy -map 0:v:0 -map 1:a:0  {videoFileNmae} ";
            //string ffmpeg_args = $"ffmpeg.exe -video_size {video_width}x{video_high} -framerate 30 -f gdigrab -i desktop -f dshow -i audio= -vcodec libx264 -pix_fmt yuv420p -acodec mp3 -map 0:v:0 -map 1:a:0  {videoFileNmae} ";

            string[] args = ffmpeg_args.Split(new char[]{' '},StringSplitOptions.RemoveEmptyEntries);
            IntPtr[] argv = new IntPtr[args.Length];

            int i = 0;

            foreach (string s in args)
            {

                argv[i] = StringToByteArray(s);
                i++;
            }


            Task task = Task.Run(() =>
            {
                int b = secondMain(argv.Length, argv);
                ReacordStopped = 1;
            });

        }

        public void StopCapture()
        {
            SetRecordStopFlg(1);
        }

        async public void Transcord(string videoFileName, string audioFileName,string outputFileName)
        {
            
            string ffmpeg_args = $"ffmpeg.exe  -i {videoFileName} -i {audioFileName} -c:v copy -c:a copy -map 0:v:0 -map 1:a:0 {outputFileName}";

            string[] args = ffmpeg_args.Split(new char[] { ' ' }, StringSplitOptions.RemoveEmptyEntries);
            IntPtr[] argv = new IntPtr[args.Length];

            int i = 0;

            foreach (string s in args)
            {

                argv[i] = StringToByteArray(s);
                i++;
            }

            while (ReacordStopped==0)
            {
                await Task.Delay(1000);
            }

            int b = secondMain(argv.Length, argv);

        }

    }
}
