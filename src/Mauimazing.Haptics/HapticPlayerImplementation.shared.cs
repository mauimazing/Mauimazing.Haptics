namespace Mauimazing.Haptics;

/// <summary>
/// Platform implementation of <see cref="IHapticPlayer"/>. Platform-specific members live in the platform partial files.
/// </summary>
internal sealed partial class HapticPlayerImplementation : IHapticPlayer
{
	public void Play(SystemHaptic haptic)
	{
		if (!Enum.IsDefined(haptic))
		{
			throw new ArgumentOutOfRangeException(nameof(haptic), haptic, $"The value is not a defined {nameof(SystemHaptic)}.");
		}

		PlayCore(haptic);
	}

	/// <summary>
	/// Plays <paramref name="haptic"/> on the current platform. <see cref="Play"/> has already validated it.
	/// </summary>
	private static partial void PlayCore(SystemHaptic haptic);
}
