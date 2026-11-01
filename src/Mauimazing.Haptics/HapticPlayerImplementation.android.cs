using Android.Content;
using Android.OS;

namespace Mauimazing.Haptics;

internal sealed partial class HapticPlayerImplementation
{
	private readonly Vibrator? _vibrator = GetVibrator();

	public bool IsSupported => _vibrator?.HasVibrator ?? false;

	private static Vibrator? GetVibrator()
	{
		var context = Android.App.Application.Context;

		if (OperatingSystem.IsAndroidVersionAtLeast(31))
		{
			return (context.GetSystemService(Context.VibratorManagerService) as VibratorManager)?.DefaultVibrator;
		}

		return context.GetSystemService(Context.VibratorService) as Vibrator;
	}
}
