using NAudio.CoreAudioApi;
using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;
using System.Reflection;
using FFmpegWapper;
using System.Threading;

namespace RecordTool
{
    public partial class Form1 : Form
    {

        public FFmpegWapperClass fFmpeg = new FFmpegWapperClass();
        Audio audio = null;
        Video video = null;

        int video_high = 0;
        int video_width = 0;

        public string outputFolder = "Output";
        public string audioFileName = "tmp_audio.mp3";
        public string videoFileName = "movie.mp4";
        public string outPutFileName = "Output.mp4";

        public Form1()
        {
            InitializeComponent();

            System.IO.Directory.CreateDirectory(outputFolder);
            outputFolder += "\\" + DateTime.Now.ToString("yyyyMMdd_HHmmss");
            System.IO.Directory.CreateDirectory(outputFolder);

            string outPutPath = outputFolder;

            audio = new Audio(fFmpeg);
            video = new Video(fFmpeg);


            this.AudioDeviceListView.Items.Clear();
            audio.GetActiveRender();

            foreach (MMDevice mDevice in audio.AudioDeviceCollection)
            {
                string name = mDevice.FriendlyName;
                this.AudioDeviceListView.Items.Add(name);

            }

            this.AudioDeviceListView.Items[0].Selected = true;


            audioFileName = outPutPath + "\\" + audioFileName;
            videoFileName = outPutPath + "\\" + videoFileName;
            outPutFileName = outPutPath + "\\" + outPutFileName;


            //ディスプレイの高さ
            this.video_high = System.Windows.Forms.Screen.PrimaryScreen.Bounds.Height;
            //ディスプレイの幅
            this.video_width = System.Windows.Forms.Screen.PrimaryScreen.Bounds.Width;

        }


        private void button_StartAudioRecord_Click(object sender, EventArgs e)
        {
            ListView.SelectedListViewItemCollection selected=this.AudioDeviceListView.SelectedItems;
            string selectedName = selected[0].Text;


            MMDevice mDevice = null;
            foreach (MMDevice mDevice_tmp in audio.AudioDeviceCollection)
            {
                if (mDevice_tmp.FriendlyName == selectedName)
                {
                    mDevice = mDevice_tmp;
                    break;
                }

            }

            audio.SilenceAudioPlay();

            audio.RecordAudio1(this.audioFileName, mDevice);
            audio.RecordAudio2();
            video.StartRecord(this.video_high.ToString(), this.video_width.ToString(), this.videoFileName);


            this.label1.Text = "録画中";
            this.label1.ForeColor = Color.Red;

        }

        private void button_StopAudioRecord_Click(object sender, EventArgs e)
        {

            this.label1.Text = "録画停止中";
            this.label1.ForeColor = Color.White;

            audio.Stop();
            video.StopRecord();

            this.label1.Text = "トランスコード中";
            this.label1.ForeColor = Color.Blue;

            video.Transcord(videoFileName,  audioFileName, outPutFileName);

            this.label1.Text = "トランスコード完了";
            this.label1.ForeColor = Color.White;


            System.Diagnostics.Process.Start("EXPLORER.EXE", outputFolder);

            MessageBox.Show("録画が完了しました");

            this.Close();

        }

        private static string getDirectoryOfAssembly()
         { 
             return System.IO.Path.GetDirectoryName(Assembly.GetExecutingAssembly().CodeBase); 
         }

        private Point mousePoint;
        private void Form1_MouseDown(object sender, MouseEventArgs e)
        {
            if ((e.Button & MouseButtons.Left) == MouseButtons.Left)
            {
                //位置を記憶する
                mousePoint = new Point(e.X, e.Y);
            }
        }


        private void Form1_MouseMove(object sender, MouseEventArgs e)
        {
            if ((e.Button & MouseButtons.Left) == MouseButtons.Left)
            {
                this.Left += e.X - mousePoint.X;
                this.Top += e.Y - mousePoint.Y;
            }
        }

        private void button1_Click(object sender, EventArgs e)
        {

            this.Close();
        }

        private void timer1_Tick(object sender, EventArgs e)
        {
            this.audio.SilenceAudioPlay();

        }

        private void button2_Click(object sender, EventArgs e)
        {
            string outpath = getDirectoryOfAssembly() + "\\" + outputFolder;
            outpath = outpath.Substring(6);

        }

        private void contextMenuStrip1_Opening(object sender, CancelEventArgs e)
        {

        }

        private void Form1_Load(object sender, EventArgs e)
        {

        }

        private void 最小化ToolStripMenuItem_Click(object sender, EventArgs e)
        {
                this.WindowState = FormWindowState.Minimized;
        }
    }
}
