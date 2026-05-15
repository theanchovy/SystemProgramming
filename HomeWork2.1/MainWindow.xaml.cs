using System.Text;
using System.Windows;
using System.Windows.Controls;
using HomeWork2._1.ViewModel;

namespace HomeWork2._1;

/// <summary>
/// Interaction logic for MainWindow.xaml
/// </summary>
public partial class MainWindow : Window
{
    public MainWindow()
    {
        InitializeComponent();
        DataContext = new MainViewModel();
    }
}