namespace Mauimazing.Haptics;

/// <summary>
/// Specifies the kind of a <see cref="HapticEvent"/>.
/// </summary>
public enum HapticEventKind
{
	/// <summary>
	/// A short, single impulse, like a knock. Taps have no duration of their own.
	/// </summary>
	Tap,

	/// <summary>
	/// A vibration that lasts for the event's <see cref="HapticEvent.Duration"/>.
	/// </summary>
	Buzz,
}
