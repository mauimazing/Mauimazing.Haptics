# Mauimazing.Haptics sample app

A small .NET MAUI app for Android and iOS that plays every haptic Mauimazing.Haptics offers and shows what it detects on your device. Use it to try the plugin before you add it to your own app, or to test changes to the library. It references the library source, so every change under `src/` shows up the next time you run it.

## What it shows

- **System haptics:** a button for every `SystemHaptic`, grouped into selection, notification and impact. Tap one to feel it.
- **Custom patterns:** sliders for intensity and sharpness with a button that plays a tap and one that plays a buzz, so you can feel what the values do. Below them are example patterns: heartbeat, knock, ramp up, rumble and explosion.
- **Haptics support:** whether the device has haptic hardware (`IHapticPlayer.IsSupported`), with a reason when it doesn't, for example "The iOS Simulator has no Taptic Engine".
- **API:** the calls the app makes and what they return on this device: the injected `IHapticPlayer`, the static `HapticPlayer.Default`, and a check that both return the same instance.
- **Device:** platform, OS version, model, idiom and whether it runs on a physical device or an emulator/simulator.

The interesting code is in four files:

| File | What it does |
| ---- | ------------ |
| [`MauiProgram.cs`](Mauimazing.Haptics.Sample/MauiProgram.cs) | Registers the plugin with `UseMauimazingHaptics()` |
| [`MainViewModel.cs`](Mauimazing.Haptics.Sample/MainViewModel.cs) | Gets `IHapticPlayer` injected, reads `IsSupported` and plays haptics with `Play` |
| [`SamplePatterns.cs`](Mauimazing.Haptics.Sample/SamplePatterns.cs) | Defines the example patterns from taps and buzzes |
| [`MainPage.xaml`](Mauimazing.Haptics.Sample/MainPage.xaml) | Binds each system haptic button to `PlayCommand` with its `SystemHaptic`, and each example to `PlayPatternCommand` with its `HapticPattern` |

## Requirements

- The .NET SDK pinned in [`global.json`](../global.json) and the MAUI workload: `dotnet workload install maui`
- **Android:** the Android SDK, plus an emulator or a phone with USB debugging enabled
- **iOS:** a Mac with the Xcode version your MAUI workload requires

Haptics need real hardware. Simulators, iPads and Macs report `IsSupported = false`, and you can't feel vibration in an emulator, so use a physical phone to test haptics properly.

## Run it

Run these commands from the repository root. You can also open `Mauimazing.Haptics.slnx` in Visual Studio, Rider or VS Code, pick `Mauimazing.Haptics.Sample` as the startup project, and choose a device.

### Android

Start an emulator or connect a phone, then run:

```shell
dotnet build samples/Mauimazing.Haptics.Sample -t:Run -f net10.0-android
```

If more than one device is connected, choose one with `adb devices` and add `-p:AdbTarget=-s%20<serial>`.

### iOS Simulator

```shell
dotnet build samples/Mauimazing.Haptics.Sample -t:Run -f net10.0-ios
```

The app opens in the default simulator. To pick a different one, find its UDID with `xcrun simctl list devices` and add `-p:_DeviceName=:v2:udid=<UDID>`.

### iPhone

1. Connect your iPhone, unlock it, and turn on Developer Mode (Settings > Privacy & Security > Developer Mode).
2. Change `ApplicationId` in [`Mauimazing.Haptics.Sample.csproj`](Mauimazing.Haptics.Sample/Mauimazing.Haptics.Sample.csproj) to an ID that is unique to you, for example `com.yourname.haptics.sample`. Apple doesn't let two teams sign the same bundle ID.
3. In Xcode, sign in with your Apple ID (Xcode > Settings > Accounts). A free account is enough for development.
4. Find the device UDID with `xcrun xctrace list devices` (or in Xcode under Window > Devices and Simulators), then run:

   ```shell
   dotnet build samples/Mauimazing.Haptics.Sample -t:Run -f net10.0-ios \
     -p:RuntimeIdentifier=ios-arm64 \
     -p:_DeviceName=<UDID>
   ```

If signing fails, deploy once from Visual Studio or Rider with automatic provisioning, or see [Provisioning for iOS devices](https://learn.microsoft.com/dotnet/maui/ios/device-provisioning/).

## Troubleshooting

- **Android: `XA0137` (`run-as` failed) or "Activity class does not exist".** Unlock the emulator or phone and run again. Android doesn't create app data or start new apps until the device has been unlocked once after boot.
- **iOS: "This version of .NET for iOS requires Xcode …".** Your Xcode doesn't match the installed iOS workload. Install the Xcode version from the message, or update the workload with `dotnet workload update`.

## Using the plugin in your own app

The sample uses a project reference so it always builds against the latest library source. In your own app, install the NuGet package instead:

```shell
dotnet add package Com.Mauimazing.Haptics
```

Then follow [Installation](../README.md#installation) and [Usage](../README.md#usage) in the main README.
