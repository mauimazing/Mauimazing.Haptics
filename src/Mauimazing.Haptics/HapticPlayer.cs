namespace Mauimazing.Haptics;

/// <summary>
/// Provides static access to the <see cref="IHapticPlayer"/> implementation for the current platform.
/// </summary>
public static class HapticPlayer
{
	private static IHapticPlayer? _defaultImplementation;

	/// <summary>
	/// Gets the default <see cref="IHapticPlayer"/> implementation for the current platform.
	/// </summary>
	public static IHapticPlayer Default =>
		LazyInitializer.EnsureInitialized(ref _defaultImplementation, static () => new HapticPlayerImplementation());

	/// <summary>
	/// Replaces the default implementation. Passing <see langword="null"/> restores the platform implementation.
	/// </summary>
	internal static void SetDefault(IHapticPlayer? implementation) =>
		Volatile.Write(ref _defaultImplementation, implementation);
}
