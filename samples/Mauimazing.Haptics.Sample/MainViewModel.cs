using System.Windows.Input;

namespace Mauimazing.Haptics.Sample;

/// <summary>
/// Shows what Mauimazing.Haptics reports on the current device, and plays its haptics.
/// </summary>
public sealed class MainViewModel
{
	public MainViewModel(IHapticPlayer hapticPlayer)
	{
		ArgumentNullException.ThrowIfNull(hapticPlayer);

		// Dependency injection: UseMauimazingHaptics() in MauiProgram.cs registers IHapticPlayer.
		IsSupported = hapticPlayer.IsSupported;

		// Static access, for code that doesn't use dependency injection.
		var staticIsSupported = HapticPlayer.Default.IsSupported;

		// Both routes resolve to the same instance.
		var isSameInstance = ReferenceEquals(hapticPlayer, HapticPlayer.Default);

		InjectedResult = FormatBool(IsSupported);
		StaticResult = FormatBool(staticIsSupported);
		SameInstanceResult = FormatBool(isSameInstance);

		var device = DeviceInfo.Current;
		StatusGlyph = IsSupported ? "✓" : "✕";
		StatusTitle = IsSupported ? "Haptics supported" : "Haptics not supported";
		StatusDetail = GetStatusDetail(IsSupported, device);

		Platform = $"{device.Platform} {device.VersionString}";
		Model = $"{device.Manufacturer} {device.Model}";
		Idiom = device.Idiom.ToString();
		DeviceKind = device.DeviceType == DeviceType.Virtual ? "Emulator or simulator" : "Physical device";
		PlayCommand = new Command<SystemHaptic>(hapticPlayer.Play);
		PlayPatternCommand = new Command<HapticPattern>(hapticPlayer.Play);
		PlayTapCommand = new Command(() => hapticPlayer.Play(new HapticPattern(
		[
			HapticEvent.Tap((float)Intensity, (float)Sharpness),
		])));
		PlayBuzzCommand = new Command(() => hapticPlayer.Play(new HapticPattern(
		[
			HapticEvent.Buzz((float)Intensity, (float)Sharpness, TimeSpan.FromMilliseconds(500)),
		])));
	}

	public ICommand PlayCommand { get; }

	public ICommand PlayPatternCommand { get; }

	public ICommand PlayTapCommand { get; }

	public ICommand PlayBuzzCommand { get; }

	public double Intensity { get; set; } = 1;

	public double Sharpness { get; set; } = 0.5;

	public bool IsSupported { get; }

	public string StatusGlyph { get; }

	public string StatusTitle { get; }

	public string StatusDetail { get; }

	public string InjectedResult { get; }

	public string StaticResult { get; }

	public string SameInstanceResult { get; }

	public string Platform { get; }

	public string Model { get; }

	public string Idiom { get; }

	public string DeviceKind { get; }

	private static string FormatBool(bool value) => value ? "true" : "false";

	private static string GetStatusDetail(bool isSupported, IDeviceInfo device)
	{
		var isVirtual = device.DeviceType == DeviceType.Virtual;

		if (device.Platform == DevicePlatform.iOS)
		{
			if (isSupported)
			{
				return "This iPhone has a Taptic Engine, so your app can play haptic feedback.";
			}

			if (isVirtual)
			{
				return "The iOS Simulator has no Taptic Engine. Run the app on a physical iPhone to test haptics.";
			}

			return device.Idiom == DeviceIdiom.Tablet
				? "iPads have no Taptic Engine, so haptics aren't available."
				: "This device has no Taptic Engine, so haptics aren't available.";
		}

		if (device.Platform == DevicePlatform.Android)
		{
			if (isSupported)
			{
				return isVirtual
					? "This emulator reports a vibrator, but you only feel haptics on a physical phone."
					: "This device has a vibrator, so your app can play haptic feedback.";
			}

			return isVirtual
				? "This emulator reports no vibrator. Run the app on a physical Android phone to test haptics."
				: "This device reports no vibrator, so haptics aren't available.";
		}

		return isSupported
			? "This device can play haptic feedback."
			: "This platform has no haptic hardware.";
	}
}
