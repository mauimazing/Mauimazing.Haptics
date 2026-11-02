namespace Mauimazing.Haptics;

/// <summary>
/// Plays haptic feedback on the current device.
/// </summary>
/// <remarks>
/// Use <see cref="HapticPlayer.Default"/> for static access, or register the player with
/// <see cref="MauiAppBuilderExtensions.UseMauimazingHaptics(MauiAppBuilder)"/> and inject <see cref="IHapticPlayer"/>.
/// </remarks>
public interface IHapticPlayer
{
	/// <summary>
	/// Gets a value indicating whether the current device has hardware that can play haptic feedback.
	/// </summary>
	bool IsSupported { get; }

	/// <summary>
	/// Plays a system haptic.
	/// </summary>
	/// <param name="haptic">The system haptic to play.</param>
	/// <remarks>
	/// The haptic plays in the background, so this method returns immediately, and you can call it from any thread.
	/// You don't need to check <see cref="IsSupported"/> first: on devices without haptic hardware, nothing happens.
	/// The platform can also skip the haptic, for example when the user has turned off system haptics or touch
	/// feedback in the device settings.
	/// </remarks>
	/// <exception cref="ArgumentOutOfRangeException"><paramref name="haptic"/> is not a defined <see cref="SystemHaptic"/> value.</exception>
	void Play(SystemHaptic haptic);

	/// <summary>
	/// Plays a custom pattern of taps and buzzes.
	/// </summary>
	/// <param name="pattern">The pattern to play.</param>
	/// <remarks>
	/// <para>
	/// The pattern plays in the background, so this method returns immediately, and you can call it from any thread.
	/// Playing a pattern stops the pattern that is playing. You don't need to check <see cref="IsSupported"/> first: on
	/// devices without haptic hardware, nothing happens. The platform can also skip the pattern, for example when the
	/// user has turned off vibration in the device settings, or when the platform can't play the pattern.
	/// </para>
	/// <para>
	/// iOS plays intensity and sharpness exactly. Android can't set sharpness directly, so it picks the closest haptic
	/// primitive for each tap, and plays buzzes with their intensity only.
	/// </para>
	/// </remarks>
	/// <exception cref="ArgumentNullException"><paramref name="pattern"/> is <see langword="null"/>.</exception>
	void Play(HapticPattern pattern);
}
