namespace Mauimazing.Haptics.Tests;

public sealed class HapticPatternTests
{
	[Fact]
	public void Constructor_OrdersEventsByTime()
	{
		var late = HapticEvent.Tap(1f, 0.5f, TimeSpan.FromMilliseconds(200));
		var early = HapticEvent.Tap(0.5f, 0.5f, TimeSpan.FromMilliseconds(100));

		var pattern = new HapticPattern([late, early]);

		Assert.Equal([early, late], pattern.Events);
	}

	[Fact]
	public void Constructor_EventsAtSameTime_KeepTheirOrder()
	{
		var tap = HapticEvent.Tap(1f, 1f);
		var buzz = HapticEvent.Buzz(0.5f, 0f, TimeSpan.FromMilliseconds(100));

		var pattern = new HapticPattern([tap, buzz]);

		Assert.Equal([tap, buzz], pattern.Events);
	}

	[Fact]
	public void Constructor_CopiesEvents()
	{
		var tap = HapticEvent.Tap(1f, 0.5f);
		List<HapticEvent> events = [tap];

		var pattern = new HapticPattern(events);
		events.Add(HapticEvent.Tap(0.5f, 0.5f, TimeSpan.FromSeconds(1)));

		Assert.Equal([tap], pattern.Events);
	}

	[Fact]
	public void Constructor_NullEvents_ThrowsArgumentNullException()
	{
		var exception = Assert.Throws<ArgumentNullException>(() => new HapticPattern(null!));

		Assert.Equal("events", exception.ParamName);
	}

	[Fact]
	public void Constructor_NoEvents_ThrowsArgumentException()
	{
		var exception = Assert.Throws<ArgumentException>(() => new HapticPattern([]));

		Assert.Equal("events", exception.ParamName);
	}

	[Fact]
	public void Constructor_NullEvent_ThrowsArgumentException()
	{
		var exception = Assert.Throws<ArgumentException>(() => new HapticPattern([HapticEvent.Tap(1f, 0.5f), null!]));

		Assert.Equal("events", exception.ParamName);
	}

	[Fact]
	public void Events_CannotBeModified() =>
		Assert.False(new HapticPattern([HapticEvent.Tap(1f, 0.5f)]).Events is IList<HapticEvent> { IsReadOnly: false });

	[Fact]
	public void Duration_SingleTap_IsTimeOfTap()
	{
		var pattern = new HapticPattern([HapticEvent.Tap(1f, 0.5f, TimeSpan.FromMilliseconds(100))]);

		Assert.Equal(TimeSpan.FromMilliseconds(100), pattern.Duration);
	}

	[Fact]
	public void Duration_BuzzEndingAfterLaterTap_IsEndOfBuzz()
	{
		var pattern = new HapticPattern(
		[
			HapticEvent.Buzz(0.5f, 0.5f, TimeSpan.FromMilliseconds(500)),
			HapticEvent.Tap(1f, 0.5f, TimeSpan.FromMilliseconds(200)),
		]);

		Assert.Equal(TimeSpan.FromMilliseconds(500), pattern.Duration);
	}
}
