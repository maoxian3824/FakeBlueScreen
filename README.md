# Fake Blue Screen Demo

A harmless fullscreen blue-screen simulation. It does not crash or restart Windows.

## Build

Build on Windows with the .NET 8 SDK:

```powershell
dotnet build FakeBlueScreen.csproj -c Release
```

## Controls

- `B`: toggle the face
- `S`: change the screen color
- `R`: reset the demo
- `A`: change the stop code
- `T`: change the text style
- `X`: jump the progress value
- `F`: show a simulated restart
- `Esc`, `F10`, or `Alt+F4`: exit

The local Windows QR bitmap is not included. When it is absent, the app generates a QR code for `https://www.windows.com/stopcode`.
