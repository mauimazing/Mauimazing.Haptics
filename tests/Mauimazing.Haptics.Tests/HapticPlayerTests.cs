namespace Mauimazing.Haptics.Tests;

public sealed class HapticPlayerTests : IDisposable
{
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
	}
}
