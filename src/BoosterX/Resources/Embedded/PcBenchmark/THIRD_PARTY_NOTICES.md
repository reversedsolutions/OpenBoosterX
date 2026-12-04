# Third-party notices

## GameTechDev PresentMon / PresentData

- Upstream: https://github.com/GameTechDev/PresentMon
- Release: `v2.5.1`
- Commit: `3e06c7dcb922e411bae38503b51ab501be61c37f`
- License: MIT

The complete upstream MIT text is reproduced at `third_party/PresentMon-v2.5.1/LICENSE.txt`. Source provenance and local compatibility adaptations are documented in `third_party/PresentMon-v2.5.1/PROVENANCE.md`.

Imported components are the `PresentData` realtime consumer/session and generated ETW provider headers, `Provider/PresentMonProvider`, current `IntelPresentMon/CommonUtilities/mc` Unified Metrics Calculator sources, and the minimal transitive CommonUtilities headers/implementations compiled by `CMakeLists.txt`. The PresentMon service, middleware, UI, console, telemetry, control stacks, and vendor control APIs are not included or required.

Local compatibility adaptations only remove the optional upstream logging/stacktrace dependency and use direct Win32 handle error handling. PresentData event decoding, ETW provider definitions, official application provider contract, and metrics sources are otherwise unmodified.

Microsoft Windows SDK FXC is a build tool and is not redistributed. Its generated DXBC shader bytecode is committed for reproducibility.
