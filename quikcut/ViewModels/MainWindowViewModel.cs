// yes, this code does use an ai-generated boilerplate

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
        var version = Assembly.GetExecutingAssembly()
                          .GetCustomAttribute<AssemblyInformationalVersionAttribute>()
                          ?.InformationalVersion
                          ?.Split('+')[0]
                      ?? "0.1.0";

        WindowTitle = $"QuikCut v{version}";
    }
    
    [RelayCommand]
    private void NewProject()
    {
        // new project logic
    }
}