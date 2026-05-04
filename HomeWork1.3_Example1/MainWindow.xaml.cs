using System.Diagnostics;
using System.Text;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Data;
using System.Windows.Documents;
using System.Windows.Input;
using System.Windows.Media;
using System.Windows.Media.Imaging;
using System.Windows.Navigation;
using System.Windows.Shapes;

namespace HomeWork1._3_Example1
{
    /// <summary>
    /// Interaction logic for MainWindow.xaml
    /// </summary>
    public partial class MainWindow : Window
    {
        private Process? _process;
        public MainWindow()
        {
            InitializeComponent();
        }

        private void CreateProcess_Click(object sender, RoutedEventArgs e)
        {
            _process = Process.Start("C:\\Users\\Сергей\\source\\repos\\SystemProgramming\\HomeWork1.3_Example2\\bin\\Debug\\net8.0-windows\\HomeWork1.3_Example2.exe");
        }

        private void KillProcess_Click(object sender, RoutedEventArgs e)
        {
            _process?.Kill();
        }
    }

}