using System.Windows;
using System.Windows.Media;
using System.Windows.Media.Animation;
using System.Windows.Media.Imaging;
using System.Windows.Threading;
using Microsoft.Win32;

namespace RetroTvPlayer;

public partial class MainWindow : Window
{
    private const int RgbLineCount = 200;
    private const int DownsampledWidth = 320;
    private const int DownsampledHeight = RgbLineCount;

    private readonly RenderTargetBitmap _frameBuffer =
        new(DownsampledWidth, DownsampledHeight, 96, 96, PixelFormats.Pbgra32);
    private readonly DispatcherTimer _renderTimer;

    private bool _isPowerOn = true;
    private bool _hasVideoLoaded = false;

    public MainWindow()
    {
        InitializeComponent();
        Generate200RgbScanlines();
        LowResPicture.Source = _frameBuffer;

        _renderTimer = new DispatcherTimer(DispatcherPriority.Render)
        {
            Interval = TimeSpan.FromMilliseconds(33)
        };
        _renderTimer.Tick += (_, _) => CaptureLowResFrame();
        _renderTimer.Start();

        Closed += (_, _) => _renderTimer.Stop();
    }

    private void CaptureLowResFrame()
    {
        if (!_isPowerOn)
        {
            return;
        }

        RawSignalSource.Opacity = 1.0;
        RawSignalSource.Measure(new Size(DownsampledWidth, DownsampledHeight));
        RawSignalSource.Arrange(new Rect(0, 0, DownsampledWidth, DownsampledHeight));

        _frameBuffer.Clear();
        _frameBuffer.Render(RawSignalSource);

        RawSignalSource.Opacity = 0.0;
    }

    private void Generate200RgbScanlines()
    {
        const int triads = 160;
        const int width = triads * 3;
        const int height = RgbLineCount;

        var bitmap = new WriteableBitmap(width, height, 96, 96, PixelFormats.Bgra32, null);
        int stride = width * 4;
        byte[] pixels = new byte[height * stride];

        for (int y = 0; y < height; y++)
        {
            bool isScanGap = (y % 2) == 1;
            int rowMode = y % 3;

            for (int x = 0; x < width; x++)
            {
                int subpixel = x % 3;

                byte r = 0, g = 0, b = 0, alpha;

                if (isScanGap)
                {
                    r = (byte)(subpixel == 0 ? 70 : 0);
                    g = (byte)(subpixel == 1 ? 70 : 0);
                    b = (byte)(subpixel == 2 ? 70 : 0);
                    alpha = 185;
                }
                else
                {
                    bool matchesRowColor = subpixel == rowMode;
                    r = (byte)(subpixel == 0 ? (matchesRowColor ? 255 : 140) : 0);
                    g = (byte)(subpixel == 1 ? (matchesRowColor ? 255 : 140) : 0);
                    b = (byte)(subpixel == 2 ? (matchesRowColor ? 255 : 140) : 0);
                    alpha = matchesRowColor ? (byte)215 : (byte)135;
                }

                int index = (y * stride) + (x * 4);
                pixels[index + 0] = b;
                pixels[index + 1] = g;
                pixels[index + 2] = r;
                pixels[index + 3] = alpha;
            }
        }

        bitmap.WritePixels(new Int32Rect(0, 0, width, height), pixels, stride, 0);
        ScanlineOverlay.Source = bitmap;
    }

    private void LoadVideo_Click(object sender, RoutedEventArgs e)
    {
        var dialog = new OpenFileDialog
        {
            Title = "Select a Video File",
            Filter = "Video Files|*.mp4;*.wmv;*.avi;*.mkv;*.mov|All Files|*.*"
        };

        if (dialog.ShowDialog() == true)
        {
            VideoPlayer.Source = new Uri(dialog.FileName);
            _hasVideoLoaded = true;
            StandbyScreen.Visibility = Visibility.Collapsed;

            if (_isPowerOn)
            {
                VideoPlayer.Play();
            }
        }
    }

    private void Play_Click(object sender, RoutedEventArgs e)
    {
        if (_isPowerOn && _hasVideoLoaded)
        {
            StandbyScreen.Visibility = Visibility.Collapsed;
            VideoPlayer.Play();
        }
    }

    private void Pause_Click(object sender, RoutedEventArgs e)
    {
        if (_hasVideoLoaded)
        {
            VideoPlayer.Pause();
        }
    }

    private void PowerToggle_Click(object sender, RoutedEventArgs e)
    {
        _isPowerOn = !_isPowerOn;

        if (_isPowerOn)
        {
            PowerBtn.Content = "POWER: ON";
            PowerBtn.Background = new SolidColorBrush(Color.FromRgb(127, 29, 29));
            PowerLed.Fill = new SolidColorBrush(Color.FromRgb(255, 42, 42));
            PowerLedLabel.Text = "CRT ACTIVE";

            if (_hasVideoLoaded)
            {
                StandbyScreen.Visibility = Visibility.Collapsed;
                VideoPlayer.Play();
            }
            else
            {
                StatusText.Text = "NO SIGNAL";
                StandbyScreen.Visibility = Visibility.Visible;
            }

            TubeScale.BeginAnimation(ScaleTransform.ScaleYProperty,
                new DoubleAnimation(1.0, TimeSpan.FromMilliseconds(220))
                {
                    EasingFunction = new QuadraticEase { EasingMode = EasingMode.EaseOut }
                });

            ScanlineOverlay.BeginAnimation(OpacityProperty,
                new DoubleAnimation(ScanlineSlider.Value, TimeSpan.FromMilliseconds(180)));
        }
        else
        {
            PowerBtn.Content = "POWER: OFF";
            PowerBtn.Background = new SolidColorBrush(Color.FromRgb(45, 45, 45));
            PowerLed.Fill = new SolidColorBrush(Color.FromRgb(65, 20, 20));
            PowerLedLabel.Text = "STANDBY";

            VideoPlayer.Pause();

            TubeScale.BeginAnimation(ScaleTransform.ScaleYProperty,
                new DoubleAnimation(0.015, TimeSpan.FromMilliseconds(180))
                {
                    EasingFunction = new QuadraticEase { EasingMode = EasingMode.EaseIn }
                });

            ScanlineOverlay.BeginAnimation(OpacityProperty,
                new DoubleAnimation(0.0, TimeSpan.FromMilliseconds(150)));
        }
    }

    private void VolumeSlider_ValueChanged(object sender, RoutedPropertyChangedEventArgs<double> e)
    {
        if (VideoPlayer != null)
        {
            VideoPlayer.Volume = e.NewValue;
        }
    }

    private void ScanlineSlider_ValueChanged(object sender, RoutedPropertyChangedEventArgs<double> e)
    {
        if (ScanlineOverlay != null && _isPowerOn)
        {
            ScanlineOverlay.Opacity = e.NewValue;
        }
    }
}