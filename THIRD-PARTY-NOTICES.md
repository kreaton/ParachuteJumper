# Third-party notices

**Parachute Jumper (ParachuteJumper)** is © 2026 Per Hejndorf and is licensed under the [MIT License](LICENSE), except where stated below. This file lists the third-party components and assets it uses, each under its own licence. Licence texts and copyright notices are kept by the upstream projects at the *Source* links; where a licence requires its notice to travel with binaries, the upstream package already carries it.

_Last reviewed: 2026-12-23. Versions are the ones resolved in this repository at that date; Dependabot keeps them current, so check the project files for the exact version of a given release._

## Libraries included in the application

| Library | Version | Licence | Source | Modified |
|---|---|---|---|---|
| .NET runtime and Blazor WebAssembly (shipped in `_framework/`) | 10.0 | MIT | [dotnet/runtime](https://github.com/dotnet/runtime), [dotnet/aspnetcore](https://github.com/dotnet/aspnetcore) | No |
| Microsoft.AspNetCore.Components.WebAssembly | 10.0.16 | MIT | [NuGet](https://www.nuget.org/packages/Microsoft.AspNetCore.Components.WebAssembly/10.0.16) | No |

<details>
<summary>Indirect (transitive) dependencies — 25 packages</summary>

These packages are pulled in by the libraries above and are shipped with the application. All are used unmodified.

| Library | Version | Licence | Source | Modified |
|---|---|---|---|---|
| Microsoft.AspNetCore.Authorization | 10.0.16 | MIT | [NuGet](https://www.nuget.org/packages/Microsoft.AspNetCore.Authorization/10.0.16) | No |
| Microsoft.AspNetCore.Components | 10.0.16 | MIT | [NuGet](https://www.nuget.org/packages/Microsoft.AspNetCore.Components/10.0.16) | No |
| Microsoft.AspNetCore.Components.Forms | 10.0.16 | MIT | [NuGet](https://www.nuget.org/packages/Microsoft.AspNetCore.Components.Forms/10.0.16) | No |
| Microsoft.AspNetCore.Components.Web | 10.0.16 | MIT | [NuGet](https://www.nuget.org/packages/Microsoft.AspNetCore.Components.Web/10.0.16) | No |
| Microsoft.AspNetCore.Metadata | 10.0.16 | MIT | [NuGet](https://www.nuget.org/packages/Microsoft.AspNetCore.Metadata/10.0.16) | No |
| Microsoft.Extensions.Configuration | 10.0.16 | MIT | [NuGet](https://www.nuget.org/packages/Microsoft.Extensions.Configuration/10.0.16) | No |
| Microsoft.Extensions.Configuration.Abstractions | 10.0.16 | MIT | [NuGet](https://www.nuget.org/packages/Microsoft.Extensions.Configuration.Abstractions/10.0.16) | No |
| Microsoft.Extensions.Configuration.Binder | 10.0.16 | MIT | [NuGet](https://www.nuget.org/packages/Microsoft.Extensions.Configuration.Binder/10.0.16) | No |
| Microsoft.Extensions.Configuration.FileExtensions | 10.0.16 | MIT | [NuGet](https://www.nuget.org/packages/Microsoft.Extensions.Configuration.FileExtensions/10.0.16) | No |
| Microsoft.Extensions.Configuration.Json | 10.0.16 | MIT | [NuGet](https://www.nuget.org/packages/Microsoft.Extensions.Configuration.Json/10.0.16) | No |
| Microsoft.Extensions.DependencyInjection | 10.0.16 | MIT | [NuGet](https://www.nuget.org/packages/Microsoft.Extensions.DependencyInjection/10.0.16) | No |
| Microsoft.Extensions.DependencyInjection.Abstractions | 10.0.16 | MIT | [NuGet](https://www.nuget.org/packages/Microsoft.Extensions.DependencyInjection.Abstractions/10.0.16) | No |
| Microsoft.Extensions.Diagnostics | 10.0.16 | MIT | [NuGet](https://www.nuget.org/packages/Microsoft.Extensions.Diagnostics/10.0.16) | No |
| Microsoft.Extensions.Diagnostics.Abstractions | 10.0.16 | MIT | [NuGet](https://www.nuget.org/packages/Microsoft.Extensions.Diagnostics.Abstractions/10.0.16) | No |
| Microsoft.Extensions.FileProviders.Abstractions | 10.0.16 | MIT | [NuGet](https://www.nuget.org/packages/Microsoft.Extensions.FileProviders.Abstractions/10.0.16) | No |
| Microsoft.Extensions.FileProviders.Physical | 10.0.16 | MIT | [NuGet](https://www.nuget.org/packages/Microsoft.Extensions.FileProviders.Physical/10.0.16) | No |
| Microsoft.Extensions.FileSystemGlobbing | 10.0.16 | MIT | [NuGet](https://www.nuget.org/packages/Microsoft.Extensions.FileSystemGlobbing/10.0.16) | No |
| Microsoft.Extensions.Logging | 10.0.16 | MIT | [NuGet](https://www.nuget.org/packages/Microsoft.Extensions.Logging/10.0.16) | No |
| Microsoft.Extensions.Logging.Abstractions | 10.0.16 | MIT | [NuGet](https://www.nuget.org/packages/Microsoft.Extensions.Logging.Abstractions/10.0.16) | No |
| Microsoft.Extensions.Options | 10.0.16 | MIT | [NuGet](https://www.nuget.org/packages/Microsoft.Extensions.Options/10.0.16) | No |
| Microsoft.Extensions.Options.ConfigurationExtensions | 10.0.16 | MIT | [NuGet](https://www.nuget.org/packages/Microsoft.Extensions.Options.ConfigurationExtensions/10.0.16) | No |
| Microsoft.Extensions.Primitives | 10.0.16 | MIT | [NuGet](https://www.nuget.org/packages/Microsoft.Extensions.Primitives/10.0.16) | No |
| Microsoft.Extensions.Validation | 10.0.16 | MIT | [NuGet](https://www.nuget.org/packages/Microsoft.Extensions.Validation/10.0.16) | No |
| Microsoft.JSInterop | 10.0.16 | MIT | [NuGet](https://www.nuget.org/packages/Microsoft.JSInterop/10.0.16) | No |
| Microsoft.JSInterop.WebAssembly | 10.0.16 | MIT | [NuGet](https://www.nuget.org/packages/Microsoft.JSInterop.WebAssembly/10.0.16) | No |

</details>

## Build, test and tooling (not distributed)

Used to build, test or render promotional material only; not part of the shipped application.

| Library | Version | Licence | Source | Modified |
|---|---|---|---|---|
| Microsoft.AspNetCore.Components.WebAssembly.DevServer | 11.0.1 | MIT | [NuGet](https://www.nuget.org/packages/Microsoft.AspNetCore.Components.WebAssembly.DevServer/11.0.1) | No |

## Fonts

None shipped. The app uses the fonts installed on the user's device.

## Online services

| Service | Use |
|---|---|
| [Cloudflare Web Analytics](https://www.cloudflare.com/web-analytics/) | Page view statistics. The script is loaded from Cloudflare, not shipped |

## Icons, images, audio and video

| Asset(s) | Origin | Licence |
|---|---|---|
| `art/icon.svg`, `src/ParachuteJumper/wwwroot/icons/` (8 files: .png, rendered from `art/icon.svg` by `tools/make-icons.ps1`) | Drawn as SVG by the author (written with an AI coding agent), not made with an image-generation tool | MIT (as part of this project) |
| The scene, plane, parachutist and windsock (`src/ParachuteJumper/Components/`) | Drawn as SVG in the source code (written with an AI coding agent), not made with an image-generation tool | MIT (as part of this project) |
| Sounds (`src/ParachuteJumper/wwwroot/js/sounds.js`) | Made at run time from tones and noise with the Web Audio API (code written with an AI coding agent); no recordings, samples or audio files | MIT (as part of this project) |
| `images/banner.png` | Screenshot of the app, taken by `tools/make-banner.ps1` | MIT (as part of this project) |
| `src/ParachuteJumper/wwwroot/bmc-logo.svg` | The Buy Me a Coffee cup logo, used only to mark the link to the author's Buy Me a Coffee page | Trademark of Buy Me a Coffee; not covered by this project's MIT licence |
| Emoji in the interface (💛 and the faces on the results) | Not shipped: drawn at run time by the fonts installed on the user's device | — |

The app has no video.

## Trademarks

Microsoft, Windows, .NET, Blazor and other Microsoft product names are trademarks of the Microsoft group of companies. All other product names, logos and brands mentioned in this repository are the property of their respective owners. They are used only to identify the services and tools this project works with, and their use does not imply endorsement.
