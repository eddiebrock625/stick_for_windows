using System;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Documents;
using System.Windows.Input;
using System.Windows.Media;

namespace StickyNotesApp
{
    public partial class NoteWindow : Window
    {
        public static bool ShowDateWatermark = true; // 由 MainWindow 控制

        
        
        public NoteWindow()
        {
            InitializeComponent();
            this.MouseLeftButtonDown += NoteWindow_MouseLeftButtonDown;

            // 添加关闭前确认事件
            this.Closing += NoteWindow_Closing;

            // 初始化默认背景为米白色
            this.Loaded += (s, e) => 
            {
                this.Background = new SolidColorBrush(Color.FromRgb(255, 253, 245)); // 默认米白色
                ChangeNoteColor(Color.FromRgb(255, 253, 245));
            };
        }


        private double backgroundOpacity = 1.0;  // 默认完全不透明

        private Note? note;  // 添加 note 变量并初始化为空

        
        private void NoteWindow_Closing(object sender, System.ComponentModel.CancelEventArgs e)
        {
            MessageBoxResult result = MessageBox.Show(
                "你确定要一键删除所有烦恼吗？",
                "确认删除",
                MessageBoxButton.YesNo,
                MessageBoxImage.Warning,
                MessageBoxResult.No,
                MessageBoxOptions.DefaultDesktopOnly);

            if (result == MessageBoxResult.No)
            {
                e.Cancel = true; // 阻止窗口关闭
            }
        }


        
        

        
        // 允许鼠标拖拽窗口
        private void NoteWindow_MouseLeftButtonDown(object sender, MouseButtonEventArgs e)
        {
            this.DragMove();
        }

        // 加粗文本
        private void BoldText(object sender, RoutedEventArgs e)
        {
            if (NoteText != null && NoteText.Selection.Text.Length > 0)
            {
                var currentWeight = NoteText.Selection.GetPropertyValue(TextElement.FontWeightProperty);
                NoteText.Selection.ApplyPropertyValue(TextElement.FontWeightProperty,
                    currentWeight.Equals(FontWeights.Bold) ? FontWeights.Normal : FontWeights.Bold);
            }
        }

        // 斜体文本
        private void ItalicText(object sender, RoutedEventArgs e)
        {
            if (NoteText != null && NoteText.Selection.Text.Length > 0)
            {
                var currentStyle = NoteText.Selection.GetPropertyValue(TextElement.FontStyleProperty);
                NoteText.Selection.ApplyPropertyValue(TextElement.FontStyleProperty,
                    currentStyle.Equals(FontStyles.Italic) ? FontStyles.Normal : FontStyles.Italic);
            }
        }

        // 使用滑块调整字体大小
        private void FontSizeChanged(object sender, RoutedPropertyChangedEventArgs<double> e)
        {
            if (NoteText != null && NoteText.Document != null)
            {
                NoteText.Selection.ApplyPropertyValue(TextElement.FontSizeProperty, e.NewValue);
            }
        }

        // 颜色按钮点击事件
        private void SetYellow(object sender, RoutedEventArgs e)
        {
            ChangeNoteColor(Colors.Yellow);
        }

        private void SetGreen(object sender, RoutedEventArgs e)
        {
            ChangeNoteColor(Colors.LightGreen);
        }

        private void SetBlue(object sender, RoutedEventArgs e)
        {
            ChangeNoteColor(Colors.LightBlue);
        }

        private void SetRed(object sender, RoutedEventArgs e)
        {
            ChangeNoteColor(Colors.LightCoral);
        }

        private void SetPink(object sender, RoutedEventArgs e)
        {
            ChangeNoteColor(Colors.Pink);
        }

        private void SetPurple(object sender, RoutedEventArgs e)
        {
            ChangeNoteColor(Colors.MediumPurple);
        }

        private void SetGray(object sender, RoutedEventArgs e)
        {
            ChangeNoteColor(Colors.LightGray);
        }

        // 统一修改便签背景颜色的方法
        private void ChangeNoteColor(Color color)
        {
            // 如果 Background 为 null，则初始化为米白色
            if (this.Background == null)
            {
                this.Background = new SolidColorBrush(Color.FromRgb(255, 253, 245)); // 默认米白色
            }

            this.Background = new SolidColorBrush(Color.FromArgb(
                (byte)(backgroundOpacity * 255), color.R, color.G, color.B));

            if (NoteText != null) 
            {
                NoteText.Background = new SolidColorBrush(Color.FromArgb(
                    (byte)(backgroundOpacity * 255), color.R, color.G, color.B));
            }
        }




        private void OpacitySlider_ValueChanged(object sender, RoutedPropertyChangedEventArgs<double> e)
        {
            backgroundOpacity = e.NewValue;

            // 如果 Background 为空，默认设置为米白色
            var backgroundColor = this.Background is SolidColorBrush brush
                ? brush.Color
                : Color.FromRgb(255, 253, 245); // 默认米白色

            ChangeNoteColor(backgroundColor);
        }


        
        // 便签保存
        private void SaveNote(object sender, RoutedEventArgs e)
        {
            string content = new TextRange(NoteText.Document.ContentStart, NoteText.Document.ContentEnd).Text.Trim();
            string color = (this.Background as SolidColorBrush)?.Color.ToString() ?? "Yellow";
            int fontSize = (int)FontSizeSlider.Value;

            if (!string.IsNullOrWhiteSpace(content))
            {
                NoteDatabase.AddNote(content, color, fontSize);
                MessageBox.Show("便签已保存！", "保存成功", MessageBoxButton.OK, MessageBoxImage.Information);
            }
        }

        
        
        // 载入便签数据
        public void SetNoteData(Note note)
        {
            NoteText.Document.Blocks.Clear();
            NoteText.Document.Blocks.Add(new Paragraph(new Run(note.Content)));

            this.Background = new SolidColorBrush((Color)ColorConverter.ConvertFromString(note.Color));
            NoteText.Background = new SolidColorBrush((Color)ColorConverter.ConvertFromString(note.Color));

            FontSizeSlider.Value = note.FontSize;
        }
    }
}
