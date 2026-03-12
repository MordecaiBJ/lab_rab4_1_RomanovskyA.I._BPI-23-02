using System;
using System.ComponentModel;
using System.Runtime.CompilerServices;

namespace lab_rab4_1_RomanovskyA.I._BPI_23_02.Model
{
    public class Role : INotifyPropertyChanged
    {
        public int Id { get; set; }

        private string _nameRole;
        public string NameRole
        {
            get { return _nameRole; }
            set
            {
                _nameRole = value;
                OnPropertyChanged("NameRole");
            }
        }

        public Role ShallowCopy()
        {
            return (Role)this.MemberwiseClone();
        }

        public event PropertyChangedEventHandler PropertyChanged;
        protected virtual void OnPropertyChanged([CallerMemberName] string propertyName = "")
        {
            PropertyChanged?.Invoke(this, new PropertyChangedEventArgs(propertyName));
        }
    }
}