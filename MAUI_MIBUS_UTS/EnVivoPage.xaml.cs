using System;
using System.Linq;
using Microsoft.Maui.Controls;
using Microsoft.Maui.Controls.Xaml;

namespace MAUI_MIBUS_UTS;

public partial class EnVivoPage : ContentPage
{
	private bool _mostrandoMapa = true;

	private bool _croquisAmpliado = false;

	public EnVivoPage(RutaInfo rutaSeleccionada)
	{
		InitializeComponent();
		MapaEnVivoView.Drawable = new MapaSimulado
		{
			ModoEnVivo = true,
			ColorRuta = rutaSeleccionada.ColorDistintivo
		};
		if (rutaSeleccionada is RutaItem rutaItem)
		{
			LblOrigenEnVivo.Text = rutaItem.Origen;
			ImgCroquisEnVivo.Source = rutaItem.ImagenCroquis;
			LblTituloCroquisEnVivo.Text = "Ruta " + rutaItem.NumeroRuta;
			LblHorarioRuta.Text = rutaItem.Etiqueta + " · Llega 7:25 A.M.";
		}
		else
		{
			LblOrigenEnVivo.Text = rutaSeleccionada.Nombre;
			ImgCroquisEnVivo.Source = rutaSeleccionada.Imagen;
			LblTituloCroquisEnVivo.Text = "Ruta " + rutaSeleccionada.NumeroRuta;
			LblHorarioRuta.Text = rutaSeleccionada.Etiqueta + " · Llega 7:25 A.M.";
		}
		ParadaInfo paradaInfo = rutaSeleccionada.Paradas.FirstOrDefault((ParadaInfo p) => p.EsTuParada);
		if (paradaInfo != null)
		{
			LblProximaParada.Text = "Llega a " + paradaInfo.Nombre;
		}
		LblTituloCamion.Text = "Camión UTS · " + rutaSeleccionada.NumeroRuta;
		ListaParadasEnVivo.ItemsSource = rutaSeleccionada.Paradas;
		ListaLugaresEnVivo.ItemsSource = rutaSeleccionada.Paradas;
	}

	private void OnVerCroquisEnVivoClicked(object? sender, EventArgs e)
	{
		_croquisAmpliado = false;
		ImgCroquisEnVivo.WidthRequest = 420.0;
		BtnZoomEnVivo.Text = "\ud83d\udd0d Zoom +";
		CroquisEnVivoView.IsVisible = true;
	}

	private void OnZoomEnVivoClicked(object? sender, EventArgs e)
	{
		_croquisAmpliado = !_croquisAmpliado;
		ImgCroquisEnVivo.WidthRequest = (_croquisAmpliado ? 820 : 420);
		BtnZoomEnVivo.Text = (_croquisAmpliado ? "\ud83d\udd0d Zoom -" : "\ud83d\udd0d Zoom +");
	}

	private void OnCerrarCroquisEnVivoClicked(object? sender, EventArgs e)
	{
		CroquisEnVivoView.IsVisible = false;
	}

	private void OnCambiarVistaEnVivoClicked(object? sender, EventArgs e)
	{
		_mostrandoMapa = !_mostrandoMapa;
		MapaEnVivoView.IsVisible = _mostrandoMapa;
		LugaresEnVivoView.IsVisible = !_mostrandoMapa;
		BtnCambiarVistaEnVivo.Text = (_mostrandoMapa ? "\ud83d\udccb Ver lugares" : "\ud83d\uddfa\ufe0f Ver mapa");
	}

	private async void OnDejarCompartirClicked(object? sender, EventArgs e)
	{
		await Navigation.PopAsync();
	}

}
