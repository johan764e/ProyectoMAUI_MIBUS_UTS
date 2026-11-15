using Microsoft.Maui.Graphics;

namespace MAUI_MIBUS_UTS;

// Mapa dibujado a mano (simulado): calles, ruta, paradas y un autobús en movimiento.
public class MapaSimulado : IDrawable
{
    // Paradas en coordenadas relativas (0 a 1) dentro del cuadro
    public (string Nombre, float X, float Y)[] Paradas { get; set; } =
    {
        ("Terminal Central",   0.08f, 0.82f),
        ("Plaza Principal",    0.25f, 0.62f),
        ("Hospital General",   0.45f, 0.62f),
        ("Parque Industrial",  0.62f, 0.34f),
        ("Universidad",        0.88f, 0.16f),
    };

    // 0 = inicio de la ruta, 1 = final
    public float Progreso { get; set; }

    public void Draw(ICanvas canvas, RectF r)
    {
        // Fondo
        canvas.FillColor = Color.FromArgb("#EEEAF3");
        canvas.FillRectangle(r);

        // Parques (manchas verdes)
        canvas.FillColor = Color.FromArgb("#D9E8D2");
        canvas.FillRoundedRectangle(r.Width * 0.38f, r.Height * 0.08f, r.Width * 0.16f, r.Height * 0.22f, 8);
        canvas.FillRoundedRectangle(r.Width * 0.06f, r.Height * 0.12f, r.Width * 0.14f, r.Height * 0.18f, 8);

        // Calles
        canvas.StrokeColor = Colors.White;
        canvas.StrokeSize = 12;
        for (int i = 1; i < 6; i++)
        {
            float x = r.Width * i / 6f;
            canvas.DrawLine(x, 0, x, r.Height);
        }
        for (int i = 1; i < 4; i++)
        {
            float y = r.Height * i / 4f;
            canvas.DrawLine(0, y, r.Width, y);
        }

        // Puntos de la ruta en pixeles
        var pts = Paradas.Select(p => new PointF(p.X * r.Width, p.Y * r.Height)).ToArray();

        // Línea de la ruta
        var ruta = new PathF();
        ruta.MoveTo(pts[0].X, pts[0].Y);
        for (int i = 1; i < pts.Length; i++)
            ruta.LineTo(pts[i].X, pts[i].Y);

        canvas.StrokeColor = Color.FromArgb("#C8451A");
        canvas.StrokeSize = 6;
        canvas.StrokeLineJoin = LineJoin.Round;
        canvas.StrokeLineCap = LineCap.Round;
        canvas.DrawPath(ruta);

        // Paradas con nombre
        canvas.FontSize = 11;
        canvas.FontColor = Color.FromArgb("#333333");
        for (int i = 0; i < pts.Length; i++)
        {
            canvas.FillColor = Colors.White;
            canvas.FillCircle(pts[i].X, pts[i].Y, 7);
            canvas.StrokeColor = Color.FromArgb("#C8451A");
            canvas.StrokeSize = 3;
            canvas.DrawCircle(pts[i].X, pts[i].Y, 7);

            float lx = Math.Clamp(pts[i].X - 55, 0, Math.Max(0, r.Width - 110));
            canvas.DrawString(Paradas[i].Nombre, lx, pts[i].Y - 30, 110, 16,
                HorizontalAlignment.Center, VerticalAlignment.Center);
        }

        // Autobús que avanza por la ruta
        var bus = PuntoEnRuta(pts, Progreso);
        canvas.FillColor = Color.FromArgb("#59358C");
        canvas.FillRoundedRectangle(bus.X - 15, bus.Y - 11, 30, 22, 6);
        canvas.FillColor = Color.FromArgb("#E9E2F2");
        canvas.FillRoundedRectangle(bus.X - 11, bus.Y - 8, 22, 8, 2);
        canvas.FillColor = Color.FromArgb("#282828");
        canvas.FillCircle(bus.X - 8, bus.Y + 11, 3.5f);
        canvas.FillCircle(bus.X + 8, bus.Y + 11, 3.5f);
    }

    private static PointF PuntoEnRuta(PointF[] pts, float progreso)
    {
        float total = 0;
        for (int i = 1; i < pts.Length; i++)
            total += Distancia(pts[i - 1], pts[i]);

        float recorrido = Math.Clamp(progreso, 0f, 1f) * total;
        for (int i = 1; i < pts.Length; i++)
        {
            float tramo = Distancia(pts[i - 1], pts[i]);
            if (recorrido <= tramo && tramo > 0)
            {
                float t = recorrido / tramo;
                return new PointF(
                    pts[i - 1].X + (pts[i].X - pts[i - 1].X) * t,
                    pts[i - 1].Y + (pts[i].Y - pts[i - 1].Y) * t);
            }
            recorrido -= tramo;
        }
        return pts[^1];
    }

    private static float Distancia(PointF a, PointF b)
    {
        float dx = b.X - a.X, dy = b.Y - a.Y;
        return MathF.Sqrt(dx * dx + dy * dy);
    }
}
