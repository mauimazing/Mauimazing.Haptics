namespace Mauimazing.Haptics.Tests;

public sealed class HapticEventTests
{
	public static TheoryData<float> OutOfRangeValues => new(-0.01f, 1.01f, float.NaN, float.PositiveInfinity, float.NegativeInfinity);

	[Fact]
	public void Tap_SetsProperties()
	{
		var tap = HapticEvent.Tap(intensity: 0.8f, sharpness: 0.3f, time: TimeSpan.FromMilliseconds(120));

		Assert.Equal(HapticEventKind.Tap, tap.Kind);
		Assert.Equal(0.8f, tap.Intensity);
		Assert.Equal(0.3f, tap.Sharpness);
		Assert.Equal(TimeSpan.FromMilliseconds(120), tap.Time);
		Assert.Equal(TimeSpan.Zero, tap.Duration);
	}

	[Fact]
	public void Tap_WithoutTime_StartsAtZero() =>
		Assert.Equal(TimeSpan.Zero, HapticEvent.Tap(1f, 0.5f).Time);

	[Fact]
	public void Buzz_SetsProperties()
	{
		var buzz = HapticEvent.Buzz(
			intensity: 0.4f,
			sharpness: 0.1f,
			duration: TimeSpan.FromMilliseconds(300),
			time: TimeSpan.FromMilliseconds(50));

		Assert.Equal(HapticEventKind.Buzz, buzz.Kind);
		Assert.Equal(0.4f, buzz.Intensity);
		Assert.Equal(0.1f, buzz.Sharpness);
		Assert.Equal(TimeSpan.FromMilliseconds(50), buzz.Time);
		Assert.Equal(TimeSpan.FromMilliseconds(300), buzz.Duration);
	}

	[Theory]
	[InlineData(0f)]
	[InlineData(1f)]
	public void Tap_IntensityAndSharpnessAtLimits_DoesNotThrow(float value)
	{
		var exception = Record.Exception(() => HapticEvent.Tap(value, value));

		Assert.Null(exception);
	}

	[Theory]
	[MemberData(nameof(OutOfRangeValues))]
	public void Tap_IntensityOutOfRange_ThrowsArgumentOutOfRangeException(float intensity)
	{
		var exception = Assert.Throws<ArgumentOutOfRangeException>(() => HapticEvent.Tap(intensity, 0.5f));

		Assert.Equal("intensity", exception.ParamName);
	}

	[Theory]
	[MemberData(nameof(OutOfRangeValues))]
	public void Tap_SharpnessOutOfRange_ThrowsArgumentOutOfRangeException(float sharpness)
	{
		var exception = Assert.Throws<ArgumentOutOfRangeException>(() => HapticEvent.Tap(0.5f, sharpness));

		Assert.Equal("sharpness", exception.ParamName);
	}

	[Fact]
	public void Tap_NegativeTime_ThrowsArgumentOutOfRangeException()
	{
		var exception = Assert.Throws<ArgumentOutOfRangeException>(
			() => HapticEvent.Tap(1f, 0.5f, TimeSpan.FromMilliseconds(-1)));

		Assert.Equal("time", exception.ParamName);
	}

	[Theory]
	[MemberData(nameof(OutOfRangeValues))]
	public void Buzz_IntensityOutOfRange_ThrowsArgumentOutOfRangeException(float intensity)
	{
		var exception = Assert.Throws<ArgumentOutOfRangeException>(
			() => HapticEvent.Buzz(intensity, 0.5f, TimeSpan.FromSeconds(1)));

		Assert.Equal("intensity", exception.ParamName);
	}

	[Theory]
	[MemberData(nameof(OutOfRangeValues))]
	public void Buzz_SharpnessOutOfRange_ThrowsArgumentOutOfRangeException(float sharpness)
	{
		var exception = Assert.Throws<ArgumentOutOfRangeException>(
			() => HapticEvent.Buzz(0.5f, sharpness, TimeSpan.FromSeconds(1)));

		Assert.Equal("sharpness", exception.ParamName);
	}

	[Theory]
	[InlineData(0)]
	[InlineData(-1)]
	public void Buzz_DurationNotPositive_ThrowsArgumentOutOfRangeException(int milliseconds)
	{
		var exception = Assert.Throws<ArgumentOutOfRangeException>(
			() => HapticEvent.Buzz(1f, 0.5f, TimeSpan.FromMilliseconds(milliseconds)));

		Assert.Equal("duration", exception.ParamName);
	}

	[Fact]
	public void Buzz_NegativeTime_ThrowsArgumentOutOfRangeException()
	{
		var exception = Assert.Throws<ArgumentOutOfRangeException>(
			() => HapticEvent.Buzz(1f, 0.5f, TimeSpan.FromSeconds(1), TimeSpan.FromMilliseconds(-1)));

		Assert.Equal("time", exception.ParamName);
	}

	[Fact]
	public void Equals_SameValues_ReturnsTrue() =>
		Assert.Equal(HapticEvent.Tap(1f, 0.5f), HapticEvent.Tap(1f, 0.5f));
}
