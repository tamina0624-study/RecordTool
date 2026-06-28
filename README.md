# RecordTool

デスクトップ画面とシステム音声を同時に録画・録音し、MP4ファイルとして保存するWindows向けスクリーンレコーダーです。

## 機能

- デスクトップ画面のキャプチャ（フレームレート 30fps、H.264エンコード）
- システム音声のループバック録音（WASAPIを使用）
- 録音デバイスの選択
- 映像と音声を自動でトランスコード・合成し、MP4として出力
- 録画完了後、出力フォルダを自動で開く

## アーキテクチャ

```
RecordTool.sln
├── RecordTool/          # メインアプリ（WinForms, .NET Framework 4.8）
│   ├── Form1.cs         # UIとイベント処理
│   ├── logic/
│   │   ├── Audio.cs     # NAudioによる音声録音
│   │   └── Video.cs     # 映像録画（FFmpegWapperのラッパー）
│   └── FFmpegWapperClass.cs  # ffmpeg.dll のP/Invokeラッパー
└── FFmpegWapper/        # ネイティブDLL連携ライブラリ（.NET Standard 2.0）
    └── FFmpegWapperClass.cs  # ffmpeg.dll / ffmpeg2.dll のP/Invoke定義
```

## 使用技術

| 技術 | 用途 |
|------|------|
| C# / .NET Framework 4.8 | メインアプリケーション |
| Windows Forms | UI |
| NAudio 2.0 | WASAPIループバックによる音声キャプチャ |
| NAudio.Lame 2.0 | MP3エンコード |
| FFmpeg (カスタムDLL) | 画面キャプチャ（gdigrab）・トランスコード |

## 出力ファイル

録画を停止すると、実行ファイルと同階層の `Output/yyyyMMdd_HHmmss/` フォルダに以下が生成されます。

| ファイル | 内容 |
|----------|------|
| `tmp_audio.mp3` | 一時音声ファイル |
| `movie.mp4` | 一時映像ファイル（音声なし） |
| `Output.mp4` | 最終出力（映像＋音声合成済み） |

## ビルド要件

- Visual Studio 2019 以降
- .NET Framework 4.8 SDK
- `ffmpeg.dll` / `ffmpeg2.dll`（カスタムビルド版。`FFmpeg/` フォルダに配置）
- FFmpegの各種DLL（`avcodec-58.dll` 等。同じく `FFmpeg/` フォルダに配置）

## ビルド手順

1. `C#/RecordTool/RecordTool.sln` を Visual Studio で開く
2. NuGetパッケージを復元（`ソリューションを右クリック` → `NuGetパッケージの復元`）
3. ビルド構成を `Release | x86` に設定してビルド

## 使い方

1. アプリを起動する
2. 録音デバイス一覧から使用するオーディオデバイスを選択する
3. 「録画開始」ボタンをクリックする
4. 録画したい操作を行う
5. 「録画停止」ボタンをクリックする
6. トランスコード完了後、出力フォルダが自動で開く

## 画面イメージ

### 起動直後

![起動直後](画面イメージ1.png)

左側のリストに接続中のオーディオデバイスが表示されます。デバイスを選択して「StartRecord」ボタンを押すと録画が始まります。

### 録画中

![録画中](画面イメージ2.png)

録画中はステータスが赤字で表示されます。「StopRecord」ボタンを押すと録画を停止し、自動でトランスコードが実行されます。

### 出力フォルダ（録画完了後）

![出力フォルダ](画面イメージ3.png)

録画完了後、`Output/yyyyMMdd_HHmmss/` フォルダが自動で開きます。`Output.mp4` が映像と音声を合成した最終ファイルです。
