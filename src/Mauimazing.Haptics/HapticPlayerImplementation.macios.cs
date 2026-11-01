using CoreHaptics;

namespace Mauimazing.Haptics;

internal sealed partial class HapticPlayerImplementation
{
	// False on the simulator, iPads and Macs: they have no Taptic Engine.
	public bool IsSupported { get; } = CHHapticEngine.GetHardwareCapabilities().SupportsHaptics;
}
