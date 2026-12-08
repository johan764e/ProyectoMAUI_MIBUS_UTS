using System.ComponentModel;
using System.Runtime.CompilerServices;

namespace TuProyecto.Models;

public class RutaModel : INotifyPropertyChanged
{
	private bool _estaMonitoreada;

	public string Nombre { get; set; }

	public string Imagen { get; set; }

	public string HoraSalida { get; set; }

	public string HoraLlegada { get; set; }

	public string Recorrido { get; set; }

	public bool EstaMonitoreada
	{
		get
		{
			return _estaMonitoreada;
		}
		set
		{
			if (_estaMonitoreada != value)
			{
				_estaMonitoreada = value;
				OnPropertyChanged("EstaMonitoreada");
			}
		}
	}

	public event PropertyChangedEventHandler PropertyChanged;

	protected void OnPropertyChanged([CallerMemberName] string propertyName = null)
	{
		PropertyChanged?.Invoke(this, new PropertyChangedEventArgs(propertyName));
	}
}
