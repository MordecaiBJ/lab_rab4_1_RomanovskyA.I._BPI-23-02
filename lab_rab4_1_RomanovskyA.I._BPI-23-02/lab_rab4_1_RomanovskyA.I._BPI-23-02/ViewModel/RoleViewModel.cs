using System;
using System.Collections.ObjectModel;
using System.ComponentModel;
using System.IO;
using System.Linq;
using System.Runtime.CompilerServices;
using System.Windows;
using Newtonsoft.Json;
using lab_rab4_1_RomanovskyA.I._BPI_23_02.Model;
using lab_rab4_1_RomanovskyA.I._BPI_23_02.View;
using lab_rab4_1_RomanovskyA.I._BPI_23_02.Helper;

namespace lab_rab4_1_RomanovskyA.I._BPI_23_02.ViewModel
{
    public class RoleViewModel : INotifyPropertyChanged
    {
        // ВНИМАНИЕ: Проверь, чтобы путь к файлу был правильным для твоего ПК!
        readonly string path = @"C:\Users\Student\Desktop\РАИ БПИ-23-02\lab_rab4_1_RomanovskyA.I._BPI-23-02\lab_rab4_1_RomanovskyA.I._BPI-23-02\Data\RoleData.json";

        public ObservableCollection<Role> ListRole { get; set; } = new ObservableCollection<Role>();

        private Role _selectedRole;
        public Role SelectedRole
        {
            get { return _selectedRole; }
            set
            {
                _selectedRole = value;
                OnPropertyChanged("SelectedRole");
            }
        }

        public RoleViewModel()
        {
            ListRole = LoadRole();
        }

        #region Commands

        private RelayCommand _addRole;
        public RelayCommand AddRole
        {
            get
            {
                return _addRole ?? (_addRole = new RelayCommand(obj =>
                {
                    WindowNewRole wnRole = new WindowNewRole { Title = "Новая должность" };
                    int maxIdRole = MaxId() + 1;
                    Role role = new Role { Id = maxIdRole };
                    wnRole.DataContext = role;

                    if (wnRole.ShowDialog() == true)
                    {
                        ListRole.Add(role);
                        SaveChanges(ListRole);
                    }
                }));
            }
        }

        private RelayCommand _editRole;
        public RelayCommand EditRole
        {
            get
            {
                return _editRole ?? (_editRole = new RelayCommand(obj =>
                {
                    WindowNewRole wnRole = new WindowNewRole { Title = "Редактирование" };
                    Role role = SelectedRole;
                    var tempRole = new Role { Id = role.Id, NameRole = role.NameRole };
                    wnRole.DataContext = tempRole;

                    if (wnRole.ShowDialog() == true)
                    {
                        role.NameRole = tempRole.NameRole;
                        SaveChanges(ListRole);
                    }
                }, (obj) => SelectedRole != null));
            }
        }

        private RelayCommand _deleteRole;
        public RelayCommand DeleteRole
        {
            get
            {
                return _deleteRole ?? (_deleteRole = new RelayCommand(obj =>
                {
                    Role role = SelectedRole;
                    MessageBoxResult result = MessageBox.Show("Удалить: " + role.NameRole,
                        "Предупреждение", MessageBoxButton.OKCancel, MessageBoxImage.Warning);
                    if (result == MessageBoxResult.OK)
                    {
                        ListRole.Remove(role);
                        SaveChanges(ListRole);
                    }
                }, (obj) => SelectedRole != null));
            }
        }

        #endregion

        public ObservableCollection<Role> LoadRole()
        {
            try
            {
                if (File.Exists(path))
                {
                    string json = File.ReadAllText(path);
                    return JsonConvert.DeserializeObject<ObservableCollection<Role>>(json) ?? new ObservableCollection<Role>();
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("Ошибка чтения: " + ex.Message);
            }
            return new ObservableCollection<Role>();
        }

        public int MaxId()
        {
            return ListRole.Count > 0 ? ListRole.Max(r => r.Id) : 0;
        }

        private void SaveChanges(ObservableCollection<Role> listRole)
        {
            try
            {
                string json = JsonConvert.SerializeObject(listRole, Formatting.Indented);
                File.WriteAllText(path, json);
            }
            catch (Exception ex)
            {
                MessageBox.Show("Ошибка сохранения: " + ex.Message);
            }
        }

        public event PropertyChangedEventHandler PropertyChanged;
        protected virtual void OnPropertyChanged([CallerMemberName] string propertyName = "")
        {
            PropertyChanged?.Invoke(this, new PropertyChangedEventArgs(propertyName));
        }
    }
}