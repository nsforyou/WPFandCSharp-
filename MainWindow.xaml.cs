using System.Windows;
using WpfFrontend.ViewModels;

namespace WpfFrontend;

/// <summary>
/// 主窗口 Code-Behind。
/// partial class 的另一半由 XAML 编译生成（MainWindow.g.cs），
/// 包含 InitializeComponent() 和 XAML 中命名的控件字段。
/// DataContext 在此绑定 ViewModel，驱动 MVVM 数据流。
/// </summary>
public partial class MainWindow : Window
{
    public MainWindow()
    {
        InitializeComponent();
        // 将 ViewModel 设置为窗口的数据上下文，此后 XAML 中所有 Binding 均解析到此实例
        DataContext = new MainViewModel();
    }
}
