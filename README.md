<p align="center">
  <a href="https://discord.gg/gwpQGtyfKS">
    <img src="assets/banner.png" alt="Reversed Solutions" width="350" />
  </a>
</p>

<p align="center">
  <img src="https://img.shields.io/badge/C%23-.NET%204.8%20(WPF)-3f3f46?style=for-the-badge&logo=dotnet&logoColor=ffffff&labelColor=09090b" alt="C# .NET 4.8 WPF" />
  <img src="https://img.shields.io/badge/MSBuild-VS%202022-52525b?style=for-the-badge&logo=visualstudio&logoColor=ffffff&labelColor=09090b" alt="MSBuild VS 2022" />
  <img src="https://img.shields.io/badge/License-MIT-3f3f46?style=for-the-badge&labelColor=09090b" alt="MIT License" />
</p>

<p align="center">
  <img src="assets/divider.svg" alt="" width="720" />
</p>

<p align="center">
  <img src="assets/jak.jpg" alt="jak" height="150" />
  <img src="assets/hack.jpg" alt="hack" height="150" />
  <img src="assets/deobf2.png" alt="deobf2" height="150" />
  <img src="assets/deobf.jpg" alt="deobf" height="150" />
</p>

<p align="center">
  <img src="assets/divider.svg" alt="" width="720" />
</p>

## Structure

```text
OpenBoosterX/
├── src/
│   ├── BoosterX/                     # Main WPF desktop application (.NET Framework 4.8)
│   │   ├── Core/                     # Core services, managers, handlers, helpers, models, enums & interop
│   │   │   ├── Collections/          # Custom collections, dictionaries, queues & caches
│   │   │   ├── Common/               # Shared core primitives & base types
│   │   │   ├── Enums/                # Modes, kinds, options, states & status enums
│   │   │   ├── Exceptions/           # Custom domain & runtime exceptions
│   │   │   ├── Handlers/             # Action, request & event handlers
│   │   │   ├── Helpers/              # Utility & helper classes
│   │   │   ├── Infrastructure/       # Providers, factories, clients, guards & logging
│   │   │   ├── Interop/              # Win32, WMI & registry interop wrappers
│   │   │   ├── Managers/             # Resource, license, config & state managers
│   │   │   ├── Models/               # DTOs, models, entries & snapshots
│   │   │   └── Services/             # Core application & hardware services
│   │   ├── Dependencies/             # Architecture-specific embedded LibreHardwareMonitorLib (x64 / arm64)
│   │   ├── Domain/                   # Core tweaking domain definitions
│   │   ├── Internal/                 # Internalized JSON and DiscordRPC support layers
│   │   ├── Modules/                  # Feature modules & WPF Views (XAML + code-behind)
│   │   │   ├── AppFeatures/          # AmdPboTuner, Bios, CS2, EventX, GameModeX, GameReadyX, StoreX, StresserX, etc.
│   │   │   ├── Backup/               # System backup & restore views and services
│   │   │   ├── Common/               # Shared UserControls, Behaviours, and UI/Hardware utilities
│   │   │   ├── ExpApplying/          # Express optimization apply pipeline
│   │   │   ├── Fixes/                # System & Windows troubleshooting fixes
│   │   │   ├── MainPage/             # Dashboard overview & memory/disk review controls
│   │   │   ├── MainWindow/           # Shell window, navigation frame, EULA & PIN overlay
│   │   │   ├── ParentalControl/      # PIN protection settings
│   │   │   ├── PcBenchmark/          # Benchmark runner, results & leaderboard views
│   │   │   ├── Settings/             # Application preferences & localization controls
│   │   │   ├── Tweaking/             # Windows services, registry, Nvidia, audio, telemetry & debloat tweaks
│   │   │   └── Tweax/                # AI assistant chat & custom window views
│   │   ├── PcBenchmark/              # Benchmark scoring & measurement policies
│   │   ├── Properties/               # AssemblyInfo, Settings & Resources.resx
│   │   ├── RemoteRepairContract/     # Remote repair rule contracts
│   │   ├── Resources/                # Styles, 29 language dictionaries, icons, fonts, JSON data & BIOS/tweak scripts
│   │   └── UI/                       # Custom WPF controls (WebpImage, ThemeColors, Converters)
│   ├── NvNative/                     # NVAPI DRS native interop class library
│   └── PIManagerX/                   # System interop library (CoreAudio, WinABFeature, DiskDetector, WFP, Win32)
├── libs/                             # Third-party managed & native (x64) runtime libraries
├── assets/                           # Repository banner, dividers & media
├── .github/workflows/                # Automated Windows MSBuild CI workflow
├── LICENSE                           # MIT License
└── OpenBoosterX.sln                  # Visual Studio 2022 solution
```

## Build

Requires Visual Studio 2022 (or Build Tools 2022) and the .NET Framework 4.8 Developer Pack.

```powershell
msbuild OpenBoosterX.sln /p:Configuration=Release /t:Rebuild
```

Output binaries are placed in `src/BoosterX/bin/Release/`:
- `BoosterX.exe`
- `NvNative.dll`
- `PIManagerX.dll`
- `libSkiaSharp.dll`
- `wfpx.dll`
- `de/`, `es/`, `fr/`, `it/`, `ja/`, `pl/`, `ru/`, `sv/`, `tr/`, `zh-cn/`, `zh-hant/`

## Run

```powershell
.\src\BoosterX\bin\Release\BoosterX.exe
```

## License

Released under the [MIT License](LICENSE).
