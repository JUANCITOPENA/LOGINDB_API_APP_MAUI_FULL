using System.ComponentModel;
using System.Runtime.CompilerServices;

namespace LoginApp.ViewModels
{
    public class MenuViewModel : INotifyPropertyChanged
    {
        private string _usuario;
        private string _rol;

        public string Usuario { get => _usuario; set { _usuario = value; OnPropertyChanged(); } }
        public string Rol { get => _rol; set { _rol = value; OnPropertyChanged(); } }

        public MenuViewModel(string usuario, string rol)
        {
            Usuario = usuario;
            Rol = rol;
        }

        public event PropertyChangedEventHandler? PropertyChanged;
        void OnPropertyChanged([CallerMemberName] string name = "") => PropertyChanged?.Invoke(this, new PropertyChangedEventArgs(name));
    }
}
