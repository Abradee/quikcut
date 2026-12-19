using System.Collections.ObjectModel;
using System.Reflection;
using CommunityToolkit.Mvvm.ComponentModel;
using CommunityToolkit.Mvvm.Input;

namespace quikcut.ViewModels;

public record ProjectItem(string Name, string LastModified);

public partial class MainWindowViewModel : ObservableObject
{
    public string WindowTitle { get; }
    public string VersionText { get; }

    public ObservableCollection<ProjectItem> RecentProjects { get; } = new()
    {
        new("placeholder", "Edited 2h ago"),
        new("placeholder", "Edited yesterday"),
        new("placeholder", "Edited 3d ago"),
        new("placeholder", "Edited 1w ago"),
        new("placeholder", "Edited 2w ago")
    };

    public MainWindowViewModel()
    {
        var version = Assembly.GetExecutingAssembly()
                          .GetCustomAttribute<AssemblyInformationalVersionAttribute>()
                          ?.InformationalVersion
                          ?.Split('+')[0]
                      ?? "0.1.0";

        WindowTitle = $"QuikCut v{version}";
        VersionText = $"v{version}";
    }

    [RelayCommand]
    private void NewProject()
    {
        // new project logic
    }

    [RelayCommand]
    private void OpenSettings()
    {
        // settings logic
    }
}