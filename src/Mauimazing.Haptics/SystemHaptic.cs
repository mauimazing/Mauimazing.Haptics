namespace Mauimazing.Haptics;

/// <summary>
/// Specifies a system haptic: a short, predefined haptic that feels like the haptics the platform uses itself.
/// </summary>
/// <remarks>
/// On iOS, each value plays the matching UIKit feedback generator: <c>UISelectionFeedbackGenerator</c>,
/// <c>UINotificationFeedbackGenerator</c> or <c>UIImpactFeedbackGenerator</c>. On Android, each value plays a short
/// vibration built from the device's haptic primitives where it supports them, from its predefined tick and click
/// effects otherwise, and from timed pulses before Android 10.
/// </remarks>
public enum SystemHaptic
{
	/// <summary>
	/// A light tick for a change in selection, for example when a picker wheel moves to the next value.
	/// </summary>
	Selection,

	/// <summary>
	/// Indicates that a task or action succeeded.
	/// </summary>
	Success,

	/// <summary>
	/// Indicates that a task or action produced a warning.
	/// </summary>
	Warning,

	/// <summary>
	/// Indicates that a task or action failed.
	/// </summary>
	Error,

	/// <summary>
	/// A light impact, for example when small user interface elements collide or snap into place.
	/// </summary>
	LightImpact,

	/// <summary>
	/// A medium impact, for example when moderately sized user interface elements collide or snap into place.
	/// </summary>
	MediumImpact,

	/// <summary>
	/// A heavy impact, for example when large user interface elements collide or snap into place.
	/// </summary>
	HeavyImpact,

	/// <summary>
	/// A soft, dull impact, for example when soft or flexible user interface elements collide.
	/// </summary>
	SoftImpact,

	/// <summary>
	/// A sharp, crisp impact, for example when rigid or inflexible user interface elements collide.
	/// </summary>
	RigidImpact,
}
