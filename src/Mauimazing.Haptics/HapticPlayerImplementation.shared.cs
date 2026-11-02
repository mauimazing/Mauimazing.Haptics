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

	public void Play(HapticPattern pattern)
	{
		ArgumentNullException.ThrowIfNull(pattern);

		PlayCore(pattern);
	}

	/// <summary>
	/// Plays <paramref name="haptic"/> on the current platform. <see cref="Play(SystemHaptic)"/> has already validated it.
	/// </summary>
	private static partial void PlayCore(SystemHaptic haptic);

	/// <summary>
	/// Plays <paramref name="pattern"/> on the current platform. <see cref="Play(HapticPattern)"/> has already validated it.
	/// </summary>
	private static partial void PlayCore(HapticPattern pattern);
}
