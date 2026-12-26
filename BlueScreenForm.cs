using System.Drawing.Drawing2D;
using System.Diagnostics;
using QRCoder;

namespace FakeBlueScreen;

internal sealed class BlueScreenForm : Form
{
    private const string QrResourceName = "FakeBlueScreen.Assets.qrcode5.bmp";
    private const int WmKeyDown = 0x0100;
    private const int WmChar = 0x0102;
    private const int WmSysKeyDown = 0x0104;
    private const int WmSysChar = 0x0106;

    private enum TextStyle
    {
        Classic,
        Funny,
        UpsideDown,
        Spooky,
    }

    private static readonly Color[] ScreenColors =
    {
        Color.FromArgb(0, 120, 215),
        Color.FromArgb(0, 112, 120),
        Color.FromArgb(96, 58, 145),
        Color.FromArgb(166, 42, 48),
    };
    private static readonly (string Code, string Module)[] StopCodes =
    {
        ("PAGE_FAULT_IN_NONPAGED_AREA", "win32kfull.sys"),
        ("CRITICAL_PROCESS_DIED", "ntoskrnl.exe"),
        ("SYSTEM_SERVICE_EXCEPTION", "ntoskrnl.exe"),
        ("IRQL_NOT_LESS_OR_EQUAL", "ntoskrnl.exe"),
        ("KERNEL_SECURITY_CHECK_FAILURE", "ntoskrnl.exe"),
        ("SYSTEM_THREAD_EXCEPTION_NOT_HANDLED", "dxgmms2.sys"),
    };
    private readonly System.Windows.Forms.Timer progressTimer = new() { Interval = 250 };
    private Bitmap qrBitmap = CreateQrCode(ScreenColors[0]);
    private readonly Stopwatch progressClock = Stopwatch.StartNew();
    private readonly Stopwatch restartClock = new();
    private readonly Random progressRandom = new();
    private readonly Random stopCodeRandom = new();
    private bool cursorHidden;
    private bool happyFace;
    private bool restarting;
    private int colorIndex;
    private int progress;
    private int stopCodeIndex;
    private double nextProgressUpdateAt;
    private TextStyle textStyle;

    public BlueScreenForm()
    {
        Text = "蓝屏效果演示";
        BackColor = ScreenColors[colorIndex];
        ForeColor = Color.White;
        Font = new Font("Segoe UI", 16F, FontStyle.Regular, GraphicsUnit.Point);
        FormBorderStyle = FormBorderStyle.None;
        WindowState = FormWindowState.Maximized;
        StartPosition = FormStartPosition.CenterScreen;
        TopMost = true;
        KeyPreview = true;
        DoubleBuffered = true;

        KeyDown += (_, e) =>
        {
            if (e.KeyCode == Keys.B)
            {
                happyFace = !happyFace;
                Invalidate();
            }
            else if (e.KeyCode == Keys.S)
            {
                SetScreenColor((colorIndex + 1) % ScreenColors.Length);
                Invalidate();
            }
            else if (e.KeyCode == Keys.R)
            {
                ResetDemo();
            }
            else if (e.KeyCode == Keys.A)
            {
                stopCodeIndex = (
                    stopCodeIndex + stopCodeRandom.Next(1, StopCodes.Length)
                ) % StopCodes.Length;
                Invalidate();
            }
            else if (e.KeyCode == Keys.T)
            {
                textStyle = textStyle switch
                {
                    TextStyle.Classic => TextStyle.Funny,
                    TextStyle.Funny => TextStyle.UpsideDown,
                    TextStyle.UpsideDown => TextStyle.Spooky,
                    _ => TextStyle.Classic,
                };
                Invalidate();
            }
            else if (e.KeyCode == Keys.X)
            {
                var previousProgress = progress;
                progress = progressRandom.Next(0, 100);
                if (progress >= previousProgress)
                {
                    progress++;
                }

                nextProgressUpdateAt =
                    progressClock.Elapsed.TotalSeconds + progressRandom.Next(500, 2001) / 1000D;
                if (progress >= 100)
                {
                    progressTimer.Stop();
                }
                else
                {
                    progressTimer.Start();
                }

                Invalidate();
            }
            else if (e.KeyCode == Keys.F && !restarting)
            {
                restarting = true;
                restartClock.Restart();
                progressTimer.Interval = 16;
                progressTimer.Start();
                Invalidate();
            }
            else if (e.KeyCode is Keys.Escape or Keys.F10)
            {
                Close();
            }
        };

        nextProgressUpdateAt = 0.8;
        progressTimer.Tick += (_, _) =>
        {
            if (restarting)
            {
                if (restartClock.Elapsed >= TimeSpan.FromSeconds(4))
                {
                    ResetDemo();
                }

                Invalidate();
                return;
            }

            if (progress < 100 && progressClock.Elapsed.TotalSeconds >= nextProgressUpdateAt)
            {
                var increment = progress < 60
                    ? progressRandom.Next(1, 5)
                    : progress < 90
                        ? progressRandom.Next(1, 4)
                        : progressRandom.Next(1, 3);
                progress = Math.Min(progress + increment, 100);
                var delayMilliseconds = progress < 60
                    ? progressRandom.Next(400, 1300)
                    : progress < 90
                        ? progressRandom.Next(900, 2600)
                        : progressRandom.Next(1500, 4000);
                nextProgressUpdateAt =
                    progressClock.Elapsed.TotalSeconds + delayMilliseconds / 1000D;
                Invalidate();
            }

            if (progress >= 100)
            {
                progressTimer.Stop();
            }
        };
        progressTimer.Start();
    }

    protected override void OnShown(EventArgs e)
    {
        base.OnShown(e);
        Cursor.Hide();
        cursorHidden = true;
    }

    protected override void WndProc(ref Message m)
    {
        if (m.Msg is WmKeyDown or WmSysKeyDown)
        {
            var keyCode = (Keys)(int)m.WParam & Keys.KeyCode;
            var modifiers = Control.ModifierKeys;
            var isDemoKey = modifiers == Keys.None
                && keyCode is (Keys.B or Keys.S or Keys.R or Keys.A or Keys.T or Keys.X or Keys.F);
            var isExitKey = modifiers == Keys.None && keyCode is (Keys.Escape or Keys.F10);
            var isAltF4 = keyCode == Keys.F4 && modifiers == Keys.Alt;

            if (!isDemoKey && !isExitKey && !isAltF4)
            {
                m.Result = IntPtr.Zero;
                return;
            }
        }
        else if (m.Msg is WmChar or WmSysChar)
        {
            m.Result = IntPtr.Zero;
            return;
        }

        base.WndProc(ref m);
    }

    protected override void OnFormClosed(FormClosedEventArgs e)
    {
        progressTimer.Dispose();
        if (cursorHidden)
        {
            Cursor.Show();
        }

        qrBitmap.Dispose();
        base.OnFormClosed(e);
    }

    protected override void OnPaint(PaintEventArgs e)
    {
        base.OnPaint(e);
        var graphics = e.Graphics;
        graphics.SmoothingMode = SmoothingMode.AntiAlias;
        graphics.TextRenderingHint = System.Drawing.Text.TextRenderingHint.ClearTypeGridFit;

        if (restarting)
        {
            DrawRestartingScreen(graphics);
            return;
        }

        var scale = Math.Min(ClientSize.Width / 1100F, ClientSize.Height / 760F);
        scale = Math.Max(scale, 0.65F);
        using var font = new Font("Segoe UI", 17F * scale, FontStyle.Regular, GraphicsUnit.Point);
        using var smallFont = new Font("Segoe UI", 10F * scale, FontStyle.Regular, GraphicsUnit.Point);
        using var faceFont = new Font("Segoe UI Light", 108F * scale, FontStyle.Regular, GraphicsUnit.Point);
        using var brush = new SolidBrush(ForeColor);

        var upsideDown = textStyle == TextStyle.UpsideDown;
        string headline;
        string explanation;
        string progressText;
        string detailHeading;
        string supportText;
        switch (textStyle)
        {
            case TextStyle.Funny:
                headline = "电脑决定休息一下。";
                explanation = "不用慌，它只是在认真地摆烂。";
                progressText = $"{progress}% 摸鱼中";
                detailHeading = "想知道它为什么偷懒？访问：";
                supportText = "联系技术支持前，请先给电脑递杯咖啡：";
                break;
            case TextStyle.Spooky:
                headline = "好像有什么东西躲在屏幕后面……";
                explanation = "别担心，这只是演示文案。";
                progressText = $"{progress}% 异常现象确认中";
                detailHeading = "异常记录：";
                supportText = "如果需要报告，请提供以下信息：";
                break;
            default:
                headline = "你的设备遇到问题，需要重启。";
                explanation = "我们只收集一些错误信息，然后你可以重新启动。";
                progressText = $"{progress}% 完成";
                detailHeading = "有关此问题的详细信息和可能的解决方法，请访问：";
                supportText = "如果你联系支持人员，请提供此信息：";
                break;
        }

        var left = ClientSize.Width * 0.15F;
        var top = ClientSize.Height * 0.055F;
        DrawStyledText(
            graphics,
            happyFace ? ":)" : ":(",
            faceFont,
            brush,
            left - 42F * scale,
            top,
            upsideDown
        );

        var textTop = top + 220F * scale;
        DrawStyledText(graphics, headline, font, brush, left, textTop, upsideDown);
        var explanationY = textTop + 38F * scale;
        DrawStyledText(
            graphics,
            explanation,
            font,
            brush,
            left,
            explanationY,
            upsideDown
        );
        var progressY = explanationY + 60F * scale;
        DrawStyledText(
            graphics,
            progressText,
            font,
            brush,
            left,
            progressY,
            upsideDown
        );

        var barY = progressY + 72F * scale;
        var qrSize = qrBitmap.Width * scale * 0.375F;
        graphics.InterpolationMode = InterpolationMode.NearestNeighbor;
        graphics.DrawImage(
            qrBitmap,
            left,
            barY,
            qrSize,
            qrSize
        );
        var detailLeft = left + qrSize + 20F * scale;
        var detailY = barY + 4F * scale;
        DrawStyledText(
            graphics,
            detailHeading,
            smallFont,
            brush,
            detailLeft,
            detailY,
            upsideDown
        );
        DrawStyledText(
            graphics,
            "https://www.windows.com/stopcode",
            smallFont,
            brush,
            detailLeft,
            detailY + 20F * scale,
            upsideDown
        );
        DrawStyledText(
            graphics,
            supportText,
            smallFont,
            brush,
            detailLeft,
            detailY + 52F * scale,
            upsideDown
        );
        DrawStyledText(
            graphics,
            $"停止代码：{StopCodes[stopCodeIndex].Code}",
            smallFont,
            brush,
            detailLeft,
            detailY + 72F * scale,
            upsideDown
        );
        DrawStyledText(
            graphics,
            $"失败的模块：{StopCodes[stopCodeIndex].Module}",
            smallFont,
            brush,
            detailLeft,
            detailY + 92F * scale,
            upsideDown
        );
    }

    private void ResetDemo()
    {
        restarting = false;
        restartClock.Stop();
        SetScreenColor(0);
        happyFace = false;
        progress = 0;
        stopCodeIndex = 0;
        textStyle = TextStyle.Classic;
        progressClock.Restart();
        nextProgressUpdateAt = 0.8;
        progressTimer.Interval = 250;
        progressTimer.Start();
        Invalidate();
    }

    private void DrawRestartingScreen(Graphics graphics)
    {
        graphics.Clear(ScreenColors[0]);
        var scale = Math.Max(Math.Min(ClientSize.Width / 1100F, ClientSize.Height / 760F), 0.65F);
        var centerX = ClientSize.Width / 2F;
        var centerY = ClientSize.Height / 2F;
        var spinnerRadius = 28F * scale;
        var dotSize = 3.5F * scale;
        var spinnerCenterY = centerY - 58F * scale;
        var rotation = (float)(restartClock.Elapsed.TotalSeconds * 240F);
        for (var index = 0; index < 8; index++)
        {
            var angle = (rotation - index * 45F) * MathF.PI / 180F;
            var x = centerX + MathF.Cos(angle) * spinnerRadius;
            var y = spinnerCenterY + MathF.Sin(angle) * spinnerRadius;
            var alpha = 55 + (7 - index) * 28;
            using var dotBrush = new SolidBrush(Color.FromArgb(alpha, Color.White));
            graphics.FillEllipse(dotBrush, x - dotSize / 2F, y - dotSize / 2F, dotSize, dotSize);
        }

        using var font = new Font("Segoe UI", 13F * scale, FontStyle.Regular, GraphicsUnit.Point);
        using var brush = new SolidBrush(Color.White);
        using var format = new StringFormat
        {
            Alignment = StringAlignment.Center,
            LineAlignment = StringAlignment.Center,
        };
        graphics.DrawString(
            "正在重新启动",
            font,
            brush,
            new RectangleF(
                centerX - 200F * scale,
                centerY - 5F * scale,
                400F * scale,
                40F * scale
            ),
            format
        );
    }

    private static void DrawStyledText(
        Graphics graphics,
        string text,
        Font font,
        Brush brush,
        float x,
        float y,
        bool upsideDown
    )
    {
        if (!upsideDown)
        {
            graphics.DrawString(text, font, brush, x, y);
            return;
        }

        var size = graphics.MeasureString(text, font);
        var state = graphics.Save();
        try
        {
            graphics.TranslateTransform(x + size.Width / 2F, y + size.Height / 2F);
            graphics.RotateTransform(180F);
            graphics.DrawString(text, font, brush, -size.Width / 2F, -size.Height / 2F);
        }
        finally
        {
            graphics.Restore(state);
        }
    }

    private void SetScreenColor(int nextColorIndex)
    {
        var nextQrBitmap = CreateQrCode(ScreenColors[nextColorIndex]);
        var oldQrBitmap = qrBitmap;
        colorIndex = nextColorIndex;
        BackColor = ScreenColors[colorIndex];
        qrBitmap = nextQrBitmap;
        oldQrBitmap.Dispose();
    }

    private static Bitmap CreateQrCode(Color inkColor)
    {
        using var stream = typeof(BlueScreenForm).Assembly.GetManifestResourceStream(QrResourceName);
        if (stream is null)
        {
            using var generator = new QRCodeGenerator();
            using var data = generator.CreateQrCode(
                "https://www.windows.com/stopcode",
                QRCodeGenerator.ECCLevel.M
            );
            using var qrCode = new QRCode(data);
            return qrCode.GetGraphic(4, inkColor, Color.White, drawQuietZones: true);
        }

        using var source = new Bitmap(stream);
        var result = new Bitmap(source.Width, source.Height);

        for (var y = 0; y < source.Height; y++)
        {
            for (var x = 0; x < source.Width; x++)
            {
                var pixel = source.GetPixel(x, y);
                var inkCoverage = (255 - pixel.R) / 255F;
                var whiteCoverage = 1F - inkCoverage;
                result.SetPixel(
                    x,
                    y,
                    Color.FromArgb(
                        255,
                        (int)Math.Round(255F * whiteCoverage + inkColor.R * inkCoverage),
                        (int)Math.Round(255F * whiteCoverage + inkColor.G * inkCoverage),
                        (int)Math.Round(255F * whiteCoverage + inkColor.B * inkCoverage)
                    )
                );
            }
        }

        return result;
    }
}
