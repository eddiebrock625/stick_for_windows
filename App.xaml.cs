using System.Windows;

namespace StickyNotesApp
{
    public partial class App : Application
    {
        protected override void OnStartup(StartupEventArgs e)
        {
            base.OnStartup(e);
            NoteDatabase.InitializeDatabase(); // 启动时初始化数据库
        }
    }
}