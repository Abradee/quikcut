using System;
using Avalonia.Controls;

namespace quikcut;

public partial class MainWindow : Window
{
    public MainWindow()
    {
        InitializeComponent();

        var screen = Screens.Primary;
        if (screen is not null)
        {
            var scaling = screen.Scaling;
            var workWidth = screen.WorkingArea.Width / scaling;
            var workHeight = screen.WorkingArea.Height / scaling;
            Width = Math.Clamp(workWidth * 0.55, 760, 1280);
            Height = Math.Clamp(workHeight * 0.60, 480, 760);
        }
        else
        {
            Width = 900;
            Height = 550;
        }
    }
}