using System.Windows;

namespace lab_rab4_1_RomanovskyA.I._BPI_23_02.View
{
    public partial class WindowNewEmployee : Window
    {
        public WindowNewEmployee() { InitializeComponent(); }
        private void btnSave_Click(object sender, RoutedEventArgs e)
        {
            this.DialogResult = true; // Это заставит ShowDialog() вернуть true
        }
    }
}
