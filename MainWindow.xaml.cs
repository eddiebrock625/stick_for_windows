using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Windows;
using System.Windows.Input;
using System.Windows.Media;
using System.Windows.Media.Imaging;
using System.Windows.Threading;
using System.Windows.Controls;
using System.Windows.Media; // 控制颜色

using System.Windows.Threading;

namespace StickyNotesApp
{
    public partial class MainWindow : Window
    {
        private List<string> imagePaths = new List<string>(); // 存储所有背景图片路径
        private int currentImageIndex = 0; // 记录当前图片索引
        private DispatcherTimer imageTimer; // 计时器

        private DispatcherTimer fireworksTimer;  // 创建定时器

        
        public MainWindow()
        {
            InitializeComponent();
            LoadImagePaths(); // 载入所有图片
            StartImageRotation(); // 开始自动切换
            
            // 定时器：每 1 分钟检查一次
            fireworksTimer = new DispatcherTimer
            {
                Interval = TimeSpan.FromMinutes(1)
            };
            fireworksTimer.Tick += CheckForFireworks; // 绑定触发事件
            fireworksTimer.Start();
            
        }

        private void CheckForFireworks(object sender, EventArgs e)
        {
            var now = DateTime.Now;
            if (now.Hour == 21 && now.Minute == 42)
            {
                ShowFireworks();
            }
        }

        private void ShowFireworks()
        {
            FireworksEffect fireworksEffect = new FireworksEffect();
            fireworksEffect.Show();

            // 祝福语窗口
            Window messageWindow = new Window
            {
                Title = "🎉 祝福语",
                Width = 400,
                Height = 200,
                WindowStyle = WindowStyle.None,
                Background = Brushes.Black,
                Foreground = Brushes.White,
                FontSize = 24,
                Topmost = true,  // 置顶
                Content = new TextBlock
                {
                    Text = "🎉 恭喜结束一天的工作，每天开心！ 🎉",
                    TextAlignment = TextAlignment.Center,
                    VerticalAlignment = VerticalAlignment.Center
                }
            };

            messageWindow.Show();

            // 延迟 5 秒后自动关闭窗口
            DispatcherTimer closeMessageTimer = new DispatcherTimer
            {
                Interval = TimeSpan.FromSeconds(5)
            };
            closeMessageTimer.Tick += (s, args) =>
            {
                closeMessageTimer.Stop();
                messageWindow.Close();
            };
            closeMessageTimer.Start();
        }
 

        
        
        // 关闭应用
        private void CloseApp(object sender, RoutedEventArgs e)
        {
            Application.Current.Shutdown();
        }

        // 允许拖动窗口
        private void DragWindow(object sender, MouseButtonEventArgs e)
        {
            this.DragMove();
        }

        // 控制便签水印显示/隐藏
        private void ToggleWatermark_Checked(object sender, RoutedEventArgs e)
        {
            NoteWindow.ShowDateWatermark = ToggleWatermark.IsChecked == true;
        }

        // 点击按钮创建新便签
        private void CreateNewNote(object sender, RoutedEventArgs e)
        {
            NoteWindow note = new NoteWindow();
            note.Closed += (s, args) => ShowMainWindowIfNoNotesOpen(); // 监听便签关闭事件
            note.Show();

            // 自动最小化主窗口
            this.WindowState = WindowState.Minimized;
        }

        private void ShowMainWindowIfNoNotesOpen()
        {
            if (Application.Current.Windows.OfType<NoteWindow>().Count() == 0)
            {
                this.WindowState = WindowState.Normal; // 还原窗口
                this.Show(); // 防止窗口最小化时无法显示
            }
        }


        // 点击按钮加载存储的便签
        private void LoadNotes(object sender, RoutedEventArgs e)
        {
            var notes = NoteDatabase.GetAllNotes();
            if (notes.Count == 0)
            {
                MessageBox.Show("没有找到存储的便签！", "提示", MessageBoxButton.OK, MessageBoxImage.Information);
                return;
            }

            foreach (var note in notes)
            {
                NoteWindow noteWindow = new NoteWindow();
                noteWindow.SetNoteData(note);
                noteWindow.Show();
            }
        }

        // 载入 `Images` 目录下的所有 PNG 文件
        private void LoadImagePaths()
        {
            string imagesDirectory = Path.Combine(AppDomain.CurrentDomain.BaseDirectory, "Images");

            if (Directory.Exists(imagesDirectory))
            {
                imagePaths = Directory.GetFiles(imagesDirectory, "*.png").ToList();
            }
        }

        // 手动切换背景
        private void SetWatermarkToImage(object sender, RoutedEventArgs e)
        {
            if (imagePaths.Count > 0)
            {
                SetBackgroundImage(imagePaths[currentImageIndex]);
                currentImageIndex = (currentImageIndex + 1) % imagePaths.Count; // 循环切换
            }
        }

        // 设置背景图片
        private void SetBackgroundImage(string imagePath)
        {
            ImageBrush imageBrush = new ImageBrush
            {
                ImageSource = new BitmapImage(new Uri(imagePath, UriKind.Absolute)),
                Opacity = 0.3 // 让背景变淡
            };
            WatermarkBackground.Background = imageBrush;
        }

        // 启动自动切换背景的定时器（40 分钟）
        private void StartImageRotation()
        {
            if (imagePaths.Count > 0)
            {
                imageTimer = new DispatcherTimer
                {
                    Interval = TimeSpan.FromMinutes(40) // 40 分钟切换一次
                };
                imageTimer.Tick += (sender, e) => SetWatermarkToImage(sender, null);
                imageTimer.Start();
            }
        }

        
        
        
        // 切换水印背景到纯色
        private void SetWatermarkToSolidColor(object sender, RoutedEventArgs e)
        {
            WatermarkBackground.Background = new SolidColorBrush(Colors.LightGray);
        }
    }
}
