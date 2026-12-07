using System.Reflection;
using CommunityToolkit.Mvvm.ComponentModel;
using CommunityToolkit.Mvvm.Input;

namespace quikcut.ViewModels;

// 'partial' is required so the source generator can add code to this class
public partial class MainWindowViewModel : ObservableObject
{
    public string WindowTitle { get; }

    public MainWindowViewModel()
    {
        // Reads <Version> from your .csproj at runtime
        var version = Assembly.GetExecutingAssembly()
                          .GetCustomAttribute<AssemblyInformationalVersionAttribute>()
                          ?.InformationalVersion
                          ?.Split('+')[0] // Strips git commit hash if .NET SDK appends one
                      ?? "0.1.0";

        WindowTitle = $"QuikCut v{version}";
    }

    // Generates a 'NewProjectCommand' that your XAML Button can bind to
    [RelayCommand]
    private void NewProject()
    {
        // Logic to open a file picker or switch to the timeline view
    }
}