namespace Mauimazing.Haptics;

/// <summary>
/// A custom haptic made of taps and buzzes. Play it with <see cref="IHapticPlayer.Play(HapticPattern)"/>.
/// </summary>
/// <remarks>
/// Patterns are immutable, so you can create them once and play them as often as you like. Events can overlap.
/// </remarks>
/// <example>
/// <code>
/// var heartbeat = new HapticPattern(
/// [
///     HapticEvent.Tap(intensity: 1f, sharpness: 0.3f),
///     HapticEvent.Tap(intensity: 0.6f, sharpness: 0.2f, time: TimeSpan.FromMilliseconds(150)),
/// ]);
/// </code>
/// </example>
public sealed class HapticPattern
{
	/// <summary>
	/// Initializes a new pattern with the given events.
	/// </summary>
	/// <param name="events">The taps and buzzes in the pattern, in any order.</param>
	/// <exception cref="ArgumentNullException"><paramref name="events"/> is <see langword="null"/>.</exception>
	/// <exception cref="ArgumentException"><paramref name="events"/> is empty or contains <see langword="null"/>.</exception>
	public HapticPattern(IEnumerable<HapticEvent> events)
	{
		ArgumentNullException.ThrowIfNull(events);

		var sortedEvents = events.OrderBy(static e => e?.Time).ToArray();

		if (sortedEvents.Length == 0)
		{
			throw new ArgumentException("A pattern needs at least one event.", nameof(events));
		}

		if (Array.Exists(sortedEvents, static e => e is null))
		{
			throw new ArgumentException("The events can't contain null.", nameof(events));
		}

		Events = sortedEvents.AsReadOnly();
		Duration = sortedEvents.Max(static e => e.Time + e.Duration);
	}

	/// <summary>
	/// Gets the events in the pattern, ordered by <see cref="HapticEvent.Time"/>.
	/// </summary>
	public IReadOnlyList<HapticEvent> Events { get; }

	/// <summary>
	/// Gets the time from the start of the pattern to the end of its last event.
	/// </summary>
	public TimeSpan Duration { get; }
}
