using System;
using System.Diagnostics;
using System.Runtime.InteropServices;
using System.Threading.Tasks;

namespace FFmpegWapper
{

    unsafe public class FFmpegWapperClass
    {

        public Process process = new Process();
        public IntPtr stopflg;

        [DllImport("ffmpeg.dll", CallingConvention = CallingConvention.Cdecl)]
        private static extern Int32 SetRecordStopFlg(Int32 value);
        [DllImport("ffmpeg.dll", CallingConvention = CallingConvention.Cdecl)]
        public static extern int secondMain(int argc, IntPtr[] argv);
        [DllImport("ffmpeg.dll", CallingConvention = CallingConvention.Cdecl)]
        private static extern int SetFlg(int a);

        private static IntPtr StringToByteArray(string s)
        {
            IntPtr p = new IntPtr();
            byte[] b = new byte[s.Length + 1];
            int i;
            for (i = 0; i < s.Length; i++)
                b[i] = (byte)s.ToCharArray()[i];
            b[s.Length] = 0;
            p = Marshal.AllocCoTaskMem(s.Length + 1);
            Marshal.Copy(b, 0, p, s.Length + 1);
            return p;
        }


        public void StartCaptureVideo(string[] args)
        {

            int argc = args.Length;
            IntPtr[] argv = new IntPtr[argc];

            int i = 0;
            foreach (string s in args)
            {
                argv[i] = StringToByteArray(s);
                i++;
            }
            argv[0] = StringToByteArray("FFmpeg\\ffmpeg.exe");

            Task task = Task.Run(() =>
            {
                try
                {
                    int b = secondMain(argc, argv);
                }
                catch (Exception ex)
                {
                    ex.ToString();
                }
            });

        }


        public void StopCapture()
        {
            SetFlg(1);
        }

        public void Combain_Video_Audio(string videoFile,string audioFile,string outputFile)
        {
            string args = $" -i {videoFile} -i {audioFile} -c:v copy -c:a copy -map 0:v:0 -map 1:a:0 {outputFile}";

            Process process_trc = new Process();
            process_trc.StartInfo.FileName = "FFmpeg\\ffmpeg.exe";
            process_trc.StartInfo.Arguments = args;

            process_trc.StartInfo.CreateNoWindow = true;
            process_trc.StartInfo.WindowStyle = ProcessWindowStyle.Hidden;
            process_trc.StartInfo.RedirectStandardInput = true;
            process_trc.StartInfo.UseShellExecute = false;

            process_trc.Start();

            process_trc.WaitForExit();

        }


        [DllImport("ffmpeg.dll", CallingConvention = CallingConvention.Cdecl)]
        private static extern IntPtr GetAddress();
        [DllImport("ffmpeg.dll", CallingConvention = CallingConvention.Cdecl)]
        private static extern int GetFlg();
        public string GetAddress_exe()
        {
            IntPtr ptr1 = GetAddress();
            SetFlg(0);
            int a_befor = GetFlg();
            SetFlg(1);
            int a_after = GetFlg();

            string Address = ptr1.ToString() + "\n\r" + a_befor.ToString() + "\n\r" + a_after.ToString();
            return Address;
        }

    }
}
