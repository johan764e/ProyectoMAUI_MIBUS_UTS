namespace MAUI_MIBUS_UTS;

public class ParadaInfo
{
    public string Nombre { get; set; } = "";
    public double Lat { get; set; }
    public double Lon { get; set; }
}

public class RutaInfo
{
    public string Nombre { get; set; } = "";
    public string Salida { get; set; } = "";
    public string Llegada { get; set; } = "7:25 a.m.";
    public string Imagen { get; set; } = "";

    // Paradas de la ruta en orden (lat/lon). Se dibuja la línea y un autobús en cada parada.
    public List<ParadaInfo> Paradas { get; set; } = new();
}
