namespace MAUI_MIBUS_UTS;

public class ParadaInfo
{
    public string Nombre { get; set; } = string.Empty;
    public string Zona { get; set; } = string.Empty;
    public string Referencias { get; set; } = string.Empty;
    public string Hora { get; set; } = string.Empty;
    public string DetalleTiempo { get; set; } = string.Empty;
    public bool EsTuParada { get; set; }
}

public class RutaInfo
{
    // Propiedades usadas por MainPage y EnVivoPage
    public string NumeroRuta { get; set; } = string.Empty;
    public string Duracion { get; set; } = string.Empty;
    public string Etiqueta { get; set; } = string.Empty;
    public string SubtituloZona { get; set; } = string.Empty;
    public Color ColorDistintivo { get; set; } = Colors.OrangeRed;
    public List<ParadaInfo> Paradas { get; set; } = new();

    // Propiedades originales requeridas por RutaDetallePage
    public string Nombre { get; set; } = string.Empty;
    public string Salida { get; set; } = string.Empty;
    public string Llegada { get; set; } = string.Empty;
    public string Imagen { get; set; } = string.Empty;
}