namespace Mauimazing.Haptics;

// Platform-neutral target (net10.0): used by unit tests and non-MAUI consumers. No haptic hardware.
internal sealed partial class HapticPlayerImplementation
{
	public bool IsSupported => false;
}
