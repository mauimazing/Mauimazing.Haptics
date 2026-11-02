using System.Runtime.CompilerServices;

namespace Mauimazing.Haptics;

/// <summary>
/// One event in a <see cref="HapticPattern"/>: a tap or a buzz with an intensity and a sharpness.
/// </summary>
/// <remarks>
/// Create events with <see cref="Tap"/> and <see cref="Buzz"/>. Events are immutable.
/// </remarks>
public sealed record HapticEvent
{
	private HapticEvent(HapticEventKind kind, float intensity, float sharpness, TimeSpan time, TimeSpan duration)
	{
		Kind = kind;
		Intensity = intensity;
		Sharpness = sharpness;
		Time = time;
		Duration = duration;
	}

	/// <summary>
	/// Gets whether the event is a tap or a buzz.
	/// </summary>
	public HapticEventKind Kind { get; }

	/// <summary>
	/// Gets how strong the event feels, from 0 to 1.
	/// </summary>
	public float Intensity { get; }

	/// <summary>
	/// Gets how the event feels, from 0 to 1. Low values feel round and dull, high values feel crisp and precise.
	/// </summary>
	public float Sharpness { get; }

	/// <summary>
	/// Gets the time at which the event starts, measured from the start of the pattern.
	/// </summary>
	public TimeSpan Time { get; }

	/// <summary>
	/// Gets how long a buzz lasts. Taps have no duration of their own, so this is <see cref="TimeSpan.Zero"/> for taps.
	/// </summary>
	public TimeSpan Duration { get; }

	/// <summary>
	/// Creates a tap: a short, single impulse, like a knock.
	/// </summary>
	/// <param name="intensity">How strong the tap feels, from 0 to 1.</param>
	/// <param name="sharpness">How the tap feels, from 0 (round and dull) to 1 (crisp and precise).</param>
	/// <param name="time">When the tap starts, measured from the start of the pattern.</param>
	/// <returns>The tap.</returns>
	/// <exception cref="ArgumentOutOfRangeException">
	/// <paramref name="intensity"/> or <paramref name="sharpness"/> is not between 0 and 1, or <paramref name="time"/> is
	/// negative.
	/// </exception>
	public static HapticEvent Tap(float intensity, float sharpness, TimeSpan time = default)
	{
		ThrowIfNotBetweenZeroAndOne(intensity);
		ThrowIfNotBetweenZeroAndOne(sharpness);
		ArgumentOutOfRangeException.ThrowIfLessThan(time, TimeSpan.Zero);

		return new(HapticEventKind.Tap, intensity, sharpness, time, TimeSpan.Zero);
	}

	/// <summary>
	/// Creates a buzz: a vibration that lasts for <paramref name="duration"/>.
	/// </summary>
	/// <param name="intensity">How strong the buzz feels, from 0 to 1.</param>
	/// <param name="sharpness">How the buzz feels, from 0 (round and dull) to 1 (crisp and precise).</param>
	/// <param name="duration">How long the buzz lasts.</param>
	/// <param name="time">When the buzz starts, measured from the start of the pattern.</param>
	/// <returns>The buzz.</returns>
	/// <exception cref="ArgumentOutOfRangeException">
	/// <paramref name="intensity"/> or <paramref name="sharpness"/> is not between 0 and 1, <paramref name="duration"/> is
	/// not positive, or <paramref name="time"/> is negative.
	/// </exception>
	public static HapticEvent Buzz(float intensity, float sharpness, TimeSpan duration, TimeSpan time = default)
	{
		ThrowIfNotBetweenZeroAndOne(intensity);
		ThrowIfNotBetweenZeroAndOne(sharpness);
		ArgumentOutOfRangeException.ThrowIfLessThanOrEqual(duration, TimeSpan.Zero);
		ArgumentOutOfRangeException.ThrowIfLessThan(time, TimeSpan.Zero);

		return new(HapticEventKind.Buzz, intensity, sharpness, time, duration);
	}

	private static void ThrowIfNotBetweenZeroAndOne(float value, [CallerArgumentExpression(nameof(value))] string? paramName = null)
	{
		if (value is not (>= 0f and <= 1f))
		{
			throw new ArgumentOutOfRangeException(paramName, value, "The value must be between 0 and 1.");
		}
	}
}
