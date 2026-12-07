using System.Text.Json;
using SQLite;

namespace MAUI_MIBUS_UTS;

public class RutaEntidad
{
    [PrimaryKey, AutoIncrement]
    public int Id { get; set; }

    public string NumeroRuta { get; set; } = string.Empty;
    public string Origen { get; set; } = string.Empty;
    public string Duracion { get; set; } = string.Empty;
    public string Etiqueta { get; set; } = string.Empty;
    public string SubtituloZona { get; set; } = string.Empty;
    public string ImagenCroquis { get; set; } = string.Empty;
    public string ColorHex { get; set; } = "#007A53";
    public bool Monitorear { get; set; }
    public string ParadasJson { get; set; } = "[]";

    [Ignore]
    public List<ParadaInfo> Paradas
    {
        get => string.IsNullOrWhiteSpace(ParadasJson)
            ? new List<ParadaInfo>()
            : JsonSerializer.Deserialize<List<ParadaInfo>>(ParadasJson) ?? new List<ParadaInfo>();
        set => ParadasJson = JsonSerializer.Serialize(value);
    }

    public static RutaEntidad DesdeRutaItem(RutaItem item)
    {
        return new RutaEntidad
        {
            Id = item.Id,
            NumeroRuta = item.NumeroRuta,
            Origen = item.Origen,
            Duracion = item.Duracion,
            Etiqueta = item.Etiqueta,
            SubtituloZona = item.SubtituloZona,
            ImagenCroquis = item.ImagenCroquis,
            ColorHex = item.ColorDistintivo.ToHex(),
            Monitorear = item.Monitorear,
            Paradas = item.Paradas
        };
    }

    public RutaItem AItem()
    {
        Color color;
        try
        {
            color = Color.FromArgb(string.IsNullOrWhiteSpace(ColorHex) ? "#007A53" : ColorHex);
        }
        catch
        {
            color = Color.FromArgb("#007A53");
        }

        return new RutaItem
        {
            Id = Id,
            NumeroRuta = NumeroRuta,
            Origen = Origen,
            Duracion = Duracion,
            Etiqueta = Etiqueta,
            SubtituloZona = SubtituloZona,
            ImagenCroquis = ImagenCroquis,
            ColorDistintivo = color,
            Monitorear = Monitorear,
            Paradas = Paradas,
            Nombre = NumeroRuta,
            Salida = Etiqueta,
            Llegada = "7:25 A.M.",
            Imagen = ImagenCroquis
        };
    }
}

public class RutasDatabaseService
{
    private SQLiteAsyncConnection? _db;

    private async Task InitAsync()
    {
        if (_db is not null)
            return;

        string dbPath = Path.Combine(FileSystem.AppDataDirectory, "mibus_uts.db3");
        _db = new SQLiteAsyncConnection(dbPath);
        await _db.CreateTableAsync<RutaEntidad>();
    }

    public async Task SembrarSiEstaVaciaAsync(IEnumerable<RutaEntidad> rutasIniciales)
    {
        await InitAsync();
        int total = await _db!.Table<RutaEntidad>().CountAsync();
        if (total == 0)
        {
            await _db.InsertAllAsync(rutasIniciales);
        }
    }

    public async Task<int> CrearRutaAsync(RutaEntidad ruta)
    {
        await InitAsync();
        return await _db!.InsertAsync(ruta);
    }

    public async Task<List<RutaEntidad>> ObtenerRutasAsync()
    {
        await InitAsync();
        return await _db!.Table<RutaEntidad>().OrderBy(r => r.Id).ToListAsync();
    }

    public async Task<int> ActualizarRutaAsync(RutaEntidad ruta)
    {
        await InitAsync();
        return await _db!.UpdateAsync(ruta);
    }

    public async Task<int> EliminarRutaAsync(RutaEntidad ruta)
    {
        await InitAsync();
        return await _db!.DeleteAsync(ruta);
    }
}