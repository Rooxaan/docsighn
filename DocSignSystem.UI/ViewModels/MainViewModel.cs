using CommunityToolkit.Mvvm.ComponentModel;

namespace DocSignSystem.UI.ViewModels;

public partial class MainViewModel : ObservableObject
{
    [ObservableProperty]
    private string title = "Post-Quantum Document Signing System";
}