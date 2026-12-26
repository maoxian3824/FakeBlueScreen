# 假蓝屏演示程序 / Fake Blue Screen Demo

## 中文

这是一个全屏蓝屏效果演示程序，不会导致 Windows 崩溃或真实重启。

### 构建

在 Windows 上安装 .NET 8 SDK，然后运行：

```powershell
dotnet build FakeBlueScreen.csproj -c Release
```

### 快捷键

- `B`：切换哭脸/笑脸
- `S`：切换屏幕颜色
- `R`：重置演示
- `A`：随机切换停止代码
- `T`：切换文案风格
- `X`：随机跳转完成度
- `F`：显示假重启画面
- `Esc`、`F10` 或 `Alt+F4`：退出

仓库不包含从 Windows 提取的二维码位图。若本机没有该图片，程序会生成指向 `https://www.windows.com/stopcode` 的二维码。

## English

A harmless fullscreen blue-screen simulation. It does not crash or restart Windows.

### Build

Build on Windows with the .NET 8 SDK:

```powershell
dotnet build FakeBlueScreen.csproj -c Release
```

### Controls

- `B`: toggle the face
- `S`: change the screen color
- `R`: reset the demo
- `A`: change the stop code
- `T`: change the text style
- `X`: jump the progress value
- `F`: show a simulated restart
- `Esc`, `F10`, or `Alt+F4`: exit

The local Windows QR bitmap is not included. When it is absent, the app generates a QR code for `https://www.windows.com/stopcode`.
