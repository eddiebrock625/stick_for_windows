# 📌 Sticky Notes (桌面便签应用)

> **轻量、灵动且支持本地持久化的 Windows WPF 桌面便签软件。**  
> 支持便签快速创建、自由拖拽定位、多彩颜色背景、字号调节、本地 SQLite 数据库存储及任务完成烟花特效。

---

## 🛠️ 技术栈与依赖

- **目标平台**：.NET 8.0 (Windows Desktop WPF)
- **开发语言**：C# 12
- **UI 增强库**：`DotNetProjects.Extended.Wpf.Toolkit` / `Extended.Wpf.Toolkit`
- **本地存储**：`System.Data.SQLite` (轻量无服务器数据库，自动初始化 `notes.db`)
- **动效引擎**：XAML Canvas 粒子烟花动画 (`FireworksEffect.xaml`)

---

## 🚀 快速使用与二次开发

### 1. 源码构建与运行
- **推荐 IDE**：Visual Studio 2022+ (安装 .NET 桌面开发工作负载) 或 JetBrains Rider。
- **启动工程**：直接打开根目录下的 **[StickyNotesApp.sln](StickyNotesApp.sln)**。
- **命令行构建 / 发布**：
  ```powershell
  dotnet build StickyNotesApp.sln -c Release
  dotnet publish StickyNotesApp.csproj -c Release -r win-x64 --self-contained true -o publish
  ```
- 运行生成的 `StickyNotesApp.exe` 即可体验便签，数据将自动保存在程序目录下的 `notes.db` 文件中。

---

## 📂 项目文件架构

```text
stick_for_windows/
├── StickyNotesApp.sln          # 解决方案入口
├── StickyNotesApp.csproj       # 项目工程配置与 NuGet 依赖
├── App.xaml / App.xaml.cs      # 应用程序入口与生命周期管理
├── MainWindow.xaml / .cs       # 便签主窗口与便签管理列表
├── NoteWindow.xaml / .cs       # 独立悬浮便签窗口（编辑、置顶、换色、调字号）
├── NoteDatabase.cs             # SQLite 数据库存取与表初始化
├── FireworksEffect.xaml / .cs  # 便签完成时的粒子烟花动效组件
├── Images/                     # 图片资源与资源文件 (Resources.resx)
├── Resources/                  # 应用托盘与窗口图标 (xixi.ico, face.ico)
├── LICENSE                     # 开源协议
├── LICENSE.txt                 # 补充声明与授权说明
└── README.md                   # 本说明文档
```

---

## ⚖️ 知识产权与授权

本项目受知识产权保护，允许个人学习与非商业性质的二次开发。详见 **[LICENSE](LICENSE)** 与 **[LICENSE.txt](LICENSE.txt)**。
