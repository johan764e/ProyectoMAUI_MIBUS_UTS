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

        if (rutaSeleccionada is RutaItem rutaUts)
        {
            LblOrigenEnVivo.Text = rutaUts.Origen;
            ImgCroquisEnVivo.Source = rutaUts.ImagenCroquis;
            LblTituloCroquisEnVivo.Text = $"Ruta {rutaUts.NumeroRuta}";
            LblHorarioRuta.Text = $"{rutaUts.Etiqueta} · Llega 7:25 A.M.";
        }
        else
        {
            LblOrigenEnVivo.Text = rutaSeleccionada.Nombre;
            ImgCroquisEnVivo.Source = rutaSeleccionada.Imagen;
            LblTituloCroquisEnVivo.Text = $"Ruta {rutaSeleccionada.NumeroRuta}";
            LblHorarioRuta.Text = $"{rutaSeleccionada.Etiqueta} · Llega 7:25 A.M.";
        }

        var paradaDestacada = rutaSeleccionada.Paradas.FirstOrDefault(p => p.EsTuParada);
        if (paradaDestacada != null)
        {
            LblProximaParada.Text = $"Llega a {paradaDestacada.Nombre}";
        }

        LblTituloCamion.Text = $"Camión UTS · {rutaSeleccionada.NumeroRuta}";
        ListaParadasEnVivo.ItemsSource = rutaSeleccionada.Paradas;
        ListaLugaresEnVivo.ItemsSource = rutaSeleccionada.Paradas;
    }

    private void OnVerCroquisEnVivoClicked(object? sender, EventArgs e)
    {
        _croquisAmpliado = false;
        ImgCroquisEnVivo.WidthRequest = 420;
        BtnZoomEnVivo.Text = "🔍 Zoom +";
        CroquisEnVivoView.IsVisible = true;
    }

    private void OnZoomEnVivoClicked(object? sender, EventArgs e)
    {
        _croquisAmpliado = !_croquisAmpliado;
        ImgCroquisEnVivo.WidthRequest = _croquisAmpliado ? 820 : 420;
        BtnZoomEnVivo.Text = _croquisAmpliado ? "🔍 Zoom -" : "🔍 Zoom +";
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
        BtnCambiarVistaEnVivo.Text = _mostrandoMapa ? "📋 Ver lugares" : "🗺️ Ver mapa";
    }

    private async void OnDejarCompartirClicked(object? sender, EventArgs e)
    {
        await Navigation.PopAsync();
    }
}