# Recuperación de MAUI_MIBUS_UTS (desde override.rar)

Fuente: la carpeta `override/arm64-v8a` (despliegue rápido de Android) que contiene
`MAUI_MIBUS_UTS.dll` compilado en Debug.

## Qué se recuperó
- **XAML original completo** (App, AppShell, MainPage, EnVivoPage, PermisosPage,
  RutaDetallePage, Colors, Styles): venía embebido tal cual en el DLL.
- **C# descompilado con ILSpy**: MainPage, EnVivoPage, RutaDetallePage, PermisosPage,
  App, AppShell, MapaSimulado, MauiProgram, RutaInfo/RutaItem/ParadaInfo,
  RutaModel, RutaEntidad, RutasDatabaseService, MainActivity, MainApplication.

## Qué NO se recuperó (hay que volver a ponerlo)
- Comentarios, nombres de variables locales y formato original (el descompilador los reconstruye).
- Imágenes: ruta_cajeme.png, ruta_central_autobuses.png, ruta_fundicion.png,
  ruta_miravalle.png, ruta_oscar_russo_vogel.png, ruta_providencia.png,
  ruta_pueblo_yaqui.png, ruta_san_ignacio_pueblo_yaqui.png, ruta_urbi_villa.png,
  ruta_villa_bonita_esperanza.png, ruta_villa_juarez_tobarito.png (+ iconos/splash).
- Fuentes OpenSans-Regular.ttf y OpenSans-Semibold.ttf.
- AndroidManifest.xml, .csproj original (se dejó uno reconstruido), .sln, Platforms/Windows/App.xaml.cs.

## Pendiente de revisar al abrirlo en Visual Studio
- Compilar y corregir cualquier detalle menor del código descompilado.
- Confirmar versiones de NuGet en el .csproj.
