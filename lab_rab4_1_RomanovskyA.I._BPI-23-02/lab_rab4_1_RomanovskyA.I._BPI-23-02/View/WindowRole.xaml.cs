using System.Windows;

namespace lab_rab4_1_RomanovskyA.I._BPI_23_02.View
{
    public partial class WindowRole : Window
    {
        public WindowRole()
        {
            InitializeComponent();
            this.DataContext = new lab_rab4_1_RomanovskyA.I._BPI_23_02.ViewModel.RoleViewModel();
        }

        private void Button_Click(object sender, RoutedEventArgs e)
        {
            this.Close();
        }
    }
}