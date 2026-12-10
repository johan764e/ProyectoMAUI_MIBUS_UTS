using System.Collections.ObjectModel;
using System.Windows.Input;
using MAUI_MIBUS_UTS.Data;
using MAUI_MIBUS_UTS.Services;

namespace MAUI_MIBUS_UTS.ViewModels;

public class MainViewModel : BaseViewModel
{
    private const string ImagenPorDefecto = "ruta_cajeme.png";

    private readonly RutasDatabaseService _db;
    private readonly IDialogService _dialogos;
    private readonly INavigationService _navegacion;
    private readonly List<string> _paradasTemporales = new();
    private bool _inicializado;
    private string _imagen = ImagenPorDefecto;
    private RutaItem? _rutaEnEdicion;

    public MainViewModel(RutasDatabaseService db, IDialogService dialogos, INavigationService navegacion)
    {
        _db = db;
        _dialogos = dialogos;
        _navegacion = navegacion;

        SeleccionarRutaCommand = new Command<RutaItem>(r => { if (r != null) SeleccionarRuta(r); });
        AlternarVistaCommand = new Command(() => MostrandoMapa = !MostrandoMapa);
        MonitorearCommand = new Command(async () => { if (RutaActual != null) await _navegacion.IrAEnVivoAsync(RutaActual); });

        AbrirCroquisCommand = new Command<RutaItem?>(r => AbrirCroquis(r ?? RutaActual));
        ZoomCroquisCommand = new Command(AlternarZoom);
        CerrarCroquisCommand = new Command(() => CroquisVisible = false);

        AbrirTodasLasRutasCommand = new Command(async () => { await RefrescarAsync(); ModalRutasVisible = true; });
        CerrarTodasLasRutasCommand = new Command(() => ModalRutasVisible = false);
        AplicarSeleccionCommand = new Command(async () => await AplicarSeleccionAsync());
        EditarRutaCommand = new Command<RutaItem>(async r => await EditarAsync(r));
        BorrarRutaCommand = new Command<RutaItem>(async r => await BorrarAsync(r));

        NuevaRutaCommand = new Command(NuevaRuta);
        AgregarParadaCommand = new Command(AgregarParada);
        ElegirImagenCommand = new Command(async () => await ElegirImagenAsync());
        GuardarRutaCommand = new Command(async () => await GuardarAsync());
        CancelarRutaCommand = new Command(() => FormVisible = false);

        ActualizarIndicadorSiguienteLugar();
    }

    // ------------------------------------------------------------------ colecciones
    public ObservableCollection<RutaItem> TodasLasRutas { get; } = new();
    public ObservableCollection<RutaItem> RutasVisibles { get; } = new();

    // ------------------------------------------------------------------ ruta seleccionada
    private RutaItem? _rutaActual;
    public RutaItem? RutaActual
    {
        get => _rutaActual;
        private set
        {
            if (SetProperty(ref _rutaActual, value))
            {
                OnPropertyChanged(nameof(TituloLugares));
                OnPropertyChanged(nameof(TextoBotonMonitorear));
            }
        }
    }

    public string TituloLugares => "Lugares por donde pasa \u00b7 " + (RutaActual?.NumeroRuta ?? "Cajeme");
    public string TextoBotonMonitorear => "Monitorear Ruta " + (RutaActual?.NumeroRuta ?? "Cajeme");
    public string TituloModalRutas => $"Todas las Rutas UTS ({TodasLasRutas.Count})";

    // ------------------------------------------------------------------ mapa / lista de lugares
    private bool _mostrandoMapa = true;
    public bool MostrandoMapa
    {
        get => _mostrandoMapa;
        set
        {
            if (SetProperty(ref _mostrandoMapa, value))
            {
                OnPropertyChanged(nameof(MostrandoLugares));
                OnPropertyChanged(nameof(TextoBotonVista));
            }
        }
    }
    public bool MostrandoLugares => !MostrandoMapa;
    public string TextoBotonVista => MostrandoMapa ? "\ud83d\udccb Ver lugares" : "\ud83d\uddfa\ufe0f Ver mapa";

    // ------------------------------------------------------------------ visor de croquis
    private bool _croquisVisible;
    public bool CroquisVisible { get => _croquisVisible; set => SetProperty(ref _croquisVisible, value); }

    private RutaItem? _croquisRuta;
    public RutaItem? CroquisRuta
    {
        get => _croquisRuta;
        private set
        {
            if (SetProperty(ref _croquisRuta, value))
            {
                OnPropertyChanged(nameof(TituloCroquis));
            }
        }
    }
    public string TituloCroquis => CroquisRuta == null ? "Croquis de Ruta" : "Ruta " + CroquisRuta.NumeroRuta;

    private bool _croquisAmpliado;
    public double AnchoCroquis => _croquisAmpliado ? 820 : 420;
    public string TextoZoom => _croquisAmpliado ? "\ud83d\udd0d Zoom -" : "\ud83d\udd0d Zoom +";

    // ------------------------------------------------------------------ modal "todas las rutas"
    private bool _modalRutasVisible;
    public bool ModalRutasVisible { get => _modalRutasVisible; set => SetProperty(ref _modalRutasVisible, value); }

    // ------------------------------------------------------------------ formulario nueva ruta
    private bool _formVisible;
    public bool FormVisible { get => _formVisible; set => SetProperty(ref _formVisible, value); }

    private string _tituloFormulario = "Nueva ruta";
    public string TituloFormulario { get => _tituloFormulario; set => SetProperty(ref _tituloFormulario, value); }

    private string _textoGuardarFormulario = "Guardar";
    public string TextoGuardarFormulario { get => _textoGuardarFormulario; set => SetProperty(ref _textoGuardarFormulario, value); }

    private string _nombreNuevo = "";
    public string NombreNuevo { get => _nombreNuevo; set => SetProperty(ref _nombreNuevo, value); }

    private string _origenNuevo = "";
    public string OrigenNuevo { get => _origenNuevo; set => SetProperty(ref _origenNuevo, value); }

    private string _paradaNueva = "";
    public string ParadaNueva { get => _paradaNueva; set => SetProperty(ref _paradaNueva, value); }

    private string _duracionNueva = "";
    public string DuracionNueva { get => _duracionNueva; set => SetProperty(ref _duracionNueva, value); }

    private string _salidaNueva = "";
    public string SalidaNueva { get => _salidaNueva; set => SetProperty(ref _salidaNueva, value); }

    private string _nombreImagen = "";
    public string NombreImagen { get => _nombreImagen; set => SetProperty(ref _nombreImagen, value); }

    private string _textoSiguienteLugar = "";
    public string TextoSiguienteLugar { get => _textoSiguienteLugar; private set => SetProperty(ref _textoSiguienteLugar, value); }

    private string _textoParadasAgregadas = "";
    public string TextoParadasAgregadas { get => _textoParadasAgregadas; private set => SetProperty(ref _textoParadasAgregadas, value); }

    // ------------------------------------------------------------------ comandos
    public ICommand SeleccionarRutaCommand { get; }
    public ICommand AlternarVistaCommand { get; }
    public ICommand MonitorearCommand { get; }
    public ICommand AbrirCroquisCommand { get; }
    public ICommand ZoomCroquisCommand { get; }
    public ICommand CerrarCroquisCommand { get; }
    public ICommand AbrirTodasLasRutasCommand { get; }
    public ICommand CerrarTodasLasRutasCommand { get; }
    public ICommand AplicarSeleccionCommand { get; }
    public ICommand EditarRutaCommand { get; }
    public ICommand BorrarRutaCommand { get; }
    public ICommand NuevaRutaCommand { get; }
    public ICommand AgregarParadaCommand { get; }
    public ICommand ElegirImagenCommand { get; }
    public ICommand GuardarRutaCommand { get; }
    public ICommand CancelarRutaCommand { get; }

    // ------------------------------------------------------------------ inicializacion / datos
    public async Task InicializarAsync()
    {
        if (_inicializado)
        {
            return;
        }
        _inicializado = true;
        List<RutaEntidad> semillas = RutasSemilla.CrearTodasLasRutasUTS().Select(RutaEntidad.DesdeRutaItem).ToList();
        await _db.SembrarSiEstaVaciaAsync(semillas);
        await RefrescarAsync(seleccionarPrimeraSiNoHayActual: true);
    }

    private async Task RefrescarAsync(bool seleccionarPrimeraSiNoHayActual = false)
    {
        List<RutaEntidad> registros = await _db.ObtenerRutasAsync();
        TodasLasRutas.Clear();
        foreach (RutaEntidad reg in registros)
        {
            TodasLasRutas.Add(reg.AItem());
        }
        OnPropertyChanged(nameof(TituloModalRutas));

        List<RutaItem> activas = TodasLasRutas.Where(r => r.Monitorear).ToList();
        if (activas.Count == 0 && TodasLasRutas.Count > 0)
        {
            TodasLasRutas[0].Monitorear = true;
            await _db.ActualizarRutaAsync(RutaEntidad.DesdeRutaItem(TodasLasRutas[0]));
            activas.Add(TodasLasRutas[0]);
        }

        RutasVisibles.Clear();
        foreach (RutaItem r in activas)
        {
            RutasVisibles.Add(r);
        }

        if (RutasVisibles.Count > 0)
        {
            RutaItem? coincidente = RutaActual != null ? RutasVisibles.FirstOrDefault(r => r.Id == RutaActual.Id) : null;
            if (coincidente != null)
            {
                SeleccionarRuta(coincidente);
            }
            else if (seleccionarPrimeraSiNoHayActual || RutaActual == null)
            {
                SeleccionarRuta(RutasVisibles.First());
            }
        }
    }

    private static List<ParadaInfo> ConstruirParadas(string origen, string duracion, List<string>? paradasExtra)
    {
        List<ParadaInfo> listaParadas = new()
        {
            new ParadaInfo
            {
                Nombre = origen,
                Zona = "Punto de partida",
                Referencias = "Salida de ruta",
                Hora = "6:45",
                DetalleTiempo = "Aquí subes"
            }
        };

        if (paradasExtra != null)
        {
            int minuto = 655;
            for (int i = 0; i < paradasExtra.Count; i++)
            {
                int h = minuto / 60;
                int m = minuto % 60;
                listaParadas.Add(new ParadaInfo
                {
                    Nombre = paradasExtra[i],
                    Zona = $"Parada #{i + 1}",
                    Referencias = "Siguiente lugar: " + paradasExtra[i],
                    Hora = $"{h}:{m:D2}",
                    DetalleTiempo = $"+{(i + 1) * 10} min"
                });
                minuto += 10;
            }
        }

        listaParadas.Add(new ParadaInfo
        {
            Nombre = "UTS",
            Zona = "Zona Universitaria",
            Referencias = "Entrada principal UTS",
            Hora = "7:25",
            DetalleTiempo = duracion
        });
        return listaParadas;
    }

    public async Task CrearRutaEnSqlAsync(string numeroRuta, string origen, string duracion, string etiqueta, string imagenCroquis, List<string>? paradasExtra = null)
    {
        List<ParadaInfo> listaParadas = ConstruirParadas(origen, duracion, paradasExtra);
        RutaEntidad nueva = new RutaEntidad
        {
            NumeroRuta = numeroRuta,
            Origen = origen,
            Duracion = duracion,
            Etiqueta = etiqueta,
            SubtituloZona = "Llegada a cada zona \u00b7 " + numeroRuta + " (Llega 7:25 A.M.)",
            ImagenCroquis = imagenCroquis,
            ColorHex = "#007A53",
            Monitorear = true,
            Paradas = listaParadas
        };
        await _db.CrearRutaAsync(nueva);
        await RefrescarAsync();
    }

    public async Task EditarRutaEnSqlAsync(RutaItem rutaEditada)
    {
        await _db.ActualizarRutaAsync(RutaEntidad.DesdeRutaItem(rutaEditada));
        await RefrescarAsync();
    }

    public async Task EliminarRutaEnSqlAsync(RutaItem rutaAEliminar)
    {
        await _db.EliminarRutaAsync(RutaEntidad.DesdeRutaItem(rutaAEliminar));
        await RefrescarAsync(seleccionarPrimeraSiNoHayActual: true);
    }

    // ------------------------------------------------------------------ logica de pantalla
    private void SeleccionarRuta(RutaItem ruta)
    {
        foreach (RutaItem r in RutasVisibles)
        {
            bool seleccionada = r == ruta;
            r.FondoTarjeta = seleccionada ? Color.FromArgb("#FFF6F2") : Color.FromArgb("#F7F8FA");
            r.BordeTarjeta = seleccionada ? r.ColorDistintivo : Colors.Transparent;
        }
        RutaActual = ruta;
    }

    private void AbrirCroquis(RutaItem? ruta)
    {
        if (ruta == null)
        {
            return;
        }
        _croquisAmpliado = false;
        CroquisRuta = ruta;
        OnPropertyChanged(nameof(AnchoCroquis));
        OnPropertyChanged(nameof(TextoZoom));
        CroquisVisible = true;
    }

    private void AlternarZoom()
    {
        _croquisAmpliado = !_croquisAmpliado;
        OnPropertyChanged(nameof(AnchoCroquis));
        OnPropertyChanged(nameof(TextoZoom));
    }

    private async Task AplicarSeleccionAsync()
    {
        foreach (RutaItem item in TodasLasRutas)
        {
            await _db.ActualizarRutaAsync(RutaEntidad.DesdeRutaItem(item));
        }
        await RefrescarAsync(seleccionarPrimeraSiNoHayActual: true);
        ModalRutasVisible = false;
    }

    private Task EditarAsync(RutaItem? ruta)
    {
        if (ruta == null) return Task.CompletedTask;

        // Carga los datos de la ruta seleccionada en el mismo formulario de creación.
        _rutaEnEdicion = ruta;
        NombreNuevo = ruta.NumeroRuta;
        OrigenNuevo = ruta.Origen;
        DuracionNueva = ruta.Duracion;
        SalidaNueva = ruta.Etiqueta;
        ParadaNueva = string.Empty;
        _paradasTemporales.Clear();

        // La primera parada es el origen y la última es UTS.
        if (ruta.Paradas != null && ruta.Paradas.Count > 2)
        {
            _paradasTemporales.AddRange(
                ruta.Paradas.Skip(1).Take(ruta.Paradas.Count - 2)
                    .Select(p => p.Nombre)
                    .Where(nombre => !string.IsNullOrWhiteSpace(nombre)));
        }

        _imagen = string.IsNullOrWhiteSpace(ruta.ImagenCroquis) ? ImagenPorDefecto : ruta.ImagenCroquis;
        NombreImagen = _imagen == ImagenPorDefecto ? string.Empty : Path.GetFileName(_imagen);
        TituloFormulario = "Editar ruta";
        TextoGuardarFormulario = "Guardar cambios";
        ActualizarIndicadorSiguienteLugar();
        FormVisible = true;
        return Task.CompletedTask;
    }

    private async Task BorrarAsync(RutaItem? ruta)
    {
        if (ruta == null)
        {
            return;
        }
        bool ok = await _dialogos.ConfirmarAsync("Eliminar ruta",
            "\u00bfSeguro que deseas eliminar la ruta \"" + ruta.NumeroRuta + "\"?",
            "S\u00ed, eliminar", "Cancelar");
        if (ok)
        {
            await EliminarRutaEnSqlAsync(ruta);
        }
    }

    // ------------------------------------------------------------------ formulario
    private void NuevaRuta()
    {
        _rutaEnEdicion = null;
        NombreNuevo = OrigenNuevo = ParadaNueva = DuracionNueva = SalidaNueva = "";
        NombreImagen = "";
        _imagen = ImagenPorDefecto;
        _paradasTemporales.Clear();
        TituloFormulario = "Nueva ruta";
        TextoGuardarFormulario = "Guardar";
        ActualizarIndicadorSiguienteLugar();
        FormVisible = true;
    }

    private void AgregarParada()
    {
        string texto = ParadaNueva?.Trim() ?? "";
        if (!string.IsNullOrWhiteSpace(texto))
        {
            _paradasTemporales.Add(texto);
            ParadaNueva = string.Empty;
            ActualizarIndicadorSiguienteLugar();
        }
    }

    private void ActualizarIndicadorSiguienteLugar()
    {
        int siguiente = _paradasTemporales.Count + 1;
        if (_paradasTemporales.Count == 0)
        {
            TextoSiguienteLugar = $"Parada #{siguiente} (Escribe el lugar y toca '+ Agregar parada')";
            TextoParadasAgregadas = "Paradas agregadas: ninguna";
            return;
        }
        TextoSiguienteLugar = $"Parada #{siguiente} \u00b7 \u00daltima: {_paradasTemporales[^1]}";
        TextoParadasAgregadas = $"Paradas agregadas ({_paradasTemporales.Count}): {string.Join(" \u2192 ", _paradasTemporales)}";
    }

    private async Task ElegirImagenAsync()
    {
        FileResult? archivo = await FilePicker.Default.PickAsync(new PickOptions { FileTypes = FilePickerFileType.Images });
        if (archivo == null)
        {
            return;
        }
        string destino = Path.Combine(FileSystem.AppDataDirectory, $"{Guid.NewGuid()}{Path.GetExtension(archivo.FileName)}");
        using Stream entrada = await archivo.OpenReadAsync();
        using FileStream salida = File.Create(destino);
        await entrada.CopyToAsync(salida);
        _imagen = destino;
        NombreImagen = archivo.FileName;
    }

    private async Task GuardarAsync()
    {
        if (string.IsNullOrWhiteSpace(NombreNuevo) || string.IsNullOrWhiteSpace(OrigenNuevo))
        {
            await _dialogos.AlertarAsync("Faltan datos", "Escribe nombre y punto de partida.");
            return;
        }
        if (!string.IsNullOrWhiteSpace(ParadaNueva))
        {
            _paradasTemporales.Add(ParadaNueva.Trim());
            ParadaNueva = string.Empty;
        }

        string nombre = NombreNuevo.Trim();
        string origen = OrigenNuevo.Trim();
        string duracion = string.IsNullOrWhiteSpace(DuracionNueva) ? "45 min" : DuracionNueva.Trim();
        string salida = string.IsNullOrWhiteSpace(SalidaNueva) ? "Sale 6:40 A.M." : SalidaNueva.Trim();
        FormVisible = false;

        if (_rutaEnEdicion is { } ruta)
        {
            // Se conserva el Id, color y estado de monitoreo; se actualizan los datos del formulario.
            ruta.NumeroRuta = nombre;
            ruta.Nombre = nombre;
            ruta.Origen = origen;
            ruta.Duracion = duracion;
            ruta.Etiqueta = salida;
            ruta.Salida = salida;
            ruta.ImagenCroquis = _imagen;
            ruta.Imagen = _imagen;
            ruta.SubtituloZona = "Llegada a cada zona · " + nombre + " (Llega 7:25 A.M.)";
            ruta.Paradas = ConstruirParadas(origen, duracion, _paradasTemporales);
            await EditarRutaEnSqlAsync(ruta);
            _rutaEnEdicion = null;
        }
        else
        {
            await CrearRutaEnSqlAsync(nombre, origen, duracion, salida, _imagen, _paradasTemporales.ToList());
        }
    }
}
