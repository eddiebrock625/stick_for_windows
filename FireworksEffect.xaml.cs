using System;
using System.Windows;
using System.Windows.Media;
using System.Windows.Media.Animation;
using System.Windows.Shapes;
using System.Windows.Threading;
using System.Windows.Controls;
namespace StickyNotesApp
{
    public partial class FireworksEffect : Window
    {
        private readonly Random _random = new Random();
        private readonly DispatcherTimer _animationTimer;

        public FireworksEffect()
        {
            InitializeComponent();

            // 获取屏幕尺寸，自动调整窗口大小
            this.Width = SystemParameters.PrimaryScreenWidth;
            this.Height = SystemParameters.PrimaryScreenHeight;

            _animationTimer = new DispatcherTimer
            {
                Interval = TimeSpan.FromSeconds(0.1) // 每 0.1 秒触发一次
            };
            _animationTimer.Tick += AnimateFireworks;
        }

        private void Window_Loaded(object sender, RoutedEventArgs e)
        {
            _animationTimer.Start();

            // 延迟 5 秒后自动关闭窗口
            DispatcherTimer closeTimer = new DispatcherTimer
            {
                Interval = TimeSpan.FromSeconds(5)
            };
            closeTimer.Tick += (s, args) =>
            {
                closeTimer.Stop();
                this.Close();
            };
            closeTimer.Start();
        }

        private void AnimateFireworks(object sender, EventArgs e)
        {
            for (int i = 0; i < 30; i++) // 每次触发 30 个粒子
            {
                var particle = new Ellipse
                {
                    Width = 5,
                    Height = 5,
                    Fill = new SolidColorBrush(Color.FromRgb(
                        (byte)_random.Next(100, 255),
                        (byte)_random.Next(100, 255),
                        (byte)_random.Next(100, 255)))
                };

                double xStart = _random.Next(0, (int)FireworksCanvas.ActualWidth);
                double yStart = _random.Next(0, (int)FireworksCanvas.ActualHeight);

                FireworksCanvas.Children.Add(particle);
                Canvas.SetLeft(particle, xStart);
                Canvas.SetTop(particle, yStart);

                // 动画
                var animX = new DoubleAnimation(xStart, xStart + _random.Next(-300, 300), TimeSpan.FromSeconds(2));
                var animY = new DoubleAnimation(yStart, yStart - _random.Next(100, 400), TimeSpan.FromSeconds(2));
                var fadeOut = new DoubleAnimation(1, 0, TimeSpan.FromSeconds(2));

                particle.BeginAnimation(Canvas.LeftProperty, animX);
                particle.BeginAnimation(Canvas.TopProperty, animY);
                particle.BeginAnimation(OpacityProperty, fadeOut);
            }
        }

        private void Window_MouseDown(object sender, System.Windows.Input.MouseButtonEventArgs e)
        {
            this.Close(); // 点击窗口时可手动关闭
        }
    }
}
