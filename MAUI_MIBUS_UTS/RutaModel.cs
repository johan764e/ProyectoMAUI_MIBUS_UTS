using System.ComponentModel;
using System.Runtime.CompilerServices;

namespace TuProyecto.Models
{
    public class RutaModel : INotifyPropertyChanged
    {
        public string Nombre { get; set; }
        public string Imagen { get; set; }
        public string HoraSalida { get; set; }
        public string HoraLlegada { get; set; }
        public string Recorrido { get; set; }

        private bool _estaMonitoreada;
        public bool EstaMonitoreada
        {
            get => _estaMonitoreada;
            set
            {
                if (_estaMonitoreada != value)
                {
                    _estaMonitoreada = value;
                    OnPropertyChanged();
                }
            }
        }

        public event PropertyChangedEventHandler PropertyChanged;
        protected void OnPropertyChanged([CallerMemberName] string propertyName = null)
        {
            PropertyChanged?.Invoke(this, new PropertyChangedEventArgs(propertyName));
        }
    }
}