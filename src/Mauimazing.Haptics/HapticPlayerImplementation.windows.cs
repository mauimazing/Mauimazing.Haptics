namespace Mauimazing.Haptics;

internal sealed partial class HapticPlayerImplementation
{
	public bool IsSupported => false;

	private static partial void PlayCore(SystemHaptic haptic)
	{
		// No haptic hardware, so there's nothing to play.
	}

	private static partial void PlayCore(HapticPattern pattern)
	{
	}
}
