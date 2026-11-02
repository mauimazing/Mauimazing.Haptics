using System.Diagnostics;
using System.Runtime.Versioning;
using Android.Content;
using Android.Media;
using Android.OS;
using Android.Provider;

// Vibrating needs the VIBRATE permission. Declaring it here adds it to the manifest of every app that uses this
// library, so apps don't have to declare it themselves.
[assembly: Android.App.UsesPermission(Android.Manifest.Permission.Vibrate)]

namespace Mauimazing.Haptics;

internal sealed partial class HapticPlayerImplementation
{
	private static Vibrator? _vibrator;
	private static Handler? _handler;

	public bool IsSupported => GetVibrator()?.HasVibrator ?? false;

	private static partial void PlayCore(SystemHaptic haptic)
	{
		if (GetTouchFeedbackVibrator() is not { } vibrator)
		{
			return;
		}

		_handler?.RemoveCallbacksAndMessages(null);

		var taps = GetTaps(haptic);

		if (OperatingSystem.IsAndroidVersionAtLeast(30) && CreateComposition(vibrator, taps) is { } composition)
		{
			Vibrate(vibrator, composition, VibrationUsage.Touch);
		}
		else if (OperatingSystem.IsAndroidVersionAtLeast(29))
		{
			PlayPredefined(vibrator, taps);
		}
		else if (OperatingSystem.IsAndroidVersionAtLeast(26))
		{
			Vibrate(vibrator, CreateWaveform(vibrator, taps), VibrationUsage.Touch);
		}
		else
		{
			vibrator.Vibrate(GetPulseTimings(taps, hasAmplitudeControl: false), -1, CreateAudioAttributes(VibrationUsage.Touch));
		}
	}

	private static partial void PlayCore(HapticPattern pattern)
	{
		if (GetVibrator() is not { HasVibrator: true } vibrator)
		{
			return;
		}

		_handler?.RemoveCallbacksAndMessages(null);

		if (OperatingSystem.IsAndroidVersionAtLeast(30) && CreateComposition(vibrator, pattern) is { } composition)
		{
			Vibrate(vibrator, composition, VibrationUsage.Media);
		}
		else if (OperatingSystem.IsAndroidVersionAtLeast(26))
		{
			Vibrate(vibrator, CreateWaveform(vibrator, pattern), VibrationUsage.Media);
		}
		else
		{
			var timings = VibrationTimeline.GetOnOffTimings(GetSegments(pattern, hasAmplitudeControl: false));

			vibrator.Vibrate(timings, -1, CreateAudioAttributes(VibrationUsage.Media));
		}
	}

	private static Vibrator? GetTouchFeedbackVibrator()
	{
		if (GetVibrator() is not { HasVibrator: true } vibrator)
		{
			return null;
		}

		if (!OperatingSystem.IsAndroidVersionAtLeast(33) && !IsTouchFeedbackEnabled())
		{
			return null;
		}

		return vibrator;
	}

	[SupportedOSPlatform("android26.0")]
	private static void Vibrate(Vibrator vibrator, VibrationEffect effect, VibrationUsage usage)
	{
		if (OperatingSystem.IsAndroidVersionAtLeast(33))
		{
			var usageType = usage switch
			{
				VibrationUsage.Touch => VibrationAttributesUsageType.Touch,
				VibrationUsage.Media => VibrationAttributesUsageType.Media,
				_ => throw new UnreachableException($"Unhandled {nameof(VibrationUsage)}: {usage}."),
			};

			vibrator.Vibrate(effect, VibrationAttributes.CreateForUsage((int)usageType));
		}
		else
		{
			vibrator.Vibrate(effect, CreateAudioAttributes(usage));
		}
	}

	[ObsoletedOSPlatform("android33.0")]
	private static bool IsTouchFeedbackEnabled() =>
		Settings.System.GetInt(
			Android.App.Application.Context.ContentResolver,
			Settings.System.HapticFeedbackEnabled,
			def: 1) != 0;

	private static Vibrator? GetVibrator() => _vibrator ??= CreateVibrator();

	private static Vibrator? CreateVibrator()
	{
		var context = Android.App.Application.Context;

		if (OperatingSystem.IsAndroidVersionAtLeast(31))
		{
			return (context.GetSystemService(Context.VibratorManagerService) as VibratorManager)?.DefaultVibrator;
		}

		return context.GetSystemService(Context.VibratorService) as Vibrator;
	}

	// Each system haptic is a short sequence of taps, modelled on how the same haptic feels on iOS.
	private static Tap[] GetTaps(SystemHaptic haptic) => haptic switch
	{
		SystemHaptic.Selection => [new(TapKind.Tick, 0.6f)],
		SystemHaptic.Success => [new(TapKind.Click, 0.5f), new(TapKind.Click, 1f, DelayMilliseconds: 80)],
		SystemHaptic.Warning => [new(TapKind.Click, 1f), new(TapKind.Click, 0.5f, DelayMilliseconds: 120)],
		SystemHaptic.Error =>
		[
			new(TapKind.Click, 0.75f),
			new(TapKind.Click, 0.75f, DelayMilliseconds: 60),
			new(TapKind.Click, 1f, DelayMilliseconds: 60),
		],
		SystemHaptic.LightImpact => [new(TapKind.Click, 0.4f)],
		SystemHaptic.MediumImpact => [new(TapKind.Click, 0.7f)],
		SystemHaptic.HeavyImpact => [new(TapKind.Click, 1f)],
		SystemHaptic.SoftImpact => [new(TapKind.Thud, 0.5f)],
		SystemHaptic.RigidImpact => [new(TapKind.Tick, 1f)],
		_ => throw new UnreachableException($"Unhandled {nameof(SystemHaptic)}: {haptic}."),
	};

	// Haptic primitives are short effects that the device maker tuned for its vibration motor, so they feel
	// crisper than timed pulses. Not every device supports them.
	[SupportedOSPlatform("android30.0")]
	private static VibrationEffect? CreateComposition(Vibrator vibrator, Tap[] taps)
	{
		var primitives = new int[taps.Length];

		for (var i = 0; i < taps.Length; i++)
		{
			if (GetPrimitive(taps[i].Kind) is not { } primitive)
			{
				return null;
			}

			primitives[i] = primitive;
		}

		if (!vibrator.AreAllPrimitivesSupported(primitives))
		{
			return null;
		}

		var composition = VibrationEffect.StartComposition();

		for (var i = 0; i < taps.Length; i++)
		{
			composition.AddPrimitive(primitives[i], taps[i].Intensity, taps[i].DelayMilliseconds);
		}

		return composition.Compose();
	}

	[SupportedOSPlatform("android30.0")]
	private static VibrationEffect? CreateComposition(Vibrator vibrator, HapticPattern pattern)
	{
		var events = pattern.Events;
		var primitives = new int[events.Count];

		for (var i = 0; i < events.Count; i++)
		{
			if (events[i].Kind != HapticEventKind.Tap || GetPrimitive(GetTapKind(events[i].Sharpness)) is not { } primitive)
			{
				return null;
			}

			primitives[i] = primitive;
		}

		if (!vibrator.AreAllPrimitivesSupported(primitives))
		{
			return null;
		}

		var durations = OperatingSystem.IsAndroidVersionAtLeast(31)
			? vibrator.GetPrimitiveDurations(primitives)
			: new int[primitives.Length];
		var composition = VibrationEffect.StartComposition();
		long end = 0;

		for (var i = 0; i < events.Count; i++)
		{
			var start = VibrationTimeline.ToMilliseconds(events[i].Time);

			if (start < end)
			{
				return null;
			}

			composition.AddPrimitive(primitives[i], events[i].Intensity, (int)(start - end));
			end = start + durations[i];
		}

		return composition.Compose();
	}

	[SupportedOSPlatform("android29.0")]
	private static void PlayPredefined(Vibrator vibrator, Tap[] taps)
	{
		long start = 0;

		foreach (var tap in taps)
		{
			start += tap.DelayMilliseconds;

			var effect = VibrationEffect.CreatePredefined(GetPredefinedEffect(tap));

			if (start == 0)
			{
				Vibrate(vibrator, effect, VibrationUsage.Touch);
			}
			else
			{
				GetHandler().PostDelayed(() => Vibrate(vibrator, effect, VibrationUsage.Touch), start);
			}

			start += GetBasePulseDuration(tap.Kind);
		}
	}

	private static Handler GetHandler() =>
		LazyInitializer.EnsureInitialized(ref _handler, static () => new Handler(Looper.MainLooper!));

	[SupportedOSPlatform("android26.0")]
	private static VibrationEffect CreateWaveform(Vibrator vibrator, Tap[] taps)
	{
		if (vibrator.HasAmplitudeControl)
		{
			return VibrationEffect.CreateWaveform(GetPulseTimings(taps, hasAmplitudeControl: true), GetPulseAmplitudes(taps), -1)!;
		}

		return VibrationEffect.CreateWaveform(GetPulseTimings(taps, hasAmplitudeControl: false), -1)!;
	}

	[SupportedOSPlatform("android26.0")]
	private static VibrationEffect CreateWaveform(Vibrator vibrator, HapticPattern pattern)
	{
		if (vibrator.HasAmplitudeControl)
		{
			var segments = GetSegments(pattern, hasAmplitudeControl: true);

			return VibrationEffect.CreateWaveform(
				Array.ConvertAll(segments, static s => s.DurationMilliseconds),
				Array.ConvertAll(segments, static s => ToAmplitude(s.Intensity)),
				-1)!;
		}

		return VibrationEffect.CreateWaveform(VibrationTimeline.GetOnOffTimings(GetSegments(pattern, hasAmplitudeControl: false)), -1)!;
	}

	private static VibrationSegment[] GetSegments(HapticPattern pattern, bool hasAmplitudeControl) =>
		VibrationTimeline.Create(
			pattern,
			tap => GetPulseDuration(new(GetTapKind(tap.Sharpness), tap.Intensity), hasAmplitudeControl));

	// Before Android 13, vibrations take audio attributes. Android treats the sonification usage as touch feedback.
	private static AudioAttributes CreateAudioAttributes(VibrationUsage usage) =>
		new AudioAttributes.Builder()
			.SetUsage(usage switch
			{
				VibrationUsage.Touch => AudioUsageKind.AssistanceSonification,
				VibrationUsage.Media => AudioUsageKind.Media,
				_ => throw new UnreachableException($"Unhandled {nameof(VibrationUsage)}: {usage}."),
			})!
			.Build()!;

	// Alternating off and on durations in milliseconds, starting with the pause before the first tap.
	private static long[] GetPulseTimings(Tap[] taps, bool hasAmplitudeControl)
	{
		var timings = new long[taps.Length * 2];

		for (var i = 0; i < taps.Length; i++)
		{
			timings[2 * i] = taps[i].DelayMilliseconds;
			timings[(2 * i) + 1] = GetPulseDuration(taps[i], hasAmplitudeControl);
		}

		return timings;
	}

	// The amplitude for each entry in GetPulseTimings: 0 while off, 1 to 255 while on. Only for devices with amplitude
	// control.
	private static int[] GetPulseAmplitudes(Tap[] taps)
	{
		var amplitudes = new int[taps.Length * 2];

		for (var i = 0; i < taps.Length; i++)
		{
			amplitudes[(2 * i) + 1] = ToAmplitude(taps[i].Intensity);
		}

		return amplitudes;
	}

	private static int ToAmplitude(float intensity) => (int)MathF.Ceiling(intensity * 255);

	private static TapKind GetTapKind(float sharpness) => sharpness switch
	{
		< 1f / 3 => TapKind.Thud,
		< 2f / 3 => TapKind.Click,
		_ => TapKind.Tick,
	};

	[SupportedOSPlatform("android30.0")]
	private static int? GetPrimitive(TapKind kind) => kind switch
	{
		TapKind.Tick => (int)VibrationEffectCompositionPrimitive.Tick,
		TapKind.Click => (int)VibrationEffectCompositionPrimitive.Click,
		TapKind.Thud => OperatingSystem.IsAndroidVersionAtLeast(31) ? (int)VibrationEffectCompositionPrimitive.Thud : null,
		_ => throw new UnreachableException($"Unhandled {nameof(TapKind)}: {kind}."),
	};

	private static int GetPredefinedEffect(Tap tap) => tap switch
	{
		{ Kind: TapKind.Tick } or { Intensity: < 0.5f } => (int)VibrationEffectEffectType.EffectTick,
		{ Intensity: < 1f } => (int)VibrationEffectEffectType.EffectClick,
		_ => (int)VibrationEffectEffectType.EffectHeavyClick,
	};

	private static long GetPulseDuration(Tap tap, bool hasAmplitudeControl)
	{
		var duration = GetBasePulseDuration(tap.Kind);

		return hasAmplitudeControl ? duration : (long)MathF.Round(duration * MathF.Max(1, 2 * tap.Intensity));
	}

	// Pulse lengths for devices without haptic primitives. Some vibration motors can't produce shorter pulses.
	private static long GetBasePulseDuration(TapKind kind) => kind switch
	{
		TapKind.Tick => 15,
		TapKind.Click => 25,
		TapKind.Thud => 40,
		_ => throw new UnreachableException($"Unhandled {nameof(TapKind)}: {kind}."),
	};

	/// <summary>
	/// One tap in a haptic.
	/// </summary>
	/// <param name="Kind">How the tap feels.</param>
	/// <param name="Intensity">How strong the tap is, from 0 (exclusive) to 1.</param>
	/// <param name="DelayMilliseconds">The pause before the tap, measured from the end of the previous tap.</param>
	private readonly record struct Tap(TapKind Kind, float Intensity, int DelayMilliseconds = 0);

	private enum VibrationUsage
	{
		Touch,
		Media,
	}

	private enum TapKind
	{
		/// <summary>A short, light tick.</summary>
		Tick,

		/// <summary>A crisp click.</summary>
		Click,

		/// <summary>A dull, low thud.</summary>
		Thud,
	}
}
