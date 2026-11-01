using System.Diagnostics;
using System.Runtime.Versioning;
using CoreFoundation;
using CoreHaptics;

namespace Mauimazing.Haptics;

internal sealed partial class HapticPlayerImplementation
{
	public bool IsSupported { get; } = CHHapticEngine.GetHardwareCapabilities().SupportsHaptics;

	private static readonly Dictionary<SystemHaptic, UIFeedbackGenerator> _generators = [];

	// From iOS 17.5, feedback generators are created for a view, and the initializers without a view are deprecated.
	[SupportedOSPlatformGuard("ios17.5")]
	[SupportedOSPlatformGuard("maccatalyst17.5")]
	private static bool UseViewBasedGenerators =>
		OperatingSystem.IsIOSVersionAtLeast(17, 5) || OperatingSystem.IsMacCatalystVersionAtLeast(17, 5);

	private static partial void PlayCore(SystemHaptic haptic)
	{
		if (NSThread.IsMain)
		{
			PlayOnMainThread(haptic);
		}
		else
		{
			DispatchQueue.MainQueue.DispatchAsync(() => PlayOnMainThread(haptic));
		}
	}

	private static void PlayOnMainThread(SystemHaptic haptic)
	{
		UIWindow? window = null;

		if (UseViewBasedGenerators && (window = GetWindow()) is null)
		{
			return;
		}

		switch (haptic)
		{
			case SystemHaptic.Selection:
				PlaySelection(window);
				break;
			case SystemHaptic.Success:
				PlayNotification(haptic, window, UINotificationFeedbackType.Success);
				break;
			case SystemHaptic.Warning:
				PlayNotification(haptic, window, UINotificationFeedbackType.Warning);
				break;
			case SystemHaptic.Error:
				PlayNotification(haptic, window, UINotificationFeedbackType.Error);
				break;
			case SystemHaptic.LightImpact:
				PlayImpact(haptic, window, UIImpactFeedbackStyle.Light);
				break;
			case SystemHaptic.MediumImpact:
				PlayImpact(haptic, window, UIImpactFeedbackStyle.Medium);
				break;
			case SystemHaptic.HeavyImpact:
				PlayImpact(haptic, window, UIImpactFeedbackStyle.Heavy);
				break;
			case SystemHaptic.SoftImpact:
				PlayImpact(haptic, window, UIImpactFeedbackStyle.Soft);
				break;
			case SystemHaptic.RigidImpact:
				PlayImpact(haptic, window, UIImpactFeedbackStyle.Rigid);
				break;
			default:
				throw new UnreachableException($"Unhandled {nameof(SystemHaptic)}: {haptic}.");
		}
	}

	private static UIWindow? GetWindow()
	{
		UIWindow? fallback = null;

		foreach (var scene in UIApplication.SharedApplication.ConnectedScenes)
		{
			if (scene is not UIWindowScene windowScene)
			{
				continue;
			}

			if (windowScene.ActivationState == UISceneActivationState.ForegroundActive && windowScene.KeyWindow is { } keyWindow)
			{
				return keyWindow;
			}

			fallback ??= windowScene.Windows.FirstOrDefault();
		}

		return fallback;
	}

	private static void PlaySelection(UIWindow? window)
	{
		var generator = GetCachedGenerator<UISelectionFeedbackGenerator>(SystemHaptic.Selection, window)
			?? CacheGenerator(SystemHaptic.Selection, UseViewBasedGenerators
				? UISelectionFeedbackGenerator.GetFeedbackGenerator(window!)
				: new UISelectionFeedbackGenerator());

		generator.SelectionChanged();
		generator.Prepare();
	}

	private static void PlayNotification(SystemHaptic haptic, UIWindow? window, UINotificationFeedbackType type)
	{
		var generator = GetCachedGenerator<UINotificationFeedbackGenerator>(haptic, window)
			?? CacheGenerator(haptic, UseViewBasedGenerators
				? UINotificationFeedbackGenerator.GetFeedbackGenerator(window!)
				: new UINotificationFeedbackGenerator());

		generator.NotificationOccurred(type);
		generator.Prepare();
	}

	private static void PlayImpact(SystemHaptic haptic, UIWindow? window, UIImpactFeedbackStyle style)
	{
		var generator = GetCachedGenerator<UIImpactFeedbackGenerator>(haptic, window)
			?? CacheGenerator(haptic, UseViewBasedGenerators
				? UIImpactFeedbackGenerator.GetFeedbackGenerator(style, window!)
				: new UIImpactFeedbackGenerator(style));

		generator.ImpactOccurred();
		generator.Prepare();
	}

	private static T? GetCachedGenerator<T>(SystemHaptic haptic, UIWindow? window)
		where T : UIFeedbackGenerator
	{
		if (!_generators.TryGetValue(haptic, out var generator))
		{
			return null;
		}

		if (!UseViewBasedGenerators || generator.View?.Handle == window?.Handle)
		{
			return (T)generator;
		}

		generator.View?.RemoveInteraction(generator);
		generator.Dispose();
		_generators.Remove(haptic);

		return null;
	}

	private static T CacheGenerator<T>(SystemHaptic haptic, T generator)
		where T : UIFeedbackGenerator
	{
		_generators[haptic] = generator;

		return generator;
	}
}
