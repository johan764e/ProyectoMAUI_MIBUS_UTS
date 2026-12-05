using System.Collections.ObjectModel;
using System.ComponentModel;
using System.Runtime.CompilerServices;

namespace MAUI_MIBUS_UTS;

public partial class MainPage : ContentPage
{
    private bool _mostrandoMapa = true;
    private bool _croquisAmpliado = false;
    private readonly MapaSimulado _mapaDrawable;
    private readonly List<RutaItem> _todasLasRutas;
    private readonly ObservableCollection<RutaItem> _rutasVisibles = new();
    private RutaItem _rutaActual = null!;

    public MainPage()
    {
        InitializeComponent();

        _mapaDrawable = new MapaSimulado { ModoEnVivo = false };
        MapaView.Drawable = _mapaDrawable;

        _todasLasRutas = CrearTodasLasRutasUTS();
        ListaTodasLasRutas.ItemsSource = _todasLasRutas;
        SelectorRutasCollection.ItemsSource = _rutasVisibles;

        ActualizarRutasMonitoreadas();
        SeleccionarRuta(_rutasVisibles.First());
    }

    private List<RutaItem> CrearTodasLasRutasUTS()
    {
        return new List<RutaItem>
        {
            new RutaItem
            {
                NumeroRuta = "Cajeme",
                Origen = "C. Norte (Ley Express)",
                Duracion = "40 min",
                Etiqueta = "Sale 6:45 A.M.",
                SubtituloZona = "Llegada a cada zona · Ruta Cajeme (Llega 7:25 A.M.)",
                ImagenCroquis = "ruta_cajeme.png",
                ColorDistintivo = Color.FromArgb("#007A53"),
                Monitorear = true,
                Paradas = new List<ParadaInfo>
                {
                    new() { Nombre = "C. Norte (Ley Express)", Zona = "Punto de partida", Referencias = "Salida desde Ley Express", Hora = "6:45", DetalleTiempo = "Aquí subes" },
                    new() { Nombre = "Calle Jalisco", Zona = "Tramo Norte-Sur", Referencias = "Recorrido sobre Calle Jalisco", Hora = "6:58", DetalleTiempo = "+13 min" },
                    new() { Nombre = "Blvd. Las Palmas", Zona = "Zona Sur", Referencias = "Incorporación hacia el poniente", Hora = "7:10", DetalleTiempo = "+25 min", EsTuParada = true },
                    new() { Nombre = "Norman E. Borlaug", Zona = "Acceso UTS", Referencias = "Tramo directo hacia la universidad", Hora = "7:18", DetalleTiempo = "+33 min" },
                    new() { Nombre = "UTS", Zona = "Zona Universitaria", Referencias = "Entrada principal UTS", Hora = "7:25", DetalleTiempo = "+40 min" }
                }
            },
            new RutaItem
            {
                NumeroRuta = "Central de Autobuses",
                Origen = "Central de Autobuses",
                Duracion = "35 min",
                Etiqueta = "Sale 6:50 A.M.",
                SubtituloZona = "Llegada a cada zona · Central de Autobuses (Llega 7:25 A.M.)",
                ImagenCroquis = "ruta_central_autobuses.png",
                ColorDistintivo = Color.FromArgb("#D34E18"),
                Monitorear = true,
                Paradas = new List<ParadaInfo>
                {
                    new() { Nombre = "Central de Autobuses", Zona = "Calle 200", Referencias = "Salida frente a Central / Monte de Piedad", Hora = "6:50", DetalleTiempo = "Aquí subes" },
                    new() { Nombre = "C. Baca Calderón y Ramón Guzmán", Zona = "Zona Centro", Referencias = "Baja por Ramón Guzmán hasta la 300", Hora = "7:00", DetalleTiempo = "+10 min" },
                    new() { Nombre = "Calle 300 y Michoacán", Zona = "Zona Sur", Referencias = "Vuelta por 300 y toma Michoacán", Hora = "7:10", DetalleTiempo = "+20 min", EsTuParada = true },
                    new() { Nombre = "Calle 400 y Norman E. Borlaug", Zona = "Acceso Sur", Referencias = "Toma Calle 400 hacia Borlaug", Hora = "7:18", DetalleTiempo = "+28 min" },
                    new() { Nombre = "UTS", Zona = "Zona Universitaria", Referencias = "Entrada principal UTS", Hora = "7:25", DetalleTiempo = "+35 min" }
                }
            },
            new RutaItem
            {
                NumeroRuta = "Fundición",
                Origen = "Fundición (Gasolinera)",
                Duracion = "60 min",
                Etiqueta = "Sale 6:25 A.M.",
                SubtituloZona = "Llegada a cada zona · Ruta Fundición (Llega 7:25 A.M.)",
                ImagenCroquis = "ruta_fundicion.png",
                ColorDistintivo = Color.FromArgb("#2F6FED"),
                Monitorear = true,
                Paradas = new List<ParadaInfo>
                {
                    new() { Nombre = "Fundición (Gasolinera)", Zona = "Punto de partida", Referencias = "Salida desde Gasolinera Fundición", Hora = "6:25", DetalleTiempo = "Aquí subes" },
                    new() { Nombre = "Carretera Internacional", Zona = "Tramo Carretero", Referencias = "Trayecto rumbo a Ciudad Obregón", Hora = "6:50", DetalleTiempo = "+25 min" },
                    new() { Nombre = "Calle 200", Zona = "Entronque Sur", Referencias = "Incorporación hacia Norman E. Borlaug", Hora = "7:12", DetalleTiempo = "+47 min", EsTuParada = true },
                    new() { Nombre = "Calle Dr. Norman E. Borlaug", Zona = "Acceso UTS", Referencias = "Tramo final directo a UTS", Hora = "7:18", DetalleTiempo = "+53 min" },
                    new() { Nombre = "UTS", Zona = "Zona Universitaria", Referencias = "Entrada principal UTS", Hora = "7:25", DetalleTiempo = "+60 min" }
                }
            },
            new RutaItem
            {
                NumeroRuta = "Miravalle",
                Origen = "Plaza Benito Juárez",
                Duracion = "55 min",
                Etiqueta = "Sale 6:30 A.M.",
                SubtituloZona = "Llegada a cada zona · Ruta Miravalle (Llega 7:25 A.M.)",
                ImagenCroquis = "ruta_miravalle.png",
                ColorDistintivo = Color.FromArgb("#6639BA"),
                Monitorear = false,
                Paradas = new List<ParadaInfo>
                {
                    new() { Nombre = "Plaza Benito Juárez", Zona = "A un costado del Teatro", Referencias = "Punto de salida hacia C. Internacional", Hora = "6:30", DetalleTiempo = "Aquí subes" },
                    new() { Nombre = "C. Internacional y Paseo Miravalle", Zona = "Zona Oriente", Referencias = "Recorre todo Paseo Miravalle", Hora = "6:50", DetalleTiempo = "+20 min" },
                    new() { Nombre = "Paseo Las Palmas", Zona = "Zona Sur", Referencias = "Entronque hacia Norman E. Borlaug", Hora = "7:08", DetalleTiempo = "+38 min", EsTuParada = true },
                    new() { Nombre = "Norman E. Borlaug", Zona = "Acceso UTS", Referencias = "Tramo directo a la universidad", Hora = "7:18", DetalleTiempo = "+48 min" },
                    new() { Nombre = "UTS", Zona = "Zona Universitaria", Referencias = "Entrada principal UTS", Hora = "7:25", DetalleTiempo = "+55 min" }
                }
            },
            new RutaItem
            {
                NumeroRuta = "Oscar Russo Vogel",
                Origen = "Teatro Dr. Oscar Russo Vogel",
                Duracion = "25 min",
                Etiqueta = "Sale 7:00 A.M.",
                SubtituloZona = "Llegada a cada zona · Oscar Russo Vogel (Llega 7:25 A.M.)",
                ImagenCroquis = "ruta_oscar_russo_vogel.png",
                ColorDistintivo = Color.FromArgb("#0E7490"),
                Monitorear = false,
                Paradas = new List<ParadaInfo>
                {
                    new() { Nombre = "Teatro Dr. Oscar Russo Vogel", Zona = "Calle 200", Referencias = "Salida frente al teatro", Hora = "7:00", DetalleTiempo = "Aquí subes" },
                    new() { Nombre = "Calle 200 y Jalisco", Zona = "Zona Centro", Referencias = "Toma Calle Jalisco hacia el sur", Hora = "7:06", DetalleTiempo = "+6 min" },
                    new() { Nombre = "Obrero Mundial", Zona = "Conexión Sur", Referencias = "Cruza hacia Norman E. Borlaug", Hora = "7:14", DetalleTiempo = "+14 min", EsTuParada = true },
                    new() { Nombre = "Norman E. Borlaug", Zona = "Acceso UTS", Referencias = "Tramo directo a la universidad", Hora = "7:20", DetalleTiempo = "+20 min" },
                    new() { Nombre = "UTS", Zona = "Zona Universitaria", Referencias = "Entrada principal UTS", Hora = "7:25", DetalleTiempo = "+25 min" }
                }
            },
            new RutaItem
            {
                NumeroRuta = "Providencia",
                Origen = "Providencia (Gasolinera)",
                Duracion = "50 min",
                Etiqueta = "Sale 6:35 A.M.",
                SubtituloZona = "Llegada a cada zona · Ruta Providencia (Llega 7:25 A.M.)",
                ImagenCroquis = "ruta_providencia.png",
                ColorDistintivo = Color.FromArgb("#B45309"),
                Monitorear = false,
                Paradas = new List<ParadaInfo>
                {
                    new() { Nombre = "Providencia (Gasolinera)", Zona = "Comisaría Providencia", Referencias = "Sale por Kino hacia Calle 200", Hora = "6:35", DetalleTiempo = "Aquí subes" },
                    new() { Nombre = "Calle 200 y SAT", Zona = "Zona Poniente", Referencias = "Pasa por SAT y toma Blvd. Las Torres", Hora = "6:52", DetalleTiempo = "+17 min" },
                    new() { Nombre = "Calle 300 y Michoacán", Zona = "Zona Sur", Referencias = "Baja por Michoacán hasta la 400", Hora = "7:06", DetalleTiempo = "+31 min", EsTuParada = true },
                    new() { Nombre = "Calle 400 y Norman E. Borlaug", Zona = "Acceso Sur", Referencias = "Incorporación a Borlaug rumbo a UTS", Hora = "7:16", DetalleTiempo = "+41 min" },
                    new() { Nombre = "UTS", Zona = "Zona Universitaria", Referencias = "Entrada principal UTS", Hora = "7:25", DetalleTiempo = "+50 min" }
                }
            },
            new RutaItem
            {
                NumeroRuta = "Pueblo Yaqui",
                Origen = "Pueblo Yaqui",
                Duracion = "35 min",
                Etiqueta = "Sale 6:50 A.M.",
                SubtituloZona = "Llegada a cada zona · Pueblo Yaqui (Llega 7:25 A.M.)",
                ImagenCroquis = "ruta_pueblo_yaqui.png",
                ColorDistintivo = Color.FromArgb("#15803D"),
                Monitorear = false,
                Paradas = new List<ParadaInfo>
                {
                    new() { Nombre = "Pueblo Yaqui", Zona = "Punto de partida", Referencias = "Salida desde Pueblo Yaqui", Hora = "6:50", DetalleTiempo = "Aquí subes" },
                    new() { Nombre = "Calle 900", Zona = "Valle del Yaqui", Referencias = "Trayecto sobre Calle 900", Hora = "7:00", DetalleTiempo = "+10 min" },
                    new() { Nombre = "Calle 600", Zona = "Entronque Sur", Referencias = "Incorporación hacia Norman E. Borlaug", Hora = "7:12", DetalleTiempo = "+22 min", EsTuParada = true },
                    new() { Nombre = "Norman E. Borlaug", Zona = "Acceso UTS", Referencias = "Subida directa hacia UTS", Hora = "7:19", DetalleTiempo = "+29 min" },
                    new() { Nombre = "UTS", Zona = "Zona Universitaria", Referencias = "Entrada principal UTS", Hora = "7:25", DetalleTiempo = "+35 min" }
                }
            },
            new RutaItem
            {
                NumeroRuta = "San Ignacio y Pueblo Yaqui",
                Origen = "San Ignacio Río Muerto",
                Duracion = "70 min",
                Etiqueta = "Sale 6:15 A.M.",
                SubtituloZona = "Llegada a cada zona · San Ignacio y Pueblo Yaqui (Llega 7:25 A.M.)",
                ImagenCroquis = "ruta_san_ignacio_pueblo_yaqui.png",
                ColorDistintivo = Color.FromArgb("#BE123C"),
                Monitorear = false,
                Paradas = new List<ParadaInfo>
                {
                    new() { Nombre = "San Ignacio Río Muerto", Zona = "Punto de partida", Referencias = "Salida puntual 6:15 A.M.", Hora = "6:15", DetalleTiempo = "Aquí subes" },
                    new() { Nombre = "Campo 77, Pueblo Yaqui", Zona = "Valle del Yaqui", Referencias = "Parada en Campo 77 y Pueblo Yaqui", Hora = "6:40", DetalleTiempo = "+25 min" },
                    new() { Nombre = "Campo 5", Zona = "Valle del Yaqui", Referencias = "Paso por Campo 5", Hora = "7:00", DetalleTiempo = "+45 min", EsTuParada = true },
                    new() { Nombre = "Guadalupe Victoria (Calle 600)", Zona = "Entronque Sur", Referencias = "Sobre Calle 600 hacia Norman E. Borlaug", Hora = "7:05", DetalleTiempo = "+50 min" },
                    new() { Nombre = "UTS", Zona = "Zona Universitaria", Referencias = "Entrada principal UTS", Hora = "7:25", DetalleTiempo = "+70 min" }
                }
            },
            new RutaItem
            {
                NumeroRuta = "Urbi Villa",
                Origen = "Parque Urbi Villa del Rey I",
                Duracion = "45 min",
                Etiqueta = "Sale 6:40 A.M.",
                SubtituloZona = "Llegada a cada zona · Ruta Urbi Villa (Llega 7:25 A.M.)",
                ImagenCroquis = "ruta_urbi_villa.png",
                ColorDistintivo = Color.FromArgb("#4338CA"),
                Monitorear = false,
                Paradas = new List<ParadaInfo>
                {
                    new() { Nombre = "Parque Urbi Villa del Rey I", Zona = "Blvd. Colonial", Referencias = "Antonio Caso - Montecarlo - Calle 200", Hora = "6:40", DetalleTiempo = "Aquí subes" },
                    new() { Nombre = "Blvd. Justo Sierra y Las Torres", Zona = "Zona Poniente", Referencias = "Recorrido hacia Plaza 300", Hora = "6:55", DetalleTiempo = "+15 min" },
                    new() { Nombre = "Plaza 300 y Michoacán", Zona = "Zona Sur", Referencias = "Baja por Michoacán hacia la 400", Hora = "7:08", DetalleTiempo = "+28 min", EsTuParada = true },
                    new() { Nombre = "Calle 400 y Norman E. Borlaug", Zona = "Acceso Sur", Referencias = "Incorporación directa a Borlaug", Hora = "7:17", DetalleTiempo = "+37 min" },
                    new() { Nombre = "UTS", Zona = "Zona Universitaria", Referencias = "Entrada principal UTS", Hora = "7:25", DetalleTiempo = "+45 min" }
                }
            },
            new RutaItem
            {
                NumeroRuta = "Villa Bonita - Esperanza",
                Origen = "C. California (Blvd. Villa Bonita)",
                Duracion = "65 min",
                Etiqueta = "Sale 6:20 A.M.",
                SubtituloZona = "Llegada a cada zona · Villa Bonita - Esperanza (Llega 7:25 A.M.)",
                ImagenCroquis = "ruta_villa_bonita_esperanza.png",
                ColorDistintivo = Color.FromArgb("#0F766E"),
                Monitorear = false,
                Paradas = new List<ParadaInfo>
                {
                    new() { Nombre = "Blvd. Villa Bonita (C. California)", Zona = "Villa Bonita", Referencias = "Sale por C. California y C. Niños Héroes", Hora = "6:20", DetalleTiempo = "Aquí subes" },
                    new() { Nombre = "Esperanza", Zona = "Comisaría Esperanza", Referencias = "Toma Carretera Internacional hacia el sur", Hora = "6:35", DetalleTiempo = "+15 min" },
                    new() { Nombre = "Calle Jalisco y CTM", Zona = "Zona Oriente/Sur", Referencias = "Recorre Calle Jalisco y cruza CTM", Hora = "7:02", DetalleTiempo = "+42 min", EsTuParada = true },
                    new() { Nombre = "Norman E. Borlaug", Zona = "Acceso UTS", Referencias = "Tramo directo hacia la universidad", Hora = "7:16", DetalleTiempo = "+56 min" },
                    new() { Nombre = "UTS", Zona = "Zona Universitaria", Referencias = "Entrada principal UTS", Hora = "7:25", DetalleTiempo = "+65 min" }
                }
            },
            new RutaItem
            {
                NumeroRuta = "Villa Juárez - Tobarito",
                Origen = "Villa Juárez / Tobarito",
                Duracion = "55 min",
                Etiqueta = "Sale 6:30 A.M.",
                SubtituloZona = "Llegada a cada zona · Villa Juárez - Tobarito (Llega 7:25 A.M.)",
                ImagenCroquis = "ruta_villa_juarez_tobarito.png",
                ColorDistintivo = Color.FromArgb("#0369A1"),
                Monitorear = false,
                Paradas = new List<ParadaInfo>
                {
                    new() { Nombre = "Villa Juárez", Zona = "Punto de partida", Referencias = "Salida desde Villa Juárez", Hora = "6:30", DetalleTiempo = "Aquí subes" },
                    new() { Nombre = "Tobarito / Marte R. Gómez", Zona = "Valle del Yaqui", Referencias = "Paso por Tobarito rumbo al norte", Hora = "6:48", DetalleTiempo = "+18 min" },
                    new() { Nombre = "Calle 900 y Calle 600", Zona = "Entronque Sur", Referencias = "Incorporación hacia Norman E. Borlaug", Hora = "7:08", DetalleTiempo = "+38 min", EsTuParada = true },
                    new() { Nombre = "Norman E. Borlaug", Zona = "Acceso UTS", Referencias = "Tramo directo a la universidad", Hora = "7:18", DetalleTiempo = "+48 min" },
                    new() { Nombre = "UTS", Zona = "Zona Universitaria", Referencias = "Entrada principal UTS", Hora = "7:25", DetalleTiempo = "+55 min" }
                }
            }
        };
    }

    private void ActualizarRutasMonitoreadas()
    {
        var activas = _todasLasRutas.Where(r => r.Monitorear).ToList();

        if (activas.Count == 0)
        {
            _todasLasRutas[0].Monitorear = true;
            activas.Add(_todasLasRutas[0]);
        }

        _rutasVisibles.Clear();
        foreach (var r in activas)
        {
            _rutasVisibles.Add(r);
        }
    }

    private void SeleccionarRuta(RutaItem ruta)
    {
        _rutaActual = ruta;

        foreach (var item in _rutasVisibles)
        {
            bool seleccionada = item == ruta;
            item.FondoTarjeta = seleccionada ? Color.FromArgb("#FFF6F2") : Color.FromArgb("#F7F8FA");
            item.BordeTarjeta = seleccionada ? item.ColorDistintivo : Colors.Transparent;
        }

        LblOrigenRuta.Text = ruta.Origen;
        LblSubtituloZona.Text = ruta.SubtituloZona;
        LblTituloLugares.Text = $"Lugares por donde pasa · {ruta.NumeroRuta}";
        BtnElegirRuta.Text = $"Monitorear Ruta {ruta.NumeroRuta}";

        LblTituloCroquisFull.Text = $"Ruta {ruta.NumeroRuta}";
        ImgCroquisRuta.Source = ruta.ImagenCroquis;

        ListaParadas.ItemsSource = ruta.Paradas;
        ListaLugaresRecorrido.ItemsSource = ruta.Paradas;

        _mapaDrawable.ColorRuta = ruta.ColorDistintivo;
        MapaView.Invalidate();
    }

    private void OnTarjetaRutaTapped(object? sender, TappedEventArgs e)
    {
        if (e.Parameter is RutaItem ruta)
        {
            SeleccionarRuta(ruta);
        }
    }

    private void AbrirVisorCroquis(RutaItem ruta)
    {
        _croquisAmpliado = false;
        LblTituloCroquisFull.Text = $"Ruta {ruta.NumeroRuta}";
        ImgCroquisRuta.Source = ruta.ImagenCroquis;
        ImgCroquisRuta.WidthRequest = 420;
        BtnZoomCroquis.Text = "🔍 Zoom +";
        CroquisView.IsVisible = true;
    }

    private void OnVerCroquisClicked(object? sender, EventArgs e)
    {
        AbrirVisorCroquis(_rutaActual);
    }

    private void OnImagenModalTapped(object? sender, TappedEventArgs e)
    {
        if (e.Parameter is RutaItem ruta)
        {
            AbrirVisorCroquis(ruta);
        }
    }

    private void OnZoomCroquisClicked(object? sender, EventArgs e)
    {
        _croquisAmpliado = !_croquisAmpliado;
        ImgCroquisRuta.WidthRequest = _croquisAmpliado ? 820 : 420;
        BtnZoomCroquis.Text = _croquisAmpliado ? "🔍 Zoom -" : "🔍 Zoom +";
    }

    private void OnCerrarCroquisFullClicked(object? sender, EventArgs e)
    {
        CroquisView.IsVisible = false;
    }

    private void OnCambiarVistaClicked(object? sender, EventArgs e)
    {
        _mostrandoMapa = !_mostrandoMapa;
        MapaView.IsVisible = _mostrandoMapa;
        LugaresView.IsVisible = !_mostrandoMapa;
        BtnCambiarVista.Text = _mostrandoMapa ? "📋 Ver lugares" : "🗺️ Ver mapa";
    }

    private void OnAbrirTodasLasRutasClicked(object? sender, EventArgs e)
    {
        ModalTodasLasRutas.IsVisible = true;
    }

    private void OnCerrarTodasLasRutasClicked(object? sender, EventArgs e)
    {
        ModalTodasLasRutas.IsVisible = false;
    }

    private void OnAplicarSeleccionRutasClicked(object? sender, EventArgs e)
    {
        ActualizarRutasMonitoreadas();

        if (!_rutasVisibles.Contains(_rutaActual))
        {
            SeleccionarRuta(_rutasVisibles.First());
        }
        else
        {
            SeleccionarRuta(_rutaActual);
        }

        ModalTodasLasRutas.IsVisible = false;
    }

    private async void OnElegirRutaClicked(object? sender, EventArgs e)
    {
        await Navigation.PushAsync(new EnVivoPage(_rutaActual));
    }

    private async void OnEditarRutaClicked(object? sender, EventArgs e)
    {
        if (_rutaActual is null) return;

        string? nuevoNombre = await DisplayPromptAsync(
            "Editar ruta",
            "Nombre de la ruta:",
            "Siguiente",
            "Cancelar",
            initialValue: _rutaActual.NumeroRuta);

        if (string.IsNullOrWhiteSpace(nuevoNombre)) return;

        string? nuevaEtiqueta = await DisplayPromptAsync(
            "Editar horario",
            "Horario de salida:",
            "Guardar",
            "Cancelar",
            initialValue: _rutaActual.Etiqueta);

        _rutaActual.NumeroRuta = nuevoNombre.Trim();
        if (!string.IsNullOrWhiteSpace(nuevaEtiqueta))
        {
            _rutaActual.Etiqueta = nuevaEtiqueta.Trim();
        }

        bool editarCalles = await DisplayAlert(
            "Editar calles",
            "¿Deseas editar también el nombre de las calles del recorrido?",
            "Sí, editar calles",
            "No");

        if (editarCalles)
        {
            for (int i = 0; i < _rutaActual.Paradas.Count; i++)
            {
                string? nuevaCalle = await DisplayPromptAsync(
                    $"Calle {i + 1} de {_rutaActual.Paradas.Count}",
                    "Nombre de la calle:",
                    "Siguiente",
                    "Cancelar",
                    initialValue: _rutaActual.Paradas[i].Nombre);

                if (nuevaCalle is null) break;

                if (!string.IsNullOrWhiteSpace(nuevaCalle))
                {
                    _rutaActual.Paradas[i].Nombre = nuevaCalle.Trim();
                }
            }

            if (_rutaActual.Paradas.Count > 0)
            {
                _rutaActual.Origen = _rutaActual.Paradas[0].Nombre;
            }
        }

        ListaParadas.ItemsSource = null;
        ListaLugaresRecorrido.ItemsSource = null;
        ListaTodasLasRutas.ItemsSource = null;
        ListaTodasLasRutas.ItemsSource = _todasLasRutas;

        ActualizarRutasMonitoreadas();
        SeleccionarRuta(_rutaActual);
    }
    

    private async void OnEliminarRutaClicked(object? sender, EventArgs e)
    {
        if (_rutaActual is null) return;

        if (_todasLasRutas.Count <= 1)
        {
            await DisplayAlert("Aviso", "Debe quedar al menos una ruta disponible.", "OK");
            return;
        }

        bool confirmar = await DisplayAlert(
            "Eliminar ruta",
            $"¿Seguro que deseas eliminar la ruta {_rutaActual.NumeroRuta}?",
            "Eliminar",
            "Cancelar");

        if (confirmar)
        {
            _todasLasRutas.Remove(_rutaActual);

            ListaTodasLasRutas.ItemsSource = null;
            ListaTodasLasRutas.ItemsSource = _todasLasRutas;
            ActualizarRutasMonitoreadas();
            SeleccionarRuta(_rutasVisibles.First());
        }
    }

    private async void OnCrearRutaClicked(object? sender, EventArgs e)
    {
        string? nombre = await DisplayPromptAsync(
            "Nueva ruta",
            "Nombre de la ruta:",
            "Siguiente",
            "Cancelar");

        if (string.IsNullOrWhiteSpace(nombre)) return;

        string? horario = await DisplayPromptAsync(
            "Nueva ruta",
            "Horario de salida (ej. Sale 6:45 A.M.):",
            "Siguiente",
            "Cancelar",
            initialValue: "Sale 6:45 A.M.");

        if (string.IsNullOrWhiteSpace(horario)) return;

        string? duracion = await DisplayPromptAsync(
            "Nueva ruta",
            "Duración total (ej. 40 min):",
            "Siguiente",
            "Cancelar",
            initialValue: "40 min");

        if (string.IsNullOrWhiteSpace(duracion)) return;

        string? llegada = await DisplayPromptAsync(
            "Nueva ruta",
            "Hora de llegada a UTS (ej. 7:25 A.M.):",
            "Siguiente",
            "Cancelar",
            initialValue: "7:25 A.M.");

        if (string.IsNullOrWhiteSpace(llegada)) return;

        string? colorElegido = await DisplayActionSheet(
            "Color distintivo de la ruta",
            "Cancelar",
            null,
            "Verde (#007A53)",
            "Naranja (#D34E18)",
            "Azul (#2F6FED)",
            "Morado (#6639BA)");

        Color colorRuta = colorElegido switch
        {
            "Naranja (#D34E18)" => Color.FromArgb("#D34E18"),
            "Azul (#2F6FED)" => Color.FromArgb("#2F6FED"),
            "Morado (#6639BA)" => Color.FromArgb("#6639BA"),
            _ => Color.FromArgb("#007A53")
        };

        var paradas = new List<ParadaInfo>();
        bool agregarOtra = true;

        while (agregarOtra)
        {
            var parada = await PedirDatosParadaAsync(paradas.Count + 1);
            if (parada is not null)
            {
                paradas.Add(parada);
            }

            agregarOtra = await DisplayAlert(
                "Paradas de la ruta",
                $"Llevas {paradas.Count} parada(s) agregada(s). ¿Deseas agregar otra parada?",
                "Sí, agregar",
                "Finalizar ruta");
        }

        if (paradas.Count == 0)
        {
            paradas.Add(new ParadaInfo
            {
                Nombre = "Punto de partida",
                Zona = "Punto de partida",
                Referencias = "Salida de la ruta",
                Hora = "6:45",
                DetalleTiempo = "Aquí subes"
            });
            paradas.Add(new ParadaInfo
            {
                Nombre = "UTS",
                Zona = "Zona Universitaria",
                Referencias = "Entrada principal UTS",
                Hora = "7:25",
                DetalleTiempo = $"+{duracion.Trim()}"
            });
        }

        var nuevaRuta = new RutaItem
        {
            NumeroRuta = nombre.Trim(),
            Origen = paradas[0].Nombre,
            Duracion = duracion.Trim(),
            Etiqueta = horario.Trim(),
            SubtituloZona = $"Llegada a cada zona · Ruta {nombre.Trim()} (Llega {llegada.Trim()})",
            ImagenCroquis = "ruta_cajeme.png",
            ColorDistintivo = colorRuta,
            Monitorear = true,
            Paradas = paradas
        };

        _todasLasRutas.Add(nuevaRuta);
        ListaTodasLasRutas.ItemsSource = null;
        ListaTodasLasRutas.ItemsSource = _todasLasRutas;
        ActualizarRutasMonitoreadas();
        SeleccionarRuta(nuevaRuta);
    }

    private async Task<ParadaInfo?> PedirDatosParadaAsync(int numeroParada)
    {
        string? nombre = await DisplayPromptAsync(
            $"Parada #{numeroParada}",
            "Nombre del lugar (ej. Calle Jalisco):",
            "Siguiente",
            "Cancelar");

        if (string.IsNullOrWhiteSpace(nombre)) return null;

        string? referencias = await DisplayPromptAsync(
            $"Parada #{numeroParada}",
            "Referencias (ej. Entrada principal UTS):",
            "Siguiente",
            "Cancelar",
            initialValue: "Parada del recorrido");

        string? zona = await DisplayPromptAsync(
            $"Parada #{numeroParada}",
            "Zona (ej. Punto de partida / Zona Sur / Zona Universitaria):",
            "Siguiente",
            "Cancelar",
            initialValue: numeroParada == 1 ? "Punto de partida" : "Zona Sur");

        string? hora = await DisplayPromptAsync(
            $"Parada #{numeroParada}",
            "Hora de paso (ej. 7:10):",
            "Siguiente",
            "Cancelar",
            initialValue: "7:00");

        string? detalle = await DisplayPromptAsync(
            $"Parada #{numeroParada}",
            "Detalle de tiempo (ej. Aquí subes o +25 min):",
            "Guardar",
            "Cancelar",
            initialValue: numeroParada == 1 ? "Aquí subes" : "+15 min");

        return new ParadaInfo
        {
            Nombre = nombre.Trim(),
            Referencias = string.IsNullOrWhiteSpace(referencias) ? "Parada del recorrido" : referencias.Trim(),
            Zona = string.IsNullOrWhiteSpace(zona) ? "Zona Sur" : zona.Trim(),
            Hora = string.IsNullOrWhiteSpace(hora) ? "7:00" : hora.Trim(),
            DetalleTiempo = string.IsNullOrWhiteSpace(detalle) ? "" : detalle.Trim()
        };
    }
}

public class RutaItem : RutaInfo, INotifyPropertyChanged
{
    public string Origen { get; set; } = string.Empty;
    public string ImagenCroquis { get; set; } = string.Empty;

    private bool _monitorear;
    public bool Monitorear
    {
        get => _monitorear;
        set { _monitorear = value; OnPropertyChanged(); }
    }

    private Color _fondoTarjeta = Color.FromArgb("#F7F8FA");
    public Color FondoTarjeta
    {
        get => _fondoTarjeta;
        set { _fondoTarjeta = value; OnPropertyChanged(); }
    }

    private Color _bordeTarjeta = Colors.Transparent;
    public Color BordeTarjeta
    {
        get => _bordeTarjeta;
        set { _bordeTarjeta = value; OnPropertyChanged(); }
    }

    public event PropertyChangedEventHandler? PropertyChanged;
    protected void OnPropertyChanged([CallerMemberName] string? name = null) =>
        PropertyChanged?.Invoke(this, new PropertyChangedEventArgs(name));
}