using lab_rab4_1_RomanovskyA.I._BPI_23_02.View;
using lab_rab4_1_RomanovskyA.I._BPI_23_02.Helper;

namespace lab_rab4_1_RomanovskyA.I._BPI_23_02.ViewModel
{
    public class MainViewModel
    {
        private RelayCommand _employeeCommand;
        public RelayCommand EmployeeCommand => _employeeCommand ?? (_employeeCommand = new RelayCommand(obj =>
        {
            WindowEmployee win = new WindowEmployee();
            win.Show();
        }));
        private RelayCommand _roleCommand;
        public RelayCommand RoleCommand => _roleCommand ?? (_roleCommand = new RelayCommand(obj =>
        {
            WindowRole win = new WindowRole();
            win.Show();
        }));
    }
}
