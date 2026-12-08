using Microsoft.Maui.Graphics;
using System.Collections.Generic;
using System.ComponentModel;
using System.Runtime.CompilerServices;

namespace MAUI_MIBUS_UTS;

public class RutaInfo
{
	public string NumeroRuta { get; set; } = string.Empty;

	public string Duracion { get; set; } = string.Empty;

	public string Etiqueta { get; set; } = string.Empty;

	public string SubtituloZona { get; set; } = string.Empty;

	public Color ColorDistintivo { get; set; } = Colors.OrangeRed;

	public List<ParadaInfo> Paradas { get; set; } = new List<ParadaInfo>();

	public string Nombre { get; set; } = string.Empty;

	public string Salida { get; set; } = string.Empty;

	public string Llegada { get; set; } = string.Empty;

	public string Imagen { get; set; } = string.Empty;
}

public class RutaItem : RutaInfo, INotifyPropertyChanged
{
	private bool _monitorear;

	private Color _fondoTarjeta = Color.FromArgb("#F7F8FA");

	private Color _bordeTarjeta = Colors.Transparent;

	public int Id { get; set; }

	public string Origen { get; set; } = string.Empty;

	public string ImagenCroquis { get; set; } = string.Empty;

	public bool Monitorear
	{
		get
		{
			return _monitorear;
		}
		set
		{
			_monitorear = value;
			OnPropertyChanged("Monitorear");
		}
	}

	public Color FondoTarjeta
	{
		get
		{
			return _fondoTarjeta;
		}
		set
		{
			_fondoTarjeta = value;
			OnPropertyChanged("FondoTarjeta");
		}
	}

	public Color BordeTarjeta
	{
		get
		{
			return _bordeTarjeta;
		}
		set
		{
			_bordeTarjeta = value;
			OnPropertyChanged("BordeTarjeta");
		}
	}

	public event PropertyChangedEventHandler? PropertyChanged;

	protected void OnPropertyChanged([CallerMemberName] string? name = null)
	{
		PropertyChanged?.Invoke(this, new PropertyChangedEventArgs(name));
	}
}

public class ParadaInfo
{
	public string Nombre { get; set; } = string.Empty;

	public string Zona { get; set; } = string.Empty;

	public string Referencias { get; set; } = string.Empty;

	public string Hora { get; set; } = string.Empty;

	public string DetalleTiempo { get; set; } = string.Empty;

	public bool EsTuParada { get; set; }
}
