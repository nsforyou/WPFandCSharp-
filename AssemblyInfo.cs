using System.Windows;

/// <summary>
/// 主题资源字典位置声明。
/// - ResourceDictionaryLocation.None: 不在外部程序集中查找主题资源
/// - ResourceDictionaryLocation.SourceAssembly: 通用资源字典位于当前程序集（如 Generic.xaml）
/// </summary>
[assembly:ThemeInfo(
    ResourceDictionaryLocation.None,            // 主题特定资源字典位置
    ResourceDictionaryLocation.SourceAssembly   // 通用资源字典位置（位于当前程序集）
)]
