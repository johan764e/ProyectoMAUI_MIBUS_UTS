using System;
using Microsoft.Maui.Controls;
using Microsoft.Maui.Controls.Xaml;

namespace MAUI_MIBUS_UTS;

[QueryProperty("Ruta", "ruta")]
public partial class RutaDetallePage : ContentPage
{
	private RutaInfo? ruta;

	public RutaInfo? Ruta
	{
		get
		{
			return ruta;
		}
		set
		{
			ruta = value;
			if (ruta != null)
			{
				lblNombre.Text = "Ruta " + ruta.Nombre;
				lblSalida.Text = ruta.Salida;
				lblLlegada.Text = ruta.Llegada;
				imgRuta.Source = ruta.Imagen;
			}
		}
	}

	public RutaDetallePage()
	{
		InitializeComponent();
	}

	private async void OnVolverClicked(object sender, EventArgs e)
	{
		await Shell.Current.GoToAsync("..");
	}

}
