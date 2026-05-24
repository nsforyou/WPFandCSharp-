using System.Globalization;
using System.Windows.Data;

namespace WpfFrontend.Converters;

/// <summary>
/// 优先级 ↔ ComboBox 索引 双向转换器。
/// NewPriority 的值域是 1/2/3，ComboBox.SelectedIndex 的值域是 0/1/2，
/// 因此需要 Convert (减1) 和 ConvertBack (加1) 来完成映射。
/// </summary>
public class PriorityOffsetConverter : IValueConverter
{
    /// <summary>ViewModel → View: 优先级值 -1 → ComboBox 索引</summary>
    public object Convert(object value, Type targetType, object parameter, CultureInfo culture)
        => value is int p ? p - 1 : 0;

    /// <summary>View → ViewModel: ComboBox 索引 +1 → 优先级值</summary>
    public object ConvertBack(object value, Type targetType, object parameter, CultureInfo culture)
        => value is int i ? i + 1 : 1;
}
