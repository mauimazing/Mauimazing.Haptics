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
}
