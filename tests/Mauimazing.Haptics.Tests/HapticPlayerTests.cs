namespace Mauimazing.Haptics.Tests;

public sealed class HapticPlayerTests : IDisposable
{
	public static TheoryData<SystemHaptic> SystemHaptics => new(Enum.GetValues<SystemHaptic>());

	public void Dispose() => HapticPlayer.SetDefault(null);

	[Fact]
	public void Default_ReturnsSameInstance()
	{
		var first = HapticPlayer.Default;
		var second = HapticPlayer.Default;

		Assert.Same(first, second);
	}

	[Fact]
	public void Default_OnPlatformNeutralTarget_IsNotSupported() =>
		Assert.False(HapticPlayer.Default.IsSupported);

	[Theory]
	[MemberData(nameof(SystemHaptics))]
	public void Play_OnPlatformNeutralTarget_DoesNotThrow(SystemHaptic haptic)
	{
		var exception = Record.Exception(() => HapticPlayer.Default.Play(haptic));

		Assert.Null(exception);
	}

	[Theory]
	[InlineData(-1)]
	[InlineData(int.MaxValue)]
	public void Play_UndefinedHaptic_ThrowsArgumentOutOfRangeException(int value)
	{
		var exception = Assert.Throws<ArgumentOutOfRangeException>(() => HapticPlayer.Default.Play((SystemHaptic)value));

		Assert.Equal("haptic", exception.ParamName);
	}

	[Fact]
	public void Play_Pattern_OnPlatformNeutralTarget_DoesNotThrow()
	{
		var pattern = new HapticPattern(
		[
			HapticEvent.Tap(1f, 0.5f),
			HapticEvent.Buzz(0.5f, 0.2f, TimeSpan.FromMilliseconds(200), TimeSpan.FromMilliseconds(100)),
		]);

		var exception = Record.Exception(() => HapticPlayer.Default.Play(pattern));

		Assert.Null(exception);
	}

	[Fact]
	public void Play_NullPattern_ThrowsArgumentNullException()
	{
		var exception = Assert.Throws<ArgumentNullException>(() => HapticPlayer.Default.Play((HapticPattern)null!));

		Assert.Equal("pattern", exception.ParamName);
	}

	[Fact]
	public void SetDefault_ReplacesDefaultImplementation()
	{
		var fake = new FakeHapticPlayer();

		HapticPlayer.SetDefault(fake);

		Assert.Same(fake, HapticPlayer.Default);
	}

	[Fact]
	public void UseMauimazingHaptics_RegistersDefaultAsSingleton()
	{
		var fake = new FakeHapticPlayer();
		HapticPlayer.SetDefault(fake);

		var builder = MauiApp.CreateBuilder(useDefaults: false).UseMauimazingHaptics();
		using var services = builder.Services.BuildServiceProvider();

		Assert.Same(fake, services.GetRequiredService<IHapticPlayer>());
	}

	[Fact]
	public void UseMauimazingHaptics_NullBuilder_Throws() =>
		Assert.Throws<ArgumentNullException>(() => MauiAppBuilderExtensions.UseMauimazingHaptics(null!));

	private sealed class FakeHapticPlayer : IHapticPlayer
	{
		public bool IsSupported => true;

		public void Play(SystemHaptic haptic)
		{
		}

		public void Play(HapticPattern pattern)
		{
		}
	}
}
