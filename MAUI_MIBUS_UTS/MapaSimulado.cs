using Microsoft.Maui.Graphics;

namespace MAUI_MIBUS_UTS;

public class MapaSimulado : IDrawable
{
	public bool ModoEnVivo { get; set; }

	public Color ColorRuta { get; set; } = Color.FromArgb("#D34E18");

	public void Draw(ICanvas canvas, RectF dirtyRect)
	{
		canvas.FillColor = Color.FromArgb("#EFECE6");
		canvas.FillRectangle(dirtyRect);
		canvas.StrokeColor = Colors.White;
		canvas.StrokeSize = 10f;
		for (float num = 40f; num < dirtyRect.Width; num += 70f)
		{
			canvas.DrawLine(num, 0f, num, dirtyRect.Height);
		}
		for (float num2 = 60f; num2 < dirtyRect.Height; num2 += 65f)
		{
			canvas.DrawLine(0f, num2, dirtyRect.Width, num2);
		}
		canvas.FillColor = Color.FromArgb("#D7E6D1");
		canvas.FillRoundedRectangle(215f, 135f, 60f, 55f, 6f);
		canvas.FillRoundedRectangle(295f, 255f, 60f, 55f, 6f);
		canvas.StrokeColor = ColorRuta;
		canvas.StrokeSize = 5f;
		canvas.StrokeLineJoin = LineJoin.Round;
		PathF pathF = new PathF();
		pathF.MoveTo(90f, 320f);
		pathF.LineTo(140f, 320f);
		pathF.LineTo(140f, 260f);
		pathF.LineTo(210f, 260f);
		pathF.LineTo(210f, 200f);
		pathF.LineTo(280f, 200f);
		pathF.LineTo(280f, 140f);
		pathF.LineTo(330f, 140f);
		canvas.DrawPath(pathF);
		DibujarParada(canvas, 90f, 320f, esExtremo: true);
		DibujarParada(canvas, 140f, 280f, esExtremo: false);
		DibujarParada(canvas, 210f, 215f, esExtremo: false);
		DibujarParada(canvas, 280f, 155f, esExtremo: false);
		DibujarParada(canvas, 330f, 140f, esExtremo: true);
		canvas.FillColor = Color.FromArgb("#1E242B");
		canvas.FillCircle(115f, 320f, 11f);
		canvas.FillColor = Colors.White;
		canvas.FillRoundedRectangle(109f, 314f, 12f, 12f, 2f);
		if (ModoEnVivo)
		{
			canvas.StrokeColor = Color.FromArgb("#2F6FED");
			canvas.StrokeSize = 2f;
			canvas.StrokeDashPattern = new float[2] { 4f, 4f };
			canvas.DrawLine(210f, 215f, 245f, 235f);
			canvas.StrokeDashPattern = null;
			canvas.FillColor = Color.FromArgb("#332F6FED");
			canvas.FillCircle(245f, 235f, 18f);
			canvas.FillColor = Color.FromArgb("#2F6FED");
			canvas.FillCircle(245f, 235f, 6f);
			canvas.StrokeColor = Colors.White;
			canvas.StrokeSize = 2f;
			canvas.DrawCircle(245f, 235f, 6f);
		}
	}

	private void DibujarParada(ICanvas canvas, float x, float y, bool esExtremo)
	{
		canvas.FillColor = (esExtremo ? ColorRuta : Colors.White);
		canvas.FillCircle(x, y, 6f);
		canvas.StrokeColor = ColorRuta;
		canvas.StrokeSize = 2.5f;
		canvas.DrawCircle(x, y, 6f);
	}
}
