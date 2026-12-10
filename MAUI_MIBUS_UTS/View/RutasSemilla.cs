using Microsoft.Maui.Graphics;

namespace MAUI_MIBUS_UTS.Data;

/// <summary>Rutas iniciales que se siembran en SQLite la primera vez.</summary>
public static class RutasSemilla
{
	public static List<RutaItem> CrearTodasLasRutasUTS()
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
}
