namespace Mauimazing.Haptics;

internal readonly record struct VibrationSegment(long DurationMilliseconds, float Intensity);

internal static class VibrationTimeline
{
	public static VibrationSegment[] Create(HapticPattern pattern, Func<HapticEvent, long> getTapDurationMilliseconds)
	{
		var spans = new (long Start, long End, float Intensity)[pattern.Events.Count];
		var boundaries = new SortedSet<long> { 0 };

		for (var i = 0; i < spans.Length; i++)
		{
			var hapticEvent = pattern.Events[i];
			var start = ToMilliseconds(hapticEvent.Time);
			var duration = hapticEvent.Kind == HapticEventKind.Tap
				? getTapDurationMilliseconds(hapticEvent)
				: Math.Max(1, ToMilliseconds(hapticEvent.Duration));

			spans[i] = (start, start + duration, hapticEvent.Intensity);
			boundaries.Add(start);
			boundaries.Add(start + duration);
		}

		var segments = new List<VibrationSegment>();
		var segmentStart = 0L;

		foreach (var segmentEnd in boundaries.Skip(1))
		{
			var intensity = 0f;

			foreach (var span in spans)
			{
				if (span.Start <= segmentStart && span.End >= segmentEnd)
				{
					intensity = MathF.Max(intensity, span.Intensity);
				}
			}

			var duration = segmentEnd - segmentStart;

			if (segments.Count > 0 && segments[^1].Intensity == intensity)
			{
				segments[^1] = segments[^1] with { DurationMilliseconds = segments[^1].DurationMilliseconds + duration };
			}
			else
			{
				segments.Add(new(duration, intensity));
			}

			segmentStart = segmentEnd;
		}

		return [.. segments];
	}

	public static long[] GetOnOffTimings(VibrationSegment[] segments)
	{
		var timings = new List<long> { 0 };
		var isOn = false;

		foreach (var segment in segments)
		{
			if (segment.Intensity > 0 != isOn)
			{
				timings.Add(0);
				isOn = !isOn;
			}

			timings[^1] += segment.DurationMilliseconds;
		}

		return [.. timings];
	}

	public static long ToMilliseconds(TimeSpan time) =>
		(long)Math.Round(time.TotalMilliseconds, MidpointRounding.AwayFromZero);
}
