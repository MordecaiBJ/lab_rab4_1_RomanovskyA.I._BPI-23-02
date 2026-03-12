using System.Windows;

namespace lab_rab4_1_RomanovskyA.I._BPI_23_02.View
{
    public partial class WindowNewRole : Window
    {
        public WindowNewRole()
        {
            InitializeComponent();
        }

        private void btnSave_Click(object sender, RoutedEventArgs e)
        {
            // Закрываем окно и возвращаем результат "true"
            this.DialogResult = true;
        }
    }
}