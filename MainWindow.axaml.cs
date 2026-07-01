using Avalonia.Controls;

namespace ConlangTool2;

public partial class MainWindow : Window
{
    public MainWindow()
    {
        InitializeComponent();

        CreateNewProject.Click += (_, _) => OpenEditor();
        LoadProject.Click += (_, _) => OpenEditor();
    }

    void OpenEditor()
    {
        var win = new Windows.LanguageEditingWindow
        {
            Width = 1100,
            Height = 800
        };

        win.Show();
    }
}