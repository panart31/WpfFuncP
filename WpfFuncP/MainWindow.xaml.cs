using System.Windows;

namespace WpfFuncP
{
    public partial class MainWindow : Window
    {
        public MainWindow()
        {
            InitializeComponent();
            DataContext = new MainViewModelCT();
        }
    }
}