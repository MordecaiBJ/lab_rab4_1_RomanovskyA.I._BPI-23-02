using System.Windows;

namespace lab_rab4_1_RomanovskyA.I._BPI_23_02.View
{
    public partial class WindowEmployee : Window
    {
        public WindowEmployee()
        {
            InitializeComponent();
            // Подключаем ViewModel к этому Окну
            this.DataContext = new lab_rab4_1_RomanovskyA.I._BPI_23_02.ViewModel.PersonViewModel();
        }
    }
}