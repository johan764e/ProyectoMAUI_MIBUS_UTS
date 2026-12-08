using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Logging;
using Microsoft.Maui.Controls.Hosting;
using Microsoft.Maui.Hosting;

namespace MAUI_MIBUS_UTS;

public static class MauiProgram
{
	public static MauiApp CreateMauiApp()
	{
		MauiAppBuilder mauiAppBuilder = MauiApp.CreateBuilder();
		mauiAppBuilder.UseMauiApp<App>().ConfigureFonts((IFontCollection fonts) =>
		{
			fonts.AddFont("OpenSans-Regular.ttf", "OpenSansRegular");
			fonts.AddFont("OpenSans-Semibold.ttf", "OpenSansSemibold");
		});
		mauiAppBuilder.Services.AddSingleton<RutasDatabaseService>();
		DebugLoggerFactoryExtensions.AddDebug(mauiAppBuilder.Logging);
		return mauiAppBuilder.Build();
	}
}
