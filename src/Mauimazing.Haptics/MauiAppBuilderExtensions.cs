using Microsoft.Extensions.DependencyInjection.Extensions;

namespace Mauimazing.Haptics;

/// <summary>
/// Extension methods for registering Mauimazing.Haptics with a <see cref="MauiAppBuilder"/>.
/// </summary>
public static class MauiAppBuilderExtensions
{
	/// <summary>
	/// Registers <see cref="IHapticPlayer"/> as a singleton that resolves to <see cref="HapticPlayer.Default"/>.
	/// </summary>
	/// <param name="builder">The <see cref="MauiAppBuilder"/> to configure.</param>
	/// <returns>The same <paramref name="builder"/> instance, so calls can be chained.</returns>
	/// <exception cref="ArgumentNullException"><paramref name="builder"/> is <see langword="null"/>.</exception>
	public static MauiAppBuilder UseMauimazingHaptics(this MauiAppBuilder builder)
	{
		ArgumentNullException.ThrowIfNull(builder);

		builder.Services.TryAddSingleton(static _ => HapticPlayer.Default);

		return builder;
	}
}
