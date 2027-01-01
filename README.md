# Fake Blue Screen（假蓝屏演示程序）

![.NET](https://img.shields.io/badge/.NET-8.0-512BD4?logo=dotnet&logoColor=white)
![Platform](https://img.shields.io/badge/Platform-Windows%2010%20%7C%2011-0078D4?logo=windows&logoColor=white)

[中文说明](#中文) · [English](#english)

---

## 中文

一个用 C# WinForms 编写的全屏蓝屏效果模拟器。界面与真实蓝屏风格接近，适合节目效果、教学演示或整蛊娱乐——**纯界面模拟，不会导致系统崩溃、死机或真实重启**，也不会修改任何系统文件。

### 功能亮点

- **逼真的全屏画面**：自动隐藏鼠标光标、拦截常见按键误触，模拟进度百分比定时推进。
- **4 种屏幕配色**：经典蓝屏、青蓝、紫色、红色一键切换。
- **4 种文案风格**：标准正式、搞笑幽默、倒序颠倒、诡异惊悚随心切换。
- **6 种停止代码（Stop Code）**：内置常见错误代码与关联驱动名随机轮换。
- **表情与重启**：支持哭脸 / 笑脸切换，以及模拟“正在重启”过渡画面。
- **智能二维码**：本机存在可选位图时嵌入使用；没有时自动用 QRCoder 实时生成二维码，开箱即用。

### 直接下载运行（无需编译）

前往 [Releases](https://github.com/maoxian3824/FakeBlueScreen/releases/latest) 下载最新版压缩包：

1. 下载 `FakeBlueScreen-v1.0.0-win-x64-selfcontained.zip`（Windows x64 **自包含单文件版**）。
2. 解压后直接双击 `FakeBlueScreen.exe` 即可全屏运行。
3. **无需安装 .NET 运行时**（压缩包已内置运行时，约 63 MB）。如果 Windows SmartScreen 提示“已保护你的电脑”，点击 **“更多信息” → “仍要运行”** 即可（程序未购买代码签名证书，属正常提示）。

### 快捷键

程序处于全屏运行时，按以下按键切换效果：

| 按键 | 功能 |
| --- | --- |
| `B` | 切换哭脸 / 笑脸表情 |
| `S` | 循环切换屏幕颜色（4 种配色） |
| `T` | 循环切换文案风格（正式 / 搞笑 / 倒序 / 惊悚） |
| `A` | 随机切换停止代码（Stop Code） |
| `X` | 随机跳转完成度百分比 |
| `R` | 重置演示进度与画面 |
| `F` | 进入模拟重启画面 |
| `Esc`、`F10` 或 `Alt+F4` | 退出演示程序 |

### 从源码构建

需要 Windows 和 [.NET 8 SDK](https://dotnet.microsoft.com/download/dotnet/8.0)（或更高版本 SDK）：

```powershell
dotnet build FakeBlueScreen.csproj -c Release
```

编译产物位于 `bin/Release/net8.0-windows/`。

### 发布自包含单文件版

如果想生成和 Release 一样、别人电脑不装 .NET 也能直接运行的单个 exe：

```powershell
dotnet publish FakeBlueScreen.csproj -c Release -r win-x64 --self-contained true /p:PublishSingleFile=true /p:IncludeNativeLibrariesForSelfExtract=true
```

发布后的单文件 exe 位于 `bin/Release/net8.0-windows/win-x64/publish/`。

### 关于二维码位图

仓库**不包含**从 Windows 系统提取的二维码位图（`Assets/qrcode5.bmp` 已加入 `.gitignore`）。当你本机存在该文件时会作为嵌入资源打包；如果不存在，程序会自动调用 QRCoder 生成指向 `https://www.windows.com/stopcode` 的有效二维码，不影响使用。

### 免责声明

本项目仅供娱乐、演示与学习交流使用。请勿用于诈骗、恐吓或误导他人造成财产损失的场景。

---

## English

A fullscreen Blue Screen of Death (BSOD) simulator built with C# WinForms. It closely mimics the look and feel of a real Windows crash screen for pranks, presentations, or UI demos — **purely visual simulation: it will not crash Windows, freeze your PC, reboot your machine, or modify system files**.

### Highlights

- **Realistic fullscreen experience**: hides the cursor, suppresses stray keypresses, and animates the completion percentage.
- **4 screen colors**: classic blue, teal, purple, and red.
- **4 text styles**: Classic, Funny, UpsideDown, and Spooky.
- **6 built-in Stop Codes** with matching driver names, plus a simulated restart screen and happy/sad face toggle.
- **Built-in QR fallback**: embeds an optional local bitmap when present; otherwise generates a live QR code via QRCoder so it works out of the box.

### Download & Run (No Build Required)

1. Grab the latest package from [Releases](https://github.com/maoxian3824/FakeBlueScreen/releases/latest): `FakeBlueScreen-v1.0.0-win-x64-selfcontained.zip`.
2. Extract and double-click `FakeBlueScreen.exe`.
3. **No .NET installation needed** (self-contained single-file build for Windows 10/11 x64). If Windows SmartScreen appears, click **More info → Run anyway** (the binary is not code-signed).

### Controls

| Key | Action |
| --- | --- |
| `B` | Toggle sad / happy face |
| `S` | Cycle screen color (4 presets) |
| `T` | Cycle text style (Classic / Funny / UpsideDown / Spooky) |
| `A` | Randomize stop code |
| `X` | Jump progress percentage randomly |
| `R` | Reset demo progress and state |
| `F` | Show simulated restart screen |
| `Esc`, `F10`, or `Alt+F4` | Exit demo |

### Build from Source

Requires Windows and the [.NET 8 SDK](https://dotnet.microsoft.com/download/dotnet/8.0) (or newer):

```powershell
dotnet build FakeBlueScreen.csproj -c Release
```

### Publish Self-Contained Single-File Build

```powershell
dotnet publish FakeBlueScreen.csproj -c Release -r win-x64 --self-contained true /p:PublishSingleFile=true /p:IncludeNativeLibrariesForSelfExtract=true
```

Output is placed in `bin/Release/net8.0-windows/win-x64/publish/`.

### Note on the QR Bitmap

The Windows-extracted QR bitmap (`Assets/qrcode5.bmp`) is intentionally excluded from this repository via `.gitignore`. If you have it locally it will be embedded; otherwise the app automatically renders a QR code for `https://www.windows.com/stopcode` using QRCoder.

### Disclaimer

For entertainment, demonstration, and educational purposes only. Do not use this software to deceive, threaten, or defraud others.
