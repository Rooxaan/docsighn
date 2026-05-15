using System.Windows;
using DocSignSystem.UI.ViewModels;

namespace DocSignSystem.UI.Views;

public partial class MainWindow : Window
{
    public MainWindow()
    {
        DataContext = new MainViewModel();
    }
}