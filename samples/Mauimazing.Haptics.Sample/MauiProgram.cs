using Microsoft.Extensions.Logging;

namespace Mauimazing.Haptics.Sample;

public static class MauiProgram
{
	public static MauiApp CreateMauiApp()
	{
		var builder = MauiApp.CreateBuilder();
		builder
			.UseMauiApp<App>()
			// Registers IHapticPlayer so you can inject it. HapticPlayer.Default works without this.
			.UseMauimazingHaptics()
			.ConfigureFonts(fonts =>
			{
				fonts.AddFont("Manrope-Medium.ttf", "ManropeMedium");
				fonts.AddFont("Manrope-Bold.ttf", "ManropeBold");
				fonts.AddFont("Manrope-ExtraBold.ttf", "ManropeExtraBold");
			});

		builder.Services.AddTransient<MainViewModel>();
		builder.Services.AddTransient<MainPage>();

#if DEBUG
		builder.Logging.AddDebug();
#endif

		return builder.Build();
	}
}
