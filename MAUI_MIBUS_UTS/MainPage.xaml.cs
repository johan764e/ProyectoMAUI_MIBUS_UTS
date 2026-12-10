using System.ComponentModel;
using MAUI_MIBUS_UTS.Services;
using MAUI_MIBUS_UTS.ViewModels;

namespace MAUI_MIBUS_UTS;

// VIEW: solo codigo especifico de interfaz (dibujo del mapa, panel arrastrable, fix del espacio).
// Toda la logica esta en MainViewModel.
public partial class MainPage : ContentPage
{
    private readonly MainViewModel _vm;
    private readonly MapaSimulado _mapaDrawable;

    // Sin parametros: funciona aunque no registres nada en MauiProgram.cs
    public MainPage() : this(new MainViewModel(new RutasDatabaseService(), new DialogService(), new NavigationService()))
    {
    }

    // Con inyeccion de dependencias (opcional)
    public MainPage(MainViewModel vm)
    {
        InitializeComponent();
        _vm = vm;
        BindingContext = vm;

        _mapaDrawable = new MapaSimulado { ModoEnVivo = false };
        MapaView.Drawable = _mapaDrawable;
        _vm.PropertyChanged += OnVmPropertyChanged;

        ConfigurarEspacioEnEntries();
        ConfigurarPanelArrastrable();
    }

    protected override async void OnAppearing()
    {
        base.OnAppearing();
        await _vm.InicializarAsync();
    }

    private void OnVmPropertyChanged(object? sender, PropertyChangedEventArgs e)
    {
        if (e.PropertyName == nameof(MainViewModel.RutaActual) && _vm.RutaActual is { } ruta)
        {
            _mapaDrawable.ColorRuta = ruta.ColorDistintivo;
            MapaView.Invalidate();
        }
    }

    // ===== Panel inferior arrastrable =====
    private double _panelTyInicial;
    private double _panelOffsetMax; // cuanto se puede bajar el panel (queda visible solo asa + titulo)

    private void OnPanelSizeChanged(object? sender, EventArgs e)
    {
        if (PanelInferior.Height <= 0)
        {
            return;
        }
        _panelOffsetMax = Math.Max(0, PanelInferior.Height - 78);
        BotonesMapa.Margin = new Thickness(0, 0, 16, PanelInferior.Height + 14);
        AjustarSobrePanel(PanelInferior.TranslationY);
    }

    private void AjustarSobrePanel(double ty)
    {
        ty = Math.Clamp(ty, 0, _panelOffsetMax);
        PanelInferior.TranslationY = ty;
        BotonesMapa.TranslationY = ty;
        double visible = Math.Max(0, PanelInferior.Height - ty);
        LugaresView.Padding = new Thickness(16, 125, 16, visible + 10);
    }

    private void AnimarPanel(double destino)
    {
        double origen = PanelInferior.TranslationY;
        this.AbortAnimation("PanelAnim");
        new Animation(v => AjustarSobrePanel(v), origen, destino, Easing.CubicOut)
            .Commit(this, "PanelAnim", 16, 220);
    }

    // Windows: eventos nativos del puntero con captura (el Pan de MAUI no es fiable con mouse).
    // Otras plataformas: Pan + Tap de MAUI.
    private void ConfigurarPanelArrastrable()
    {
#if WINDOWS
		AsaPanel.HandlerChanged += (s, e) =>
		{
			if (AsaPanel.Handler?.PlatformView is not Microsoft.UI.Xaml.FrameworkElement fe)
			{
				return;
			}
			double yInicio = 0;
			double tyInicio = 0;
			bool arrastrando = false;
			bool seMovio = false;

			fe.PointerPressed += (_, args) =>
			{
				arrastrando = fe.CapturePointer(args.Pointer);
				seMovio = false;
				yInicio = args.GetCurrentPoint(null).Position.Y;
				tyInicio = PanelInferior.TranslationY;
				this.AbortAnimation("PanelAnim");
				args.Handled = true;
			};

			fe.PointerMoved += (_, args) =>
			{
				if (!arrastrando)
				{
					return;
				}
				double dy = args.GetCurrentPoint(null).Position.Y - yInicio;
				if (Math.Abs(dy) > 3)
				{
					seMovio = true;
				}
				AjustarSobrePanel(tyInicio + dy);
				args.Handled = true;
			};

			void Terminar(Microsoft.UI.Xaml.Input.PointerRoutedEventArgs args)
			{
				if (!arrastrando)
				{
					return;
				}
				arrastrando = false;
				fe.ReleasePointerCapture(args.Pointer);
				if (seMovio)
				{
					AnimarPanel(PanelInferior.TranslationY > _panelOffsetMax / 2 ? _panelOffsetMax : 0);
				}
				else
				{
					AnimarPanel(PanelInferior.TranslationY > 0 ? 0 : _panelOffsetMax);
				}
			}

			fe.PointerReleased += (_, args) => Terminar(args);
			fe.PointerCanceled += (_, args) => Terminar(args);
		};
#else
        PanGestureRecognizer pan = new PanGestureRecognizer();
        pan.PanUpdated += OnPanelPan;
        AsaPanel.GestureRecognizers.Add(pan);
        TapGestureRecognizer tap = new TapGestureRecognizer();
        tap.Tapped += OnAsaPanelTapped;
        AsaPanel.GestureRecognizers.Add(tap);
#endif
    }

    private void OnPanelPan(object? sender, PanUpdatedEventArgs e)
    {
        switch (e.StatusType)
        {
            case GestureStatus.Started:
                this.AbortAnimation("PanelAnim");
                _panelTyInicial = PanelInferior.TranslationY;
                break;
            case GestureStatus.Running:
                AjustarSobrePanel(_panelTyInicial + e.TotalY);
                break;
            case GestureStatus.Completed:
            case GestureStatus.Canceled:
                AnimarPanel(PanelInferior.TranslationY > _panelOffsetMax / 2 ? _panelOffsetMax : 0);
                break;
        }
    }

    private void OnAsaPanelTapped(object? sender, TappedEventArgs e)
    {
        AnimarPanel(PanelInferior.TranslationY > 0 ? 0 : _panelOffsetMax);
    }

    // Arregla la barra espaciadora en los Entry (Windows).
    // En WinUI el espacio puede ser "consumido" por un control padre y nunca llega al TextBox,
    // asi que lo interceptamos en PreviewKeyDown y lo insertamos a mano.
    private void ConfigurarEspacioEnEntries()
    {
#if WINDOWS
		foreach (Entry entry in new[] { TxtNombre, TxtOrigen, TxtNuevaParada, TxtDuracion, TxtSalida })
		{
			entry.HandlerChanged += (s, e) =>
			{
				if (s is Entry { Handler.PlatformView: Microsoft.UI.Xaml.Controls.TextBox tb })
				{
					tb.PreviewKeyDown -= TextBox_PreviewKeyDown;
					tb.PreviewKeyDown += TextBox_PreviewKeyDown;
				}
			};
		}
#endif
    }

#if WINDOWS
	private static void TextBox_PreviewKeyDown(object sender, Microsoft.UI.Xaml.Input.KeyRoutedEventArgs e)
	{
		if (e.Key != Windows.System.VirtualKey.Space || sender is not Microsoft.UI.Xaml.Controls.TextBox tb)
		{
			return;
		}
		int pos = tb.SelectionStart;
		string actual = tb.Text ?? string.Empty;
		tb.Text = actual.Remove(pos, tb.SelectionLength).Insert(pos, " ");
		tb.SelectionStart = pos + 1;
		tb.SelectionLength = 0;
		e.Handled = true;
	}
#endif
}