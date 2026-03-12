using System.Collections.ObjectModel;
using Newtonsoft.Json;
using System.IO;
using System.Windows;
using lab_rab4_1_RomanovskyA.I._BPI_23_02.Model;
using lab_rab4_1_RomanovskyA.I._BPI_23_02.Helper;

namespace lab_rab4_1_RomanovskyA.I._BPI_23_02.ViewModel
{
    public class PersonViewModel
    {
        readonly string path = @"C:\Users\Student\Desktop\РАИ БПИ-23-02\lab_rab4_1_RomanovskyA.I._BPI-23-02\lab_rab4_1_RomanovskyA.I._BPI-23-02\Data\PersonData.json";

        public ObservableCollection<Person> ListPerson { get; set; }
        public ObservableCollection<PersonDPO> ListPersonDPO { get; set; } = new ObservableCollection<PersonDPO>();

        public PersonDPO SelectedPersonDPO { get; set; }

        public PersonViewModel()
        {
            ListPerson = LoadPerson();
            RoleViewModel vmRole = new RoleViewModel();
            ObservableCollection<Role> roles = vmRole.ListRole;

            foreach (var person in ListPerson)
            {
                string roleName = roles.FirstOrDefault(r => r.Id == person.RoleId)?.NameRole ?? "Неизвестно";
                ListPersonDPO.Add(new PersonDPO
                {
                    Id = person.Id,
                    FirstName = person.FirstName,
                    LastName = person.LastName,
                    Birthday = person.Birthday,
                    Role = roleName
                });
            }
        }

        private RelayCommand _deletePerson;
        public RelayCommand DeletePerson => _deletePerson ?? (_deletePerson = new RelayCommand(obj =>
        {
            if (SelectedPersonDPO != null)
            {
                var person = ListPerson.FirstOrDefault(p => p.Id == SelectedPersonDPO.Id);
                if (person != null)
                {
                    ListPerson.Remove(person);
                    ListPersonDPO.Remove(SelectedPersonDPO);
                    SavePerson();
                }
            }
        }, (obj) => SelectedPersonDPO != null));

        private RelayCommand _addPerson;
        public RelayCommand AddPerson => _addPerson ?? (_addPerson = new RelayCommand(obj =>
        {
            View.WindowNewEmployee win = new View.WindowNewEmployee();

            if (win.ShowDialog() == true)
            {
                int newId = ListPerson.Count > 0 ? ListPerson.Max(p => p.Id) + 1 : 1;

                string birthdayString = win.dpBirthday.SelectedDate?.ToString("dd.MM.yyyy") ?? "";

                int.TryParse(win.tbRole.Text, out int roleId);

                var newPerson = new Person
                {
                    Id = newId,
                    FirstName = win.tbFirstName.Text,
                    LastName = win.tbLastName.Text,
                    RoleId = roleId,
                    Birthday = birthdayString
                };

                ListPerson.Add(newPerson);

                RoleViewModel vmRole = new RoleViewModel();
                string roleName = vmRole.ListRole.FirstOrDefault(r => r.Id == roleId)?.NameRole ?? "Неизвестно";

                ListPersonDPO.Add(new PersonDPO
                {
                    Id = newId,
                    FirstName = newPerson.FirstName,
                    LastName = newPerson.LastName,
                    Role = roleName,
                    Birthday = newPerson.Birthday
                });

                SavePerson();
            }
        }));

        public ObservableCollection<Person> LoadPerson()
        {
            try
            {
                if (File.Exists(path))
                {
                    string json = File.ReadAllText(path);
                    return JsonConvert.DeserializeObject<ObservableCollection<Person>>(json) ?? new ObservableCollection<Person>();
                }
            }
            catch (Exception ex) { MessageBox.Show(ex.Message); }
            return new ObservableCollection<Person>();
        }

        public void SavePerson()
        {
            try
            {
                string json = JsonConvert.SerializeObject(ListPerson, Formatting.Indented);
                File.WriteAllText(path, json);
            }
            catch (Exception ex) { MessageBox.Show(ex.Message); }
        }
    }
}