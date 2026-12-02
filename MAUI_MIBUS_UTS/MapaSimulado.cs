namespace MAUI_MIBUS_UTS;

public class MapaSimulado : IDrawable
{
    public bool ModoEnVivo { get; set; }
    public Color ColorRuta { get; set; } = Color.FromArgb("#D34E18");

    public void Draw(ICanvas canvas, RectF dirtyRect)
    {
        // 1. Fondo beige claro
        canvas.FillColor = Color.FromArgb("#EFECE6");
        canvas.FillRectangle(dirtyRect);

        // 2. Cuadrícula de calles blancas
        canvas.StrokeColor = Colors.White;
        canvas.StrokeSize = 10;
        for (float x = 40; x < dirtyRect.Width; x += 70)
            canvas.DrawLine(x, 0, x, dirtyRect.Height);
        for (float y = 60; y < dirtyRect.Height; y += 65)
            canvas.DrawLine(0, y, dirtyRect.Width, y);

        // 3. Parques (zonas verdes)
        canvas.FillColor = Color.FromArgb("#D7E6D1");
        canvas.FillRoundedRectangle(215, 135, 60, 55, 6);
        canvas.FillRoundedRectangle(295, 255, 60, 55, 6);

        // 4. Trayecto escalonado de la ruta
        canvas.StrokeColor = ColorRuta;
        canvas.StrokeSize = 5;
        canvas.StrokeLineJoin = LineJoin.Round;

        var path = new PathF();
        path.MoveTo(90, 320);  // Terminal Central
        path.LineTo(140, 320);
        path.LineTo(140, 260); // Plaza Principal
        path.LineTo(210, 260);
        path.LineTo(210, 200); // Hospital General
        path.LineTo(280, 200);
        path.LineTo(280, 140); // Parque Industrial
        path.LineTo(330, 140); // Universidad
        canvas.DrawPath(path);

        // 5. Puntos de parada
        DibujarParada(canvas, 90, 320, true);
        DibujarParada(canvas, 140, 280, false);
        DibujarParada(canvas, 210, 215, false);
        DibujarParada(canvas, 280, 155, false);
        DibujarParada(canvas, 330, 140, true);

        // 6. Ícono simulado del camión en ruta
        canvas.FillColor = Color.FromArgb("#1E242B");
        canvas.FillCircle(115, 320, 11);
        canvas.FillColor = Colors.White;
        canvas.FillRoundedRectangle(109, 314, 12, 12, 2);

        // 7. Ubicación del usuario en Modo En Vivo
        if (ModoEnVivo)
        {
            canvas.StrokeColor = Color.FromArgb("#2F6FED");
            canvas.StrokeSize = 2;
            canvas.StrokeDashPattern = new float[] { 4, 4 };
            canvas.DrawLine(210, 215, 245, 235);
            canvas.StrokeDashPattern = null;

            canvas.FillColor = Color.FromArgb("#332F6FED");
            canvas.FillCircle(245, 235, 18);
            canvas.FillColor = Color.FromArgb("#2F6FED");
            canvas.FillCircle(245, 235, 6);
            canvas.StrokeColor = Colors.White;
            canvas.StrokeSize = 2;
            canvas.DrawCircle(245, 235, 6);
        }
    }

    private void DibujarParada(ICanvas canvas, float x, float y, bool esExtremo)
    {
        canvas.FillColor = esExtremo ? ColorRuta : Colors.White;
        canvas.FillCircle(x, y, 6);
        canvas.StrokeColor = ColorRuta;
        canvas.StrokeSize = 2.5f;
        canvas.DrawCircle(x, y, 6);
    }
}