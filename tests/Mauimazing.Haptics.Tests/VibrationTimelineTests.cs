namespace Mauimazing.Haptics.Tests;

public sealed class VibrationTimelineTests
{
	private const long TapMilliseconds = 20;

	[Fact]
	public void Create_TapAtStart_ReturnsOneSegment()
	{
		var segments = Create(HapticEvent.Tap(0.5f, 0.5f));

		Assert.Equal([new(TapMilliseconds, 0.5f)], segments);
	}

	[Fact]
	public void Create_DelayedTap_StartsWithSilence()
	{
		var segments = Create(HapticEvent.Tap(1f, 0.5f, TimeSpan.FromMilliseconds(100)));

		Assert.Equal([new(100, 0f), new(TapMilliseconds, 1f)], segments);
	}

	[Fact]
	public void Create_TapsWithGap_HaveSilenceBetweenThem()
	{
		var segments = Create(
			HapticEvent.Tap(1f, 0.5f),
			HapticEvent.Tap(0.5f, 0.5f, TimeSpan.FromMilliseconds(100)));

		Assert.Equal([new(TapMilliseconds, 1f), new(100 - TapMilliseconds, 0f), new(TapMilliseconds, 0.5f)], segments);
	}

	[Fact]
	public void Create_Buzz_LastsForItsDuration()
	{
		var segments = Create(HapticEvent.Buzz(0.4f, 0.5f, TimeSpan.FromMilliseconds(300), TimeSpan.FromMilliseconds(50)));

		Assert.Equal([new(50, 0f), new(300, 0.4f)], segments);
	}

	[Fact]
	public void Create_TapDuringBuzz_UsesStrongerIntensity()
	{
		var segments = Create(
			HapticEvent.Buzz(0.4f, 0.5f, TimeSpan.FromMilliseconds(100)),
			HapticEvent.Tap(1f, 0.5f, TimeSpan.FromMilliseconds(50)));

		Assert.Equal([new(50, 0.4f), new(TapMilliseconds, 1f), new(50 - TapMilliseconds, 0.4f)], segments);
	}

	[Fact]
	public void Create_WeakerTapDuringBuzz_KeepsBuzzIntensity()
	{
		var segments = Create(
			HapticEvent.Buzz(0.8f, 0.5f, TimeSpan.FromMilliseconds(100)),
			HapticEvent.Tap(0.2f, 0.5f, TimeSpan.FromMilliseconds(50)));

		Assert.Equal([new(100, 0.8f)], segments);
	}

	[Fact]
	public void Create_AdjacentBuzzesWithSameIntensity_AreMerged()
	{
		var segments = Create(
			HapticEvent.Buzz(0.5f, 0.2f, TimeSpan.FromMilliseconds(100)),
			HapticEvent.Buzz(0.5f, 0.8f, TimeSpan.FromMilliseconds(100), TimeSpan.FromMilliseconds(100)));

		Assert.Equal([new(200, 0.5f)], segments);
	}

	[Fact]
	public void Create_RoundsTimesToMilliseconds()
	{
		var segments = Create(HapticEvent.Buzz(1f, 0.5f, TimeSpan.FromMilliseconds(10.6), TimeSpan.FromMilliseconds(4.5)));

		Assert.Equal([new(5, 0f), new(11, 1f)], segments);
	}

	[Fact]
	public void Create_BuzzShorterThanOneMillisecond_LastsOneMillisecond()
	{
		var segments = Create(HapticEvent.Buzz(1f, 0.5f, TimeSpan.FromMicroseconds(100)));

		Assert.Equal([new(1, 1f)], segments);
	}

	[Fact]
	public void Create_UsesTapDurationForEachTap()
	{
		var pattern = new HapticPattern([HapticEvent.Tap(1f, 0f), HapticEvent.Tap(1f, 1f, TimeSpan.FromMilliseconds(100))]);

		var segments = VibrationTimeline.Create(pattern, tap => tap.Sharpness < 0.5f ? 40 : 10);

		Assert.Equal([new(40, 1f), new(60, 0f), new(10, 1f)], segments);
	}

	[Fact]
	public void GetOnOffTimings_StartsWithOff()
	{
		var timings = VibrationTimeline.GetOnOffTimings([new(20, 1f), new(80, 0f), new(20, 0.5f)]);

		Assert.Equal([0, 20, 80, 20], timings);
	}

	[Fact]
	public void GetOnOffTimings_LeadingSilence_IsFirstOffTiming()
	{
		var timings = VibrationTimeline.GetOnOffTimings([new(100, 0f), new(20, 1f)]);

		Assert.Equal([100, 20], timings);
	}

	[Fact]
	public void GetOnOffTimings_MergesSegmentsThatAreOn()
	{
		var timings = VibrationTimeline.GetOnOffTimings([new(50, 0.4f), new(20, 1f), new(30, 0.4f)]);

		Assert.Equal([0, 100], timings);
	}

	private static VibrationSegment[] Create(params HapticEvent[] events) =>
		VibrationTimeline.Create(new HapticPattern(events), _ => TapMilliseconds);
}
