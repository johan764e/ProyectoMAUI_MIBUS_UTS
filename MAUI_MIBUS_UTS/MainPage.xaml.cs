using System;
using System.Collections.Generic;
using System.Collections.ObjectModel;
using System.IO;
using System.Linq;
using System.Threading.Tasks;
using Microsoft.Maui.Controls;
using Microsoft.Maui.Controls.Xaml;
using Microsoft.Maui.Graphics;
using Microsoft.Maui.Storage;

namespace MAUI_MIBUS_UTS;

public partial class MainPage : ContentPage
{
	private bool _mostrandoMapa = true;

	private bool _croquisAmpliado = false;

	private readonly MapaSimulado _mapaDrawable;

	private readonly RutasDatabaseService _dbService = new RutasDatabaseService();

	private readonly ObservableCollection<RutaItem> _todasLasRutasModal = new ObservableCollection<RutaItem>();

	private readonly ObservableCollection<RutaItem> _rutasVisibles = new ObservableCollection<RutaItem>();

	private readonly List<string> _paradasTemporales = new List<string>();

	private RutaItem _rutaActual = null;

	private string _imagen = "ruta_cajeme.png";

	public MainPage()
	{
		InitializeComponent();
		_mapaDrawable = new MapaSimulado
		{
			ModoEnVivo = false
		};
		MapaView.Drawable = _mapaDrawable;
		ListaTodasLasRutas.ItemsSource = _todasLasRutasModal;
		SelectorRutasCollection.ItemsSource = _rutasVisibles;
		InicializarRutasAsync();
	}

	private async Task InicializarRutasAsync()
	{
		List<RutaEntidad> semillas = CrearTodasLasRutasUTS().Select(RutaEntidad.DesdeRutaItem).ToList();
		await _dbService.SembrarSiEstaVaciaAsync(semillas);
		await RefrescarDesdeBaseDeDatosAsync(seleccionarPrimeraSiNoHayActual: true);
	}

	private async Task RefrescarDesdeBaseDeDatosAsync(bool seleccionarPrimeraSiNoHayActual = false)
	{
		List<RutaEntidad> registros = await _dbService.ObtenerRutasAsync();
		_todasLasRutasModal.Clear();
		foreach (RutaEntidad reg in registros)
		{
			_todasLasRutasModal.Add(reg.AItem());
		}
		LblTituloModalRutas.Text = $"Todas las Rutas UTS ({_todasLasRutasModal.Count})";
		List<RutaItem> activas = _todasLasRutasModal.Where((RutaItem rutaItem) => rutaItem.Monitorear).ToList();
		if (activas.Count == 0 && _todasLasRutasModal.Count > 0)
		{
			_todasLasRutasModal[0].Monitorear = true;
			await _dbService.ActualizarRutaAsync(RutaEntidad.DesdeRutaItem(_todasLasRutasModal[0]));
			activas.Add(_todasLasRutasModal[0]);
		}
		_rutasVisibles.Clear();
		foreach (RutaItem r in activas)
		{
			_rutasVisibles.Add(r);
		}
		if (_rutasVisibles.Count > 0)
		{
			RutaItem coincidente = ((_rutaActual != null) ? _rutasVisibles.FirstOrDefault((RutaItem rutaItem) => rutaItem.Id == _rutaActual.Id) : null);
			if (coincidente != null)
			{
				SeleccionarRuta(coincidente);
			}
			else if (seleccionarPrimeraSiNoHayActual || _rutaActual == null)
			{
				SeleccionarRuta(_rutasVisibles.First());
			}
		}
	}

	public async Task CrearRutaEnSqlAsync(string numeroRuta, string origen, string duracion, string etiqueta, string imagenCroquis, List<string>? paradasExtra = null)
	{
		List<ParadaInfo> listaParadas = new List<ParadaInfo>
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
		if (paradasExtra != null && paradasExtra.Count > 0)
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
		RutaEntidad nueva = new RutaEntidad
		{
			NumeroRuta = numeroRuta,
			Origen = origen,
			Duracion = duracion,
			Etiqueta = etiqueta,
			SubtituloZona = "Llegada a cada zona · " + numeroRuta + " (Llega 7:25 A.M.)",
			ImagenCroquis = imagenCroquis,
			ColorHex = "#007A53",
			Monitorear = true,
			Paradas = listaParadas
		};
		await _dbService.CrearRutaAsync(nueva);
		await RefrescarDesdeBaseDeDatosAsync();
	}

	public async Task EditarRutaEnSqlAsync(RutaItem rutaEditada)
	{
		await _dbService.ActualizarRutaAsync(RutaEntidad.DesdeRutaItem(rutaEditada));
		await RefrescarDesdeBaseDeDatosAsync();
	}

	public async Task EliminarRutaEnSqlAsync(RutaItem rutaAEliminar)
	{
		await _dbService.EliminarRutaAsync(RutaEntidad.DesdeRutaItem(rutaAEliminar));
		await RefrescarDesdeBaseDeDatosAsync(seleccionarPrimeraSiNoHayActual: true);
	}

	private void ActualizarIndicadorSiguienteLugar()
	{
		int value = _paradasTemporales.Count + 1;
		if (_paradasTemporales.Count == 0)
		{
			LblSiguienteLugar.Text = $"Parada #{value} (Escribe el lugar y toca '+ Agregar parada')";
			LblParadasAgregadas.Text = "Paradas agregadas: ninguna";
			return;
		}
		LblSiguienteLugar.Text = $"Parada #{value} · Última: {_paradasTemporales[_paradasTemporales.Count - 1]}";
		LblParadasAgregadas.Text = $"Paradas agregadas ({_paradasTemporales.Count}): {string.Join(" → ", _paradasTemporales)}";
	}

	private void OnNuevaRutaClicked(object? sender, EventArgs e)
	{
		Entry txtNombre = TxtNombre;
		Entry txtOrigen = TxtOrigen;
		Entry txtNuevaParada = TxtNuevaParada;
		Entry txtDuracion = TxtDuracion;
		string text = (TxtSalida.Text = "");
		string text3 = (txtDuracion.Text = text);
		string text5 = (txtNuevaParada.Text = text3);
		string text7 = (txtOrigen.Text = text5);
		txtNombre.Text = text7;
		LblImagen.Text = "";
		_imagen = "ruta_cajeme.png";
		_paradasTemporales.Clear();
		ActualizarIndicadorSiguienteLugar();
		FormNuevaRuta.IsVisible = true;
	}

	private void OnAgregarParadaClicked(object? sender, EventArgs e)
	{
		string text = TxtNuevaParada.Text?.Trim();
		if (!string.IsNullOrWhiteSpace(text))
		{
			_paradasTemporales.Add(text);
			TxtNuevaParada.Text = string.Empty;
			ActualizarIndicadorSiguienteLugar();
		}
	}

	private async void OnElegirImagenClicked(object? sender, EventArgs e)
	{
		FileResult archivo = await FilePicker.Default.PickAsync(new PickOptions
		{
			FileTypes = FilePickerFileType.Images
		});
		if (archivo == null)
		{
			return;
		}
		string destino = Path.Combine(FileSystem.AppDataDirectory, $"{Guid.NewGuid()}{Path.GetExtension(archivo.FileName)}");
		using Stream entrada = await archivo.OpenReadAsync();
		using FileStream salida = File.Create(destino);
		await entrada.CopyToAsync(salida);
		_imagen = destino;
		LblImagen.Text = archivo.FileName;
	}

	private async void OnGuardarRutaClicked(object? sender, EventArgs e)
	{
		if (string.IsNullOrWhiteSpace(TxtNombre.Text) || string.IsNullOrWhiteSpace(TxtOrigen.Text))
		{
			await DisplayAlert("Faltan datos", "Escribe nombre y punto de partida.", "OK");
			return;
		}
		if (!string.IsNullOrWhiteSpace(TxtNuevaParada.Text))
		{
			_paradasTemporales.Add(TxtNuevaParada.Text.Trim());
		}
		FormNuevaRuta.IsVisible = false;
		await CrearRutaEnSqlAsync(TxtNombre.Text.Trim(), TxtOrigen.Text.Trim(), string.IsNullOrWhiteSpace(TxtDuracion.Text) ? "45 min" : TxtDuracion.Text.Trim(), string.IsNullOrWhiteSpace(TxtSalida.Text) ? "Sale 6:40 A.M." : TxtSalida.Text.Trim(), _imagen, _paradasTemporales.ToList());
	}

	private void OnCancelarRutaClicked(object? sender, EventArgs e)
	{
		FormNuevaRuta.IsVisible = false;
	}

	private async void OnEditarRutaClicked(object? sender, EventArgs e)
	{
		RutaItem ruta = default;
		int num;
		if (sender is Button { CommandParameter: var commandParameter })
		{
			ruta = commandParameter as RutaItem;
			num = ((ruta != null) ? 1 : 0);
		}
		else
		{
			num = 0;
		}
		if (num == 0)
		{
			return;
		}
		string nuevoNombre = await DisplayPromptAsync("Editar ruta", "Nombre de la ruta:", "OK", "Cancel", null, -1, null, ruta.NumeroRuta);
		if (!string.IsNullOrWhiteSpace(nuevoNombre))
		{
			string nuevoOrigen = await DisplayPromptAsync("Editar origen", "Punto de partida:", "OK", "Cancel", null, -1, null, ruta.Origen);
			if (!string.IsNullOrWhiteSpace(nuevoOrigen))
			{
				string nuevaDuracion = (await DisplayPromptAsync("Editar duración", "Duración:", "OK", "Cancel", null, -1, null, ruta.Duracion)) ?? ruta.Duracion;
				string nuevaEtiqueta = (await DisplayPromptAsync("Editar salida", "Etiqueta de salida:", "OK", "Cancel", null, -1, null, ruta.Etiqueta)) ?? ruta.Etiqueta;
				ruta.NumeroRuta = nuevoNombre.Trim();
				ruta.Nombre = ruta.NumeroRuta;
				ruta.Origen = nuevoOrigen.Trim();
				ruta.Duracion = nuevaDuracion.Trim();
				ruta.Etiqueta = nuevaEtiqueta.Trim();
				ruta.SubtituloZona = "Llegada a cada zona · " + ruta.NumeroRuta + " (Llega 7:25 A.M.)";
				await EditarRutaEnSqlAsync(ruta);
			}
		}
	}

	private async void OnBorrarRutaClicked(object? sender, EventArgs e)
	{
		RutaItem ruta = default;
		int num;
		if (sender is Button { CommandParameter: var commandParameter })
		{
			ruta = commandParameter as RutaItem;
			num = ((ruta != null) ? 1 : 0);
		}
		else
		{
			num = 0;
		}
		if (num != 0 && await DisplayAlert("Eliminar ruta", "¿Seguro que deseas eliminar la ruta \"" + ruta.NumeroRuta + "\"?", "Sí, eliminar", "Cancelar"))
		{
			await EliminarRutaEnSqlAsync(ruta);
		}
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
					new ParadaInfo
					{
						Nombre = "C. Norte (Ley Express)",
						Zona = "Punto de partida",
						Referencias = "Salida desde Ley Express",
						Hora = "6:45",
						DetalleTiempo = "Aquí subes"
					},
					new ParadaInfo
					{
						Nombre = "Calle Jalisco",
						Zona = "Tramo Norte-Sur",
						Referencias = "Recorrido sobre Calle Jalisco",
						Hora = "6:58",
						DetalleTiempo = "+13 min"
					},
					new ParadaInfo
					{
						Nombre = "Blvd. Las Palmas",
						Zona = "Zona Sur",
						Referencias = "Incorporación hacia el poniente",
						Hora = "7:10",
						DetalleTiempo = "+25 min",
						EsTuParada = true
					},
					new ParadaInfo
					{
						Nombre = "Norman E. Borlaug",
						Zona = "Acceso UTS",
						Referencias = "Tramo directo hacia la universidad",
						Hora = "7:18",
						DetalleTiempo = "+33 min"
					},
					new ParadaInfo
					{
						Nombre = "UTS",
						Zona = "Zona Universitaria",
						Referencias = "Entrada principal UTS",
						Hora = "7:25",
						DetalleTiempo = "+40 min"
					}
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
					new ParadaInfo
					{
						Nombre = "Central de Autobuses",
						Zona = "Calle 200",
						Referencias = "Salida frente a Central / Monte de Piedad",
						Hora = "6:50",
						DetalleTiempo = "Aquí subes"
					},
					new ParadaInfo
					{
						Nombre = "C. Baca Calderón y Ramón Guzmán",
						Zona = "Zona Centro",
						Referencias = "Baja por Ramón Guzmán hasta la 300",
						Hora = "7:00",
						DetalleTiempo = "+10 min"
					},
					new ParadaInfo
					{
						Nombre = "Calle 300 y Michoacán",
						Zona = "Zona Sur",
						Referencias = "Vuelta por 300 y toma Michoacán",
						Hora = "7:10",
						DetalleTiempo = "+20 min",
						EsTuParada = true
					},
					new ParadaInfo
					{
						Nombre = "Calle 400 y Norman E. Borlaug",
						Zona = "Acceso Sur",
						Referencias = "Toma Calle 400 hacia Borlaug",
						Hora = "7:18",
						DetalleTiempo = "+28 min"
					},
					new ParadaInfo
					{
						Nombre = "UTS",
						Zona = "Zona Universitaria",
						Referencias = "Entrada principal UTS",
						Hora = "7:25",
						DetalleTiempo = "+35 min"
					}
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
					new ParadaInfo
					{
						Nombre = "Fundición (Gasolinera)",
						Zona = "Punto de partida",
						Referencias = "Salida desde Gasolinera Fundición",
						Hora = "6:25",
						DetalleTiempo = "Aquí subes"
					},
					new ParadaInfo
					{
						Nombre = "Carretera Internacional",
						Zona = "Tramo Carretero",
						Referencias = "Trayecto rumbo a Ciudad Obregón",
						Hora = "6:50",
						DetalleTiempo = "+25 min"
					},
					new ParadaInfo
					{
						Nombre = "Calle 200",
						Zona = "Entronque Sur",
						Referencias = "Incorporación hacia Norman E. Borlaug",
						Hora = "7:12",
						DetalleTiempo = "+47 min",
						EsTuParada = true
					},
					new ParadaInfo
					{
						Nombre = "Calle Dr. Norman E. Borlaug",
						Zona = "Acceso UTS",
						Referencias = "Tramo final directo a UTS",
						Hora = "7:18",
						DetalleTiempo = "+53 min"
					},
					new ParadaInfo
					{
						Nombre = "UTS",
						Zona = "Zona Universitaria",
						Referencias = "Entrada principal UTS",
						Hora = "7:25",
						DetalleTiempo = "+60 min"
					}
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
					new ParadaInfo
					{
						Nombre = "Plaza Benito Juárez",
						Zona = "A un costado del Teatro",
						Referencias = "Punto de salida hacia C. Internacional",
						Hora = "6:30",
						DetalleTiempo = "Aquí subes"
					},
					new ParadaInfo
					{
						Nombre = "C. Internacional y Paseo Miravalle",
						Zona = "Zona Oriente",
						Referencias = "Recorre todo Paseo Miravalle",
						Hora = "6:50",
						DetalleTiempo = "+20 min"
					},
					new ParadaInfo
					{
						Nombre = "Paseo Las Palmas",
						Zona = "Zona Sur",
						Referencias = "Entronque hacia Norman E. Borlaug",
						Hora = "7:08",
						DetalleTiempo = "+38 min",
						EsTuParada = true
					},
					new ParadaInfo
					{
						Nombre = "Norman E. Borlaug",
						Zona = "Acceso UTS",
						Referencias = "Tramo directo a la universidad",
						Hora = "7:18",
						DetalleTiempo = "+48 min"
					},
					new ParadaInfo
					{
						Nombre = "UTS",
						Zona = "Zona Universitaria",
						Referencias = "Entrada principal UTS",
						Hora = "7:25",
						DetalleTiempo = "+55 min"
					}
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
					new ParadaInfo
					{
						Nombre = "Teatro Dr. Oscar Russo Vogel",
						Zona = "Calle 200",
						Referencias = "Salida frente al teatro",
						Hora = "7:00",
						DetalleTiempo = "Aquí subes"
					},
					new ParadaInfo
					{
						Nombre = "Calle 200 y Jalisco",
						Zona = "Zona Centro",
						Referencias = "Toma Calle Jalisco hacia el sur",
						Hora = "7:06",
						DetalleTiempo = "+6 min"
					},
					new ParadaInfo
					{
						Nombre = "Obrero Mundial",
						Zona = "Conexión Sur",
						Referencias = "Cruza hacia Norman E. Borlaug",
						Hora = "7:14",
						DetalleTiempo = "+14 min",
						EsTuParada = true
					},
					new ParadaInfo
					{
						Nombre = "Norman E. Borlaug",
						Zona = "Acceso UTS",
						Referencias = "Tramo directo a la universidad",
						Hora = "7:20",
						DetalleTiempo = "+20 min"
					},
					new ParadaInfo
					{
						Nombre = "UTS",
						Zona = "Zona Universitaria",
						Referencias = "Entrada principal UTS",
						Hora = "7:25",
						DetalleTiempo = "+25 min"
					}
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
					new ParadaInfo
					{
						Nombre = "Providencia (Gasolinera)",
						Zona = "Comisaría Providencia",
						Referencias = "Sale por Kino hacia Calle 200",
						Hora = "6:35",
						DetalleTiempo = "Aquí subes"
					},
					new ParadaInfo
					{
						Nombre = "Calle 200 y SAT",
						Zona = "Zona Poniente",
						Referencias = "Pasa por SAT y toma Blvd. Las Torres",
						Hora = "6:52",
						DetalleTiempo = "+17 min"
					},
					new ParadaInfo
					{
						Nombre = "Calle 300 y Michoacán",
						Zona = "Zona Sur",
						Referencias = "Baja por Michoacán hasta la 400",
						Hora = "7:06",
						DetalleTiempo = "+31 min",
						EsTuParada = true
					},
					new ParadaInfo
					{
						Nombre = "Calle 400 y Norman E. Borlaug",
						Zona = "Acceso Sur",
						Referencias = "Incorporación a Borlaug rumbo a UTS",
						Hora = "7:16",
						DetalleTiempo = "+41 min"
					},
					new ParadaInfo
					{
						Nombre = "UTS",
						Zona = "Zona Universitaria",
						Referencias = "Entrada principal UTS",
						Hora = "7:25",
						DetalleTiempo = "+50 min"
					}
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
					new ParadaInfo
					{
						Nombre = "Pueblo Yaqui",
						Zona = "Punto de partida",
						Referencias = "Salida desde Pueblo Yaqui",
						Hora = "6:50",
						DetalleTiempo = "Aquí subes"
					},
					new ParadaInfo
					{
						Nombre = "Calle 900",
						Zona = "Valle del Yaqui",
						Referencias = "Trayecto sobre Calle 900",
						Hora = "7:00",
						DetalleTiempo = "+10 min"
					},
					new ParadaInfo
					{
						Nombre = "Calle 600",
						Zona = "Entronque Sur",
						Referencias = "Incorporación hacia Norman E. Borlaug",
						Hora = "7:12",
						DetalleTiempo = "+22 min",
						EsTuParada = true
					},
					new ParadaInfo
					{
						Nombre = "Norman E. Borlaug",
						Zona = "Acceso UTS",
						Referencias = "Subida directa hacia UTS",
						Hora = "7:19",
						DetalleTiempo = "+29 min"
					},
					new ParadaInfo
					{
						Nombre = "UTS",
						Zona = "Zona Universitaria",
						Referencias = "Entrada principal UTS",
						Hora = "7:25",
						DetalleTiempo = "+35 min"
					}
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
					new ParadaInfo
					{
						Nombre = "San Ignacio Río Muerto",
						Zona = "Punto de partida",
						Referencias = "Salida puntual 6:15 A.M.",
						Hora = "6:15",
						DetalleTiempo = "Aquí subes"
					},
					new ParadaInfo
					{
						Nombre = "Campo 77, Pueblo Yaqui",
						Zona = "Valle del Yaqui",
						Referencias = "Parada en Campo 77 y Pueblo Yaqui",
						Hora = "6:40",
						DetalleTiempo = "+25 min"
					},
					new ParadaInfo
					{
						Nombre = "Campo 5",
						Zona = "Valle del Yaqui",
						Referencias = "Paso por Campo 5",
						Hora = "7:00",
						DetalleTiempo = "+45 min",
						EsTuParada = true
					},
					new ParadaInfo
					{
						Nombre = "Guadalupe Victoria (Calle 600)",
						Zona = "Entronque Sur",
						Referencias = "Sobre Calle 600 hacia Norman E. Borlaug",
						Hora = "7:05",
						DetalleTiempo = "+50 min"
					},
					new ParadaInfo
					{
						Nombre = "UTS",
						Zona = "Zona Universitaria",
						Referencias = "Entrada principal UTS",
						Hora = "7:25",
						DetalleTiempo = "+70 min"
					}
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
					new ParadaInfo
					{
						Nombre = "Parque Urbi Villa del Rey I",
						Zona = "Blvd. Colonial",
						Referencias = "Antonio Caso - Montecarlo - Calle 200",
						Hora = "6:40",
						DetalleTiempo = "Aquí subes"
					},
					new ParadaInfo
					{
						Nombre = "Blvd. Justo Sierra y Las Torres",
						Zona = "Zona Poniente",
						Referencias = "Recorrido hacia Plaza 300",
						Hora = "6:55",
						DetalleTiempo = "+15 min"
					},
					new ParadaInfo
					{
						Nombre = "Plaza 300 y Michoacán",
						Zona = "Zona Sur",
						Referencias = "Baja por Michoacán hacia la 400",
						Hora = "7:08",
						DetalleTiempo = "+28 min",
						EsTuParada = true
					},
					new ParadaInfo
					{
						Nombre = "Calle 400 y Norman E. Borlaug",
						Zona = "Acceso Sur",
						Referencias = "Incorporación directa a Borlaug",
						Hora = "7:17",
						DetalleTiempo = "+37 min"
					},
					new ParadaInfo
					{
						Nombre = "UTS",
						Zona = "Zona Universitaria",
						Referencias = "Entrada principal UTS",
						Hora = "7:25",
						DetalleTiempo = "+45 min"
					}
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
					new ParadaInfo
					{
						Nombre = "Blvd. Villa Bonita (C. California)",
						Zona = "Villa Bonita",
						Referencias = "Sale por C. California y C. Niños Héroes",
						Hora = "6:20",
						DetalleTiempo = "Aquí subes"
					},
					new ParadaInfo
					{
						Nombre = "Esperanza",
						Zona = "Comisaría Esperanza",
						Referencias = "Toma Carretera Internacional hacia el sur",
						Hora = "6:35",
						DetalleTiempo = "+15 min"
					},
					new ParadaInfo
					{
						Nombre = "Calle Jalisco y CTM",
						Zona = "Zona Oriente/Sur",
						Referencias = "Recorre Calle Jalisco y cruza CTM",
						Hora = "7:02",
						DetalleTiempo = "+42 min",
						EsTuParada = true
					},
					new ParadaInfo
					{
						Nombre = "Norman E. Borlaug",
						Zona = "Acceso UTS",
						Referencias = "Tramo directo hacia la universidad",
						Hora = "7:16",
						DetalleTiempo = "+56 min"
					},
					new ParadaInfo
					{
						Nombre = "UTS",
						Zona = "Zona Universitaria",
						Referencias = "Entrada principal UTS",
						Hora = "7:25",
						DetalleTiempo = "+65 min"
					}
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
					new ParadaInfo
					{
						Nombre = "Villa Juárez",
						Zona = "Punto de partida",
						Referencias = "Salida desde Villa Juárez",
						Hora = "6:30",
						DetalleTiempo = "Aquí subes"
					},
					new ParadaInfo
					{
						Nombre = "Tobarito / Marte R. Gómez",
						Zona = "Valle del Yaqui",
						Referencias = "Paso por Tobarito rumbo al norte",
						Hora = "6:48",
						DetalleTiempo = "+18 min"
					},
					new ParadaInfo
					{
						Nombre = "Calle 900 y Calle 600",
						Zona = "Entronque Sur",
						Referencias = "Incorporación hacia Norman E. Borlaug",
						Hora = "7:08",
						DetalleTiempo = "+38 min",
						EsTuParada = true
					},
					new ParadaInfo
					{
						Nombre = "Norman E. Borlaug",
						Zona = "Acceso UTS",
						Referencias = "Tramo directo a la universidad",
						Hora = "7:18",
						DetalleTiempo = "+48 min"
					},
					new ParadaInfo
					{
						Nombre = "UTS",
						Zona = "Zona Universitaria",
						Referencias = "Entrada principal UTS",
						Hora = "7:25",
						DetalleTiempo = "+55 min"
					}
				}
			}
		};
	}

	private void SeleccionarRuta(RutaItem ruta)
	{
		_rutaActual = ruta;
		foreach (RutaItem rutasVisible in _rutasVisibles)
		{
			bool flag = rutasVisible == ruta;
			rutasVisible.FondoTarjeta = (flag ? Color.FromArgb("#FFF6F2") : Color.FromArgb("#F7F8FA"));
			rutasVisible.BordeTarjeta = (flag ? rutasVisible.ColorDistintivo : Colors.Transparent);
		}
		LblOrigenRuta.Text = ruta.Origen;
		LblSubtituloZona.Text = ruta.SubtituloZona;
		LblTituloLugares.Text = "Lugares por donde pasa · " + ruta.NumeroRuta;
		BtnElegirRuta.Text = "Monitorear Ruta " + ruta.NumeroRuta;
		LblTituloCroquisFull.Text = "Ruta " + ruta.NumeroRuta;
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
		LblTituloCroquisFull.Text = "Ruta " + ruta.NumeroRuta;
		ImgCroquisRuta.Source = ruta.ImagenCroquis;
		ImgCroquisRuta.WidthRequest = 420.0;
		BtnZoomCroquis.Text = "\ud83d\udd0d Zoom +";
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
		ImgCroquisRuta.WidthRequest = (_croquisAmpliado ? 820 : 420);
		BtnZoomCroquis.Text = (_croquisAmpliado ? "\ud83d\udd0d Zoom -" : "\ud83d\udd0d Zoom +");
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
		BtnCambiarVista.Text = (_mostrandoMapa ? "\ud83d\udccb Ver lugares" : "\ud83d\uddfa\ufe0f Ver mapa");
	}

	private async void OnAbrirTodasLasRutasClicked(object? sender, EventArgs e)
	{
		await RefrescarDesdeBaseDeDatosAsync();
		ModalTodasLasRutas.IsVisible = true;
	}

	private void OnCerrarTodasLasRutasClicked(object? sender, EventArgs e)
	{
		ModalTodasLasRutas.IsVisible = false;
	}

	private async void OnAplicarSeleccionRutasClicked(object? sender, EventArgs e)
	{
		foreach (RutaItem item in _todasLasRutasModal)
		{
			await _dbService.ActualizarRutaAsync(RutaEntidad.DesdeRutaItem(item));
		}
		await RefrescarDesdeBaseDeDatosAsync(seleccionarPrimeraSiNoHayActual: true);
		ModalTodasLasRutas.IsVisible = false;
	}

	private async void OnElegirRutaClicked(object? sender, EventArgs e)
	{
		await Navigation.PushAsync(new EnVivoPage(_rutaActual));
	}

}
