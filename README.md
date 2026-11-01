# Mauimazing.Haptics

[![CI](https://github.com/mauimazing/Mauimazing.Haptics/actions/workflows/ci.yml/badge.svg)](https://github.com/mauimazing/Mauimazing.Haptics/actions/workflows/ci.yml)
[![NuGet](https://img.shields.io/nuget/v/Mauimazing.Haptics.svg)](https://www.nuget.org/packages/Mauimazing.Haptics)
[![.NET MAUI 10](https://img.shields.io/badge/.NET%20MAUI-10-512BD4.svg)](https://dotnet.microsoft.com/apps/maui)
[![License: MIT](https://img.shields.io/badge/license-MIT-blue.svg)](https://github.com/mauimazing/Mauimazing.Haptics/blob/main/LICENSE)

Haptics for .NET MAUI. One `IHapticPlayer` API for Android, iOS, Mac Catalyst and Windows, with dependency injection support and safe fallbacks on devices without haptic hardware.

## Features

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

Then inject `IHapticPlayer` wherever you need it:

```csharp
public class SettingsViewModel(IHapticPlayer hapticPlayer)
{
    public bool HapticsAvailable => hapticPlayer.IsSupported;
}
```

If you don't use dependency injection, use the static `HapticPlayer.Default` instead.

## Platform support

| Platform     | Minimum version | Haptics                         |
| ------------ | --------------- | ------------------------------- |
| Android      | API 21          | Yes                             |
| iOS          | 15.0            | Yes (iPhone with Taptic Engine) |
| Mac Catalyst | 15.0            | No-op (no haptic hardware)      |
| Windows      | 10.0.17763.0    | No-op                           |

Check `IHapticPlayer.IsSupported` before you rely on haptics. It returns `false` on simulators, iPads and Macs.

## Sample app

The [`samples`](https://github.com/mauimazing/Mauimazing.Haptics/tree/main/samples) folder has a .NET MAUI app for Android and iOS that uses the plugin and shows what it detects on your device. Clone the repository and run it to try the plugin before you add it to your own app:

```shell
dotnet build samples/Mauimazing.Haptics.Sample -t:Run -f net10.0-android
dotnet build samples/Mauimazing.Haptics.Sample -t:Run -f net10.0-ios
```

Haptics need real hardware, so use a physical phone to test them. The [sample README](https://github.com/mauimazing/Mauimazing.Haptics/blob/main/samples/README.md) explains how to run the app on an iPhone.

## Roadmap

- [ ] System haptics: selection, success, warning, error, impacts
- [ ] Custom patterns: taps and buzzes with intensity and sharpness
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
