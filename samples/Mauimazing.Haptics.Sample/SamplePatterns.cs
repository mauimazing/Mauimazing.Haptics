namespace Mauimazing.Haptics.Sample;

/// <summary>
/// Example haptic patterns built from taps and buzzes.
/// </summary>
public static class SamplePatterns
{
	public static HapticPattern Heartbeat { get; } = new(
	[
		HapticEvent.Tap(intensity: 1f, sharpness: 0.3f),
		HapticEvent.Tap(intensity: 0.6f, sharpness: 0.2f, time: TimeSpan.FromMilliseconds(150)),
		HapticEvent.Tap(intensity: 1f, sharpness: 0.3f, time: TimeSpan.FromMilliseconds(800)),
		HapticEvent.Tap(intensity: 0.6f, sharpness: 0.2f, time: TimeSpan.FromMilliseconds(950)),
	]);

	public static HapticPattern Knock { get; } = new(
	[
		HapticEvent.Tap(intensity: 0.8f, sharpness: 0.6f),
		HapticEvent.Tap(intensity: 0.8f, sharpness: 0.6f, time: TimeSpan.FromMilliseconds(150)),
		HapticEvent.Tap(intensity: 0.8f, sharpness: 0.6f, time: TimeSpan.FromMilliseconds(300)),
	]);

	public static HapticPattern RampUp { get; } = new(
	[
		HapticEvent.Tap(intensity: 0.2f, sharpness: 0.5f),
		HapticEvent.Tap(intensity: 0.4f, sharpness: 0.6f, time: TimeSpan.FromMilliseconds(100)),
		HapticEvent.Tap(intensity: 0.6f, sharpness: 0.7f, time: TimeSpan.FromMilliseconds(200)),
		HapticEvent.Tap(intensity: 0.8f, sharpness: 0.8f, time: TimeSpan.FromMilliseconds(300)),
		HapticEvent.Tap(intensity: 1f, sharpness: 0.9f, time: TimeSpan.FromMilliseconds(400)),
	]);

	public static HapticPattern Rumble { get; } = new(
	[
		HapticEvent.Buzz(intensity: 0.6f, sharpness: 0.1f, duration: TimeSpan.FromMilliseconds(600)),
	]);

	public static HapticPattern Explosion { get; } = new(
	[
		HapticEvent.Tap(intensity: 1f, sharpness: 1f),
		HapticEvent.Buzz(intensity: 0.8f, sharpness: 0.3f, duration: TimeSpan.FromMilliseconds(100)),
		HapticEvent.Buzz(intensity: 0.5f, sharpness: 0.2f, duration: TimeSpan.FromMilliseconds(150), time: TimeSpan.FromMilliseconds(100)),
		HapticEvent.Buzz(intensity: 0.25f, sharpness: 0.1f, duration: TimeSpan.FromMilliseconds(200), time: TimeSpan.FromMilliseconds(250)),
	]);
}
