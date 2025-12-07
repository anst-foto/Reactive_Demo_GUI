using System.Windows;
using System.Windows.Controls;

namespace Reactive_Demo_GUI.Components;

public partial class InputComponent : UserControl
{
    public static readonly DependencyProperty LabelProperty = DependencyProperty.Register(
        nameof(Label), typeof(object), typeof(InputComponent), new PropertyMetadata(default(object)));

    public object Label
    {
        get => GetValue(LabelProperty);
        set => SetValue(LabelProperty, value);
    }

    public static readonly DependencyProperty ValueProperty = DependencyProperty.Register(
        nameof(Value), typeof(string), typeof(InputComponent), new PropertyMetadata(default(string?)));

    public string? Value
    {
        get => (string?)GetValue(ValueProperty);
        set => SetValue(ValueProperty, value);
    }
    
    public InputComponent()
    {
        InitializeComponent();
    }
}