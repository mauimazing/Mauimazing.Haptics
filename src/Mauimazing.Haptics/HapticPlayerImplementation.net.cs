namespace Mauimazing.Haptics;

// Platform-neutral target (net10.0): used by unit tests and non-MAUI consumers. No haptic hardware.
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
