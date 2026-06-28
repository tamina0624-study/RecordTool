import tkinter as tk
from tkinter import messagebox
import subprocess
import threading
import os
import datetime
import shutil

try:
    import soundcard as sc
    import soundfile as sf
    import numpy as np
    HAS_AUDIO = True
except ImportError:
    HAS_AUDIO = False


def find_ffmpeg():
    # imageio-ffmpeg 経由のバイナリを優先
    try:
        import imageio_ffmpeg
        return imageio_ffmpeg.get_ffmpeg_exe()
    except ImportError:
        pass

    # PATHから探す
    ffmpeg = shutil.which("ffmpeg")
    if ffmpeg:
        return ffmpeg

    # スクリプト横の ffmpeg.exe
    local = os.path.join(os.path.dirname(os.path.abspath(__file__)), "ffmpeg.exe")
    if os.path.exists(local):
        return local

    return None


class RecordTool:
    SAMPLE_RATE = 48000

    def __init__(self, root):
        self.root = root
        self.ffmpeg = find_ffmpeg()
        if not self.ffmpeg:
            messagebox.showerror(
                "FFmpeg が見つかりません",
                "ffmpeg.exe が見つかりませんでした。\n\n"
                "以下のいずれかを行ってください:\n"
                "1. FFmpegをインストールしてPATHに追加する\n"
                "   https://ffmpeg.org/download.html\n"
                "2. ffmpeg.exe をこのスクリプトと同じフォルダに配置する"
            )
            root.destroy()
            return

        os.makedirs("Output", exist_ok=True)
        ts = datetime.datetime.now().strftime("%Y%m%d_%H%M%S")
        self.out_dir = os.path.join("Output", ts)
        os.makedirs(self.out_dir, exist_ok=True)

        self.audio_file = os.path.join(self.out_dir, "tmp_audio.wav")
        self.video_file = os.path.join(self.out_dir, "movie.mp4")
        self.final_file = os.path.join(self.out_dir, "Output.mp4")

        self.recording = False
        self.ffmpeg_proc = None
        self.audio_thread = None
        self.audio_stop = threading.Event()
        self.audio_frames = []
        self.audio_devices = []
        self._drag_x = self._drag_y = 0

        self.screen_w = root.winfo_screenwidth()
        self.screen_h = root.winfo_screenheight()

        self._build_ui()
        self._load_audio_devices()

    def _build_ui(self):
        self.root.title("DeskTop Recorder")
        self.root.configure(bg="#404040")
        self.root.geometry("620x450")
        self.root.overrideredirect(True)
        self.root.resizable(False, False)

        tk.Label(
            self.root, text="DeskTop Recorder", bg="#404040", fg="teal",
            font=("MS UI Gothic", 16, "bold italic")
        ).place(x=13, y=13)

        self.listbox = tk.Listbox(
            self.root, bg="gray", fg="navy",
            font=("MS UI Gothic", 14), selectmode=tk.SINGLE
        )
        self.listbox.place(x=13, y=60, width=194, height=300)
        sb = tk.Scrollbar(self.root, command=self.listbox.yview)
        sb.place(x=207, y=60, height=300)
        self.listbox.config(yscrollcommand=sb.set)

        tk.Button(
            self.root, text="StartRecord", bg="#800000", fg="white",
            font=("MS UI Gothic", 14, "bold"), relief="flat",
            command=self.start_recording
        ).place(x=232, y=60, width=207, height=45)

        tk.Button(
            self.root, text="StopRecord", bg="#808000", fg="white",
            font=("MS UI Gothic", 14, "bold"), relief="flat",
            command=self.stop_recording
        ).place(x=232, y=134, width=207, height=38)

        self.lbl_status = tk.Label(
            self.root, text="録画開始　待ち",
            bg="#404040", fg="white", font=("MS UI Gothic", 16)
        )
        self.lbl_status.place(x=227, y=198)

        tk.Button(
            self.root, text="Exit", bg="navy", fg="white",
            font=("MS UI Gothic", 14, "bold"), relief="flat",
            command=self.root.destroy
        ).place(x=232, y=389, width=207, height=38)

        ctx_menu = tk.Menu(self.root, tearoff=0)
        ctx_menu.add_command(label="最小化", command=self.root.iconify)
        self.root.bind("<Button-3>", lambda e: ctx_menu.tk_popup(e.x_root, e.y_root))
        self.root.bind("<ButtonPress-1>", self._on_press)
        self.root.bind("<B1-Motion>", self._on_drag)

    def _on_press(self, e):
        self._drag_x = e.x
        self._drag_y = e.y

    def _on_drag(self, e):
        x = self.root.winfo_x() + e.x - self._drag_x
        y = self.root.winfo_y() + e.y - self._drag_y
        self.root.geometry(f"+{x}+{y}")

    def _load_audio_devices(self):
        self.listbox.delete(0, tk.END)
        self.audio_devices.clear()

        if HAS_AUDIO:
            try:
                for sp in sc.all_speakers():
                    self.listbox.insert(tk.END, sp.name)
                    self.audio_devices.append(sp)
            except Exception as e:
                self.listbox.insert(tk.END, f"Error: {e}")
        else:
            self.listbox.insert(
                tk.END,
                "soundcard / soundfile / numpy が未インストールです"
            )

        if self.listbox.size() > 0:
            self.listbox.selection_set(0)

    def _set_status(self, text, color="white"):
        self.root.after(0, lambda: self.lbl_status.config(text=text, fg=color))

    def start_recording(self):
        if self.recording:
            return

        sel = self.listbox.curselection()
        if not sel:
            messagebox.showwarning("警告", "音声デバイスを選択してください")
            return

        self.recording = True
        self.lbl_status.config(text="録画中", fg="red")

        device = self.audio_devices[sel[0]] if HAS_AUDIO and self.audio_devices else None
        self.audio_frames.clear()
        self.audio_stop.clear()

        if device:
            self.audio_thread = threading.Thread(
                target=self._capture_audio, args=(device,), daemon=True
            )
            self.audio_thread.start()

        cmd = [
            self.ffmpeg, "-y",
            "-video_size", f"{self.screen_w}x{self.screen_h}",
            "-framerate", "30",
            "-f", "gdigrab", "-i", "desktop",
            "-vcodec", "libx264", "-pix_fmt", "yuv420p",
            self.video_file,
        ]
        self.ffmpeg_proc = subprocess.Popen(
            cmd,
            stdin=subprocess.PIPE,
            stdout=subprocess.DEVNULL,
            stderr=subprocess.DEVNULL,
        )

    def _capture_audio(self, device):
        log_path = os.path.join(self.out_dir, "audio_error.log")
        try:
            # ループバックマイクをスピーカー名で検索
            all_loopbacks = sc.all_microphones(include_loopback=True)
            mic = next(
                (m for m in all_loopbacks if device.name in m.name),
                None
            )
            if mic is None:
                # フォールバック: デバイス名で直接取得
                mic = sc.get_microphone(id=str(device.name), include_loopback=True)

            with mic.recorder(samplerate=self.SAMPLE_RATE, channels=2) as rec:
                while not self.audio_stop.is_set():
                    self.audio_frames.append(rec.record(numframes=1024))
        except Exception as e:
            import traceback
            with open(log_path, "w", encoding="utf-8") as f:
                f.write(f"Audio capture error: {e}\n")
                f.write(traceback.format_exc())

    def stop_recording(self):
        if not self.recording:
            return
        self.recording = False
        self.lbl_status.config(text="録画停止中", fg="white")
        threading.Thread(target=self._finalize, daemon=True).start()

    def _finalize(self):
        # Stop audio capture and wait for thread to finish
        self.audio_stop.set()
        if self.audio_thread:
            self.audio_thread.join(timeout=5)

        # Stop FFmpeg video capture
        if self.ffmpeg_proc and self.ffmpeg_proc.poll() is None:
            try:
                self.ffmpeg_proc.stdin.write(b"q")
                self.ffmpeg_proc.stdin.flush()
            except Exception:
                pass
            try:
                self.ffmpeg_proc.wait(timeout=15)
            except subprocess.TimeoutExpired:
                self.ffmpeg_proc.kill()

        # Save captured audio to WAV (スレッド終了後に安全に参照)
        if self.audio_frames and HAS_AUDIO:
            audio_data = np.concatenate(self.audio_frames, axis=0)
            # クリッピング防止: 1.0 を超える場合は正規化
            max_amp = float(np.abs(audio_data).max())
            if max_amp > 1.0:
                audio_data = audio_data / max_amp * 0.95
            sf.write(self.audio_file, audio_data, self.SAMPLE_RATE)

        # Merge video + audio
        self._set_status("トランスコード中", "blue")
        self._merge()
        self._set_status("トランスコード完了", "white")

        self.root.after(0, self._complete)

    def _merge(self):
        has_audio = os.path.exists(self.audio_file)
        cmd = [self.ffmpeg, "-y", "-i", self.video_file]
        if has_audio:
            cmd += [
                "-i", self.audio_file,
                "-c:v", "copy", "-c:a", "aac", "-b:a", "192k",
                "-map", "0:v:0", "-map", "1:a:0",
                "-shortest",
            ]
        else:
            cmd += ["-c", "copy"]
        cmd.append(self.final_file)

        result = subprocess.run(cmd, capture_output=True)
        if result.returncode != 0:
            log_path = os.path.join(self.out_dir, "merge_error.log")
            with open(log_path, "w", encoding="utf-8", errors="replace") as f:
                f.write(result.stderr.decode("utf-8", errors="replace"))

    def _complete(self):
        os.startfile(os.path.abspath(self.out_dir))
        messagebox.showinfo("完了", "録画が完了しました")
        self.root.destroy()


def main():
    root = tk.Tk()
    RecordTool(root)
    root.mainloop()


if __name__ == "__main__":
    main()
