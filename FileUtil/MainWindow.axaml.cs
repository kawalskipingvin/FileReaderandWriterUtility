using Avalonia.Controls;
using FileReaderandWriterUtility;

namespace FileUtil;

public partial class MainWindow : Window
{
    private Writer _writer;
    private Reader _reader;
    
    public MainWindow()
    {
        InitializeComponent();
    }

    private void Clear_Click(object? sender, Avalonia.Interactivity.RoutedEventArgs e)
    {
        Editor.Text = "";
        StatusText.Text = "Текст очищен";
    }

    private void Open_Click(object? sender, Avalonia.Interactivity.RoutedEventArgs e)
    {
        
    }

    private void Save_Click(object? sender, Avalonia.Interactivity.RoutedEventArgs e)
    {
        
    }

    private void SaveAs_Click(object? sender, Avalonia.Interactivity.RoutedEventArgs e)
    {
        
    }
}