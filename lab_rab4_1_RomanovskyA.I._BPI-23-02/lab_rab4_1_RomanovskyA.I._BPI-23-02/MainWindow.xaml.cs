using lab_rab4_1_RomanovskyA.I._BPI_23_02.View;
using lab_rab4_1_RomanovskyA.I._BPI_23_02.ViewModel;
using System.Windows;

namespace lab_rab4_1_RomanovskyA.I._BPI_23_02
{
    public partial class MainWindow : Window
    {
        public MainWindow()
        {
            InitializeComponent();
            DataContext = new MainViewModel();
        }
    }
}