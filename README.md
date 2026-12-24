# Mauimazing.Haptics

[![NuGet](https://img.shields.io/nuget/v/Com.Mauimazing.Haptics)](https://www.nuget.org/packages/Com.Mauimazing.Haptics)
[![CI](https://github.com/mauimazing/Mauimazing.Haptics/actions/workflows/ci.yml/badge.svg)](https://github.com/mauimazing/Mauimazing.Haptics/actions/workflows/ci.yml)
[![License](https://img.shields.io/badge/license-MIT-blue)](https://github.com/mauimazing/Mauimazing.Haptics/blob/main/LICENSE)

Haptics for .NET MAUI. One `IHapticPlayer` API for Android, iOS, Mac Catalyst and Windows that plays system haptics and your own patterns, with safe fallbacks on devices without haptic hardware.
Learn more at [mauimazing.com/docs/plugins/haptics](https://mauimazing.com/docs/plugins/haptics).

[![Plugins for .NET MAUI. One API for Android, iOS, Mac Catalyst and Windows. Get started.](https://raw.githubusercontent.com/mauimazing/Mauimazing.Haptics/main/assets/readme-banner-lagoon.svg)](https://mauimazing.com/)

## Features

- **System haptics.** Selection, success, warning, error and five impact styles, played with each platform's native haptics.
- **Custom patterns.** Design your own haptics from taps and buzzes, each with its own intensity and sharpness.
- **One API for every platform.** Shared code uses `IHapticPlayer` and needs no `#if` blocks. Platforms without haptic hardware get a no-op implementation.
- **Hardware detection.** `IsSupported` tells you whether the current device can play haptics, so you only offer haptics settings where they work.
- **Dependency injection or static access.** Register with `UseMauimazingHaptics()` and inject `IHapticPlayer`, or use `HapticPlayer.Default`.
- **Native AOT and trimming compatible.** The AOT and trimming analyzers run on every build.
- **Nullable annotations and XML documentation** for every public API.
- **Source Link and symbol packages**, so you can step into the library source while debugging.

## Compatibility

| Plugin | .NET MAUI | Android                | iOS          | Mac Catalyst | Windows              |
| ------ | --------- | ---------------------- | ------------ | ------------ | -------------------- |
| 0.x    | 10        | 5.0 (API 21) and later | 15 and later | 15 and later | 10.0.17763 and later |

Haptics play on Android phones and on iPhones with a Taptic Engine. Mac Catalyst and Windows get a no-op implementation, and `IsSupported` is `false` there, as it is on simulators and iPads.

## Demo

The [`samples`](https://github.com/mauimazing/Mauimazing.Haptics/tree/main/samples) folder has a .NET MAUI app for Android and iOS with a button for every system haptic, sliders for intensity and sharpness, and example patterns. The [sample README](https://github.com/mauimazing/Mauimazing.Haptics/blob/main/samples/README.md) explains how to run it on a phone, which you need to feel haptics.

## Guides

- [System haptics](https://mauimazing.com/docs/plugins/haptics/system-haptics), which haptic fits which moment and how each platform plays it
- [Custom patterns](https://mauimazing.com/docs/plugins/haptics/custom-patterns), what intensity and sharpness do on Android and on iOS
- [Installation](https://mauimazing.com/docs/plugins/haptics/installation), the registration and the notes for each platform

## Installation

```shell
dotnet add package Com.Mauimazing.Haptics
```

Register the plugin in `MauiProgram.cs`:

```csharp
using Mauimazing.Haptics;

builder
    .UseMauiApp<App>()
    .UseMauimazingHaptics();
```

On Android, the package adds the `VIBRATE` permission to your app's manifest, so there is nothing else to set up.

## Usage

### Play a system haptic

Inject `IHapticPlayer` and play one of the predefined haptics. `Play` returns immediately, works from any thread and does nothing on a device without haptic hardware:

```csharp
public class CheckoutViewModel(IHapticPlayer hapticPlayer)
{
    public void OnOrderPlaced() => hapticPlayer.Play(SystemHaptic.Success);
}
```

`SystemHaptic` has `Selection`, `Success`, `Warning`, `Error` and the impacts `LightImpact`, `MediumImpact`, `HeavyImpact`, `SoftImpact` and `RigidImpact`. They follow the user's haptics settings on both platforms.

### Design your own pattern

A pattern is a list of taps and buzzes. Each has an intensity and a sharpness from 0 to 1, and a time measured from the start of the pattern:

```csharp
var heartbeat = new HapticPattern(
[
    HapticEvent.Tap(intensity: 1f, sharpness: 0.3f),
    HapticEvent.Tap(intensity: 0.6f, sharpness: 0.2f, time: TimeSpan.FromMilliseconds(150)),
]);

hapticPlayer.Play(heartbeat);
```

Patterns are immutable, so create them once and reuse them. Playing a pattern stops the pattern that is playing.

### Show haptics settings only where they work

You don't need to check `IsSupported` before you call `Play`. Use it to decide whether your app offers haptics settings:

```csharp
public bool HapticsAvailable => hapticPlayer.IsSupported;
```

### Use it without dependency injection

`HapticPlayer.Default` is the same instance that dependency injection resolves:

```csharp
HapticPlayer.Default.Play(SystemHaptic.Selection);
```

## Documentation

See [mauimazing.com/docs/plugins/haptics](https://mauimazing.com/docs/plugins/haptics) for the methods and types, and for how iOS and Android play each haptic.

## Development

You need the .NET SDK pinned in `global.json`, the .NET MAUI workload (`dotnet workload install maui`) and, for iOS, the Xcode version that the workload requires.

```shell
dotnet build Mauimazing.Haptics.slnx
dotnet test --project tests/Mauimazing.Haptics.Tests
```

Platform code is split by filename suffix: `*.android.cs`, `*.ios.cs`, `*.maccatalyst.cs`, `*.macios.cs` for iOS and Mac Catalyst, `*.windows.cs`, and `*.net.cs` for the plain `net10.0` target that the unit tests run.

Pull requests are squash-merged, so the title follows [Conventional Commits](https://www.conventionalcommits.org): `feat:` and `fix:` cause a release, `docs:`, `chore:`, `ci:`, `test:` and `refactor:` don't. [release-please](https://github.com/googleapis/release-please) keeps a release pull request with the next version and the changelog, and merging it publishes the package to NuGet. The versions follow [Semantic Versioning](https://semver.org) and are listed on the [releases page](https://github.com/mauimazing/Mauimazing.Haptics/releases).

Report bugs and request features in [GitHub Issues](https://github.com/mauimazing/Mauimazing.Haptics/issues).

## License

See [LICENSE](https://github.com/mauimazing/Mauimazing.Haptics/blob/main/LICENSE).
