# Mauimazing.Haptics

[![CI](https://github.com/mauimazing/Mauimazing.Haptics/actions/workflows/ci.yml/badge.svg)](https://github.com/mauimazing/Mauimazing.Haptics/actions/workflows/ci.yml)
[![NuGet](https://img.shields.io/nuget/v/Mauimazing.Haptics.svg)](https://www.nuget.org/packages/Mauimazing.Haptics)
[![.NET MAUI 10](https://img.shields.io/badge/.NET%20MAUI-10-512BD4.svg)](https://dotnet.microsoft.com/apps/maui)
[![License: MIT](https://img.shields.io/badge/license-MIT-blue.svg)](https://github.com/mauimazing/Mauimazing.Haptics/blob/main/LICENSE)

Haptics for .NET MAUI. One `IHapticPlayer` API for Android, iOS, Mac Catalyst and Windows, with dependency injection support and safe fallbacks on devices without haptic hardware.

## Features

- **System haptics.** Selection, success, warning, error and five impact styles, played with each platform's native haptics.
- **Custom patterns.** Design your own haptics from taps and buzzes, each with its own intensity and sharpness.
- **One API for every platform.** Shared code uses `IHapticPlayer` and needs no `#if` blocks. Platforms without haptic hardware get a no-op implementation.
- **Hardware detection.** `IsSupported` tells you whether the current device can play haptics, so you only offer haptics settings where they work.
- **Dependency injection or static access.** Register with `UseMauimazingHaptics()` and inject `IHapticPlayer`, or use `HapticPlayer.Default`.
- **Native AOT and trimming compatible.** The AOT and trimming analyzers run on every build.
- **Nullable annotations and XML documentation** for every public API.
- **Source Link and symbol packages**, so you can step into the library source while debugging.

## Installation

```shell
dotnet add package Mauimazing.Haptics
```

## Getting started

Register the plugin in `MauiProgram.cs`:

```csharp
using Mauimazing.Haptics;

builder
    .UseMauiApp<App>()
    .UseMauimazingHaptics();
```

Then inject `IHapticPlayer` wherever you need it, and play a haptic:

```csharp
public class CheckoutViewModel(IHapticPlayer hapticPlayer)
{
    public void OnOrderPlaced() => hapticPlayer.Play(SystemHaptic.Success);
}
```

If you don't use dependency injection, use the static `HapticPlayer.Default` instead:

```csharp
HapticPlayer.Default.Play(SystemHaptic.Selection);
```

## System haptics

`Play(SystemHaptic)` plays a short, predefined haptic that feels like the haptics the platform uses itself. It returns immediately, and you can call it from any thread.

| `SystemHaptic`                               | Use it when                                                              |
| -------------------------------------------- | ------------------------------------------------------------------------ |
| `Selection`                                  | A selection changes, for example when a picker moves to the next value   |
| `Success`                                    | A task or action succeeded                                               |
| `Warning`                                    | A task or action produced a warning                                      |
| `Error`                                      | A task or action failed                                                  |
| `LightImpact`, `MediumImpact`, `HeavyImpact` | UI elements collide or snap into place. Match the weight to their size.  |
| `SoftImpact`, `RigidImpact`                  | Soft and flexible, or hard and rigid, UI elements collide                |

How each platform plays them:

- **iOS** uses UIKit's feedback generators (`UISelectionFeedbackGenerator`, `UINotificationFeedbackGenerator` and `UIImpactFeedbackGenerator`), so the haptics are the same ones the system uses.
- **Android** uses the device's haptic primitives on Android 11 and later, where the device supports them. Otherwise it uses the predefined tick and click effects that the device maker tuned, on Android 10 and later, and short vibration patterns on older versions. On those older devices, if the vibration motor can't change its strength, stronger haptics play longer pulses.

Haptics follow the user's settings. iOS skips them when System Haptics is turned off, and Android skips them when touch feedback is turned off.

You don't need to check `IsSupported` before you call `Play`: on devices without haptic hardware, nothing happens. Use `IsSupported` to decide whether to show haptics settings in your app:

```csharp
public class SettingsViewModel(IHapticPlayer hapticPlayer)
{
    public bool HapticsAvailable => hapticPlayer.IsSupported;
}
```

## Custom patterns

`Play(HapticPattern)` plays a haptic you design yourself. A pattern is a list of events, and each event is a tap or a buzz:

- A **tap** (`HapticEvent.Tap`) is a short, single impulse, like a knock.
- A **buzz** (`HapticEvent.Buzz`) is a vibration that lasts as long as you say.

Every event has an **intensity** and a **sharpness**, both from 0 to 1. Intensity sets how strong the event feels. Sharpness sets how it feels: low values feel round and dull, high values feel crisp and precise. `time` sets when the event starts, measured from the start of the pattern.

```csharp
var heartbeat = new HapticPattern(
[
    HapticEvent.Tap(intensity: 1f, sharpness: 0.3f),
    HapticEvent.Tap(intensity: 0.6f, sharpness: 0.2f, time: TimeSpan.FromMilliseconds(150)),
]);

hapticPlayer.Play(heartbeat);
```

```csharp
var rumble = new HapticPattern(
[
    HapticEvent.Buzz(intensity: 0.6f, sharpness: 0.1f, duration: TimeSpan.FromMilliseconds(600)),
]);
```

Patterns are immutable, so create them once and reuse them. Events can overlap. Like `Play(SystemHaptic)`, `Play(HapticPattern)` returns immediately and you can call it from any thread. Playing a pattern stops the pattern that is playing.

Patterns aren't touch feedback, so Android plays them as media vibrations: turning off touch feedback doesn't skip them, but on Android 13 and later, turning off media vibration does.

How each platform plays them:

- **iOS** plays patterns with Core Haptics, which supports intensity and sharpness directly. Overlapping events play together.
- **Android** can't set sharpness directly:
  - Patterns made only of taps use the device's haptic primitives on Android 11 and later, where the device supports them. Sharpness picks the primitive: low sharpness plays a thud, medium a click and high a tick. Intensity sets its strength.
  - Patterns with buzzes, patterns with taps that start before the previous primitive ends, and devices without haptic primitives play as a waveform. Intensity sets the vibration strength, and where events overlap, the stronger one wins. If the vibration motor can't change its strength, stronger taps play longer pulses.

## Platform support

| Platform     | Minimum version | Haptics                         |
| ------------ | --------------- | ------------------------------- |
| Android      | API 21          | Yes                             |
| iOS          | 15.0            | Yes (iPhone with Taptic Engine) |
| Mac Catalyst | 15.0            | No-op (no haptic hardware)      |
| Windows      | 10.0.17763.0    | No-op                           |

Check `IHapticPlayer.IsSupported` before you rely on haptics. It returns `false` on simulators, iPads and Macs.

On Android, playing haptics needs the `VIBRATE` permission. The package adds it to your app's manifest automatically, so you don't have to declare it.

## Sample app

The [`samples`](https://github.com/mauimazing/Mauimazing.Haptics/tree/main/samples) folder has a .NET MAUI app for Android and iOS with a button for every system haptic, sliders to try intensity and sharpness, and example patterns. It also shows what the plugin detects on your device. Clone the repository and run it to try the plugin before you add it to your own app:

```shell
dotnet build samples/Mauimazing.Haptics.Sample -t:Run -f net10.0-android
dotnet build samples/Mauimazing.Haptics.Sample -t:Run -f net10.0-ios
```

Haptics need real hardware, so use a physical phone to test them. The [sample README](https://github.com/mauimazing/Mauimazing.Haptics/blob/main/samples/README.md) explains how to run the app on an iPhone.

## Roadmap

- [x] System haptics: selection, success, warning, error, impacts
- [x] Custom patterns: taps and buzzes with intensity and sharpness
- [ ] AHAP file playback on iOS and Android
- [ ] Built-in pattern library

## Versioning and releases

Mauimazing.Haptics follows [Semantic Versioning](https://semver.org). Releases are automated with [release-please](https://github.com/googleapis/release-please), and every release comes with release notes on the [releases page](https://github.com/mauimazing/Mauimazing.Haptics/releases) and in `CHANGELOG.md`.

## Building from source

Requirements: the .NET SDK pinned in `global.json`, the .NET MAUI workload (`dotnet workload install maui`), and for iOS the Xcode version that your workload requires.

```shell
dotnet build Mauimazing.Haptics.slnx
dotnet test --project tests/Mauimazing.Haptics.Tests
```

Platform-specific code uses filename suffixes: `*.android.cs`, `*.ios.cs`, `*.maccatalyst.cs`, `*.macios.cs` (iOS and Mac Catalyst), `*.windows.cs` and `*.net.cs` (platform-neutral `net10.0`, used by the unit tests).

## Contributing

Contributions are welcome. PRs are squash-merged and the PR title becomes the commit message, so PR titles must follow [Conventional Commits](https://www.conventionalcommits.org): `feat: …` for new features, `fix: …` for bug fixes, and `feat!: …` for breaking changes. Other types such as `docs:`, `chore:`, `ci:`, `test:` and `refactor:` don't trigger a release.

release-please keeps a release PR with the next version and changelog up to date. Merging that PR publishes the package to NuGet.

## Support

Report bugs and request features in [GitHub Issues](https://github.com/mauimazing/Mauimazing.Haptics/issues).

## License

[MIT](https://github.com/mauimazing/Mauimazing.Haptics/blob/main/LICENSE) © mauimazing
