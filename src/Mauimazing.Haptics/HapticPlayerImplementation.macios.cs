using System.Diagnostics;
using System.Runtime.Versioning;
using CoreFoundation;
using CoreHaptics;

namespace Mauimazing.Haptics;

internal sealed partial class HapticPlayerImplementation
{
	private static readonly bool _supportsHaptics = CHHapticEngine.GetHardwareCapabilities().SupportsHaptics;

	private static readonly Dictionary<SystemHaptic, UIFeedbackGenerator> _generators = [];

	private static readonly Lock _engineLock = new();

	private static CHHapticEngine? _engine;

	private static bool _isEngineRunning;

	private static ICHHapticPatternPlayer? _patternPlayer;

	public bool IsSupported => _supportsHaptics;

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

	private static partial void PlayCore(HapticPattern pattern)
	{
		if (!_supportsHaptics)
		{
			return;
		}

		using var hapticPattern = CreatePattern(pattern);

		if (hapticPattern is null)
		{
			return;
		}

		lock (_engineLock)
		{
			StopPatternPlayer();

			if (!StartPatternPlayer(hapticPattern))
			{
				Volatile.Write(ref _isEngineRunning, false);
				StartPatternPlayer(hapticPattern);
			}
		}
	}

	private static CHHapticPattern? CreatePattern(HapticPattern pattern)
	{
		var events = new CHHapticEvent[pattern.Events.Count];

		for (var i = 0; i < events.Length; i++)
		{
			var hapticEvent = pattern.Events[i];
			CHHapticEventParameter[] parameters =
			[
				new(CHHapticEventParameterId.HapticIntensity, hapticEvent.Intensity),
				new(CHHapticEventParameterId.HapticSharpness, hapticEvent.Sharpness),
			];

			events[i] = hapticEvent.Kind switch
			{
				HapticEventKind.Tap => new(CHHapticEventType.HapticTransient, parameters, hapticEvent.Time.TotalSeconds),
				HapticEventKind.Buzz => new(
					CHHapticEventType.HapticContinuous,
					parameters,
					hapticEvent.Time.TotalSeconds,
					hapticEvent.Duration.TotalSeconds),
				_ => throw new UnreachableException($"Unhandled {nameof(HapticEventKind)}: {hapticEvent.Kind}."),
			};
		}

		try
		{
			var hapticPattern = new CHHapticPattern(events, Array.Empty<CHHapticDynamicParameter>(), out var error);

			if (error is null)
			{
				return hapticPattern;
			}

			hapticPattern.Dispose();

			return null;
		}
		catch (Exception)
		{
			return null;
		}
	}

	private static bool StartPatternPlayer(CHHapticPattern pattern)
	{
		if (GetRunningEngine() is not { } engine)
		{
			return false;
		}

		_patternPlayer = engine.CreatePlayer(pattern, out _);

		return _patternPlayer?.Start(0, out _) == true;
	}

	private static void StopPatternPlayer()
	{
		if (_patternPlayer is null)
		{
			return;
		}

		_patternPlayer.Stop(0, out _);
		_patternPlayer.Dispose();
		_patternPlayer = null;
	}

	private static CHHapticEngine? GetRunningEngine()
	{
		if ((_engine ??= CreateEngine()) is not { } engine)
		{
			return null;
		}

		if (!Volatile.Read(ref _isEngineRunning))
		{
			Volatile.Write(ref _isEngineRunning, engine.Start(out _));
		}

		return Volatile.Read(ref _isEngineRunning) ? engine : null;
	}

	private static CHHapticEngine? CreateEngine()
	{
		CHHapticEngine engine;

		try
		{
			engine = new CHHapticEngine(out var error);

			if (error is not null)
			{
				engine.Dispose();

				return null;
			}
		}
		catch (Exception)
		{
			return null;
		}

		engine.PlaysHapticsOnly = true;
		engine.AutoShutdownEnabled = true;
		engine.StoppedHandler = static _ => Volatile.Write(ref _isEngineRunning, false);
		engine.ResetHandler = static () => Volatile.Write(ref _isEngineRunning, false);

		return engine;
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
