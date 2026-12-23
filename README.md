# Parachute Jumper

![Blazor WebAssembly](https://img.shields.io/badge/Blazor-WebAssembly-lightgrey)
![.NET 10](https://img.shields.io/badge/.NET-10-lightgrey)
![Installable web app](https://img.shields.io/badge/PWA-installable-lightgrey)
[![License: MIT](https://img.shields.io/badge/license-MIT-blue)](LICENSE)
[![GitHub stars](https://img.shields.io/github/stars/kreaton/ParachuteJumper?style=flat&logo=github&color=yellow)](https://github.com/kreaton/ParachuteJumper/stargazers)

⭐ If Parachute Jumper gives you a few good landings, [star it on GitHub](https://github.com/kreaton/ParachuteJumper). It's free, made by one developer, and stars are how other people find it. I'd also be grateful if you [buy me a coffee ☕](https://www.buymeacoffee.com/phejndorf) to show your appreciation.

![Parachute Jumper: a parachutist drifting towards the landing pad, between a forest and a mountain](images/banner.png)

**Read the wind, jump out of the plane at the right spot and steer for the red.**

▶️ **Try it:** <https://kreaton.github.io/KidsGames/parachutejumper/>, one of the games in [KidsGames](https://github.com/kreaton/KidsGames)

It is a Blazor WebAssembly app (.NET 10) that runs entirely in the browser, with no server or backend. Your settings and best scores are saved in the browser.

## What's in it

- A plane with a blinking light passes over the drop zone and comes back the other way. Jump by pressing **Jump**, the plane or `Space`, before the time runs out.
- The wind blows left or right with a new strength for every jump. A large arrow in the sky shows the direction and speed, and grows with the wind. There is a windsock by the pad too.
- The parachutist goes down at a constant speed and drifts with the wind. The left and right buttons, or the arrow keys, move him in small steps, so steering corrects a jump but does not replace a good one.
- The landing pad: **red** 50 points, **yellow** 20 and **green** 10. The forest on one side and the mountain on the other give nothing.
- Sounds for the plane, the jump, the landing and each result, made in the browser as you play. The speaker button turns them off.
- A face shows how it went: bandaged off the pad, and a bigger smile for 10, 20 and 50 points.
- In Danish and English. It follows the browser's language, and a button in the menu switches. `?lang=da` or `?lang=en` in the address chooses one.
- Four levels, **Easy**, **Medium**, **Hard** and **Expert**, set the wind, the speed of the plane, the descent speed, the size of the pad and the time to jump. Move any slider to make your own.
- A series is five jumps. The best score on each level is kept.
- It fits phones upright and on their side as well as a wide screen. The fall takes the same time on all of them.

## Caveats

- It is a game, not a simulation: the wind is the same all the way down, and the parachute opens as you leave the plane.
- Very strong wind together with a slow descent is limited, so that there is always a right spot to jump from.

## Project layout

```
ParachuteJumper.slnx
src/ParachuteJumper/
  Models/            The game, the levels, and the shape of the forest and the mountain (plain C#, no Blazor)
  Components/        The still scenery, and everything that moves, as SVG
  Layout/            Page frame
  Pages/             The game page: readouts, menu, results and controls
  Language.cs        Danish and English, with each text written where it is used
  BuildInfo.cs       Version, build time and commit shown in the menu
  wwwroot/
    index.html       Host page, <base href>
    css/app.css      All styling
    js/parachute.js  Frame clock, keyboard and localStorage
    js/sounds.js     All sounds, made with Web Audio
    manifest.webmanifest
    icons/           App icons and favicon, rendered from art/icon.svg
tests/ParachuteJumper.Tests/
  Program.cs         Checks the model code without a browser
art/icon.svg         Source of the app icon
tools/
  make-icons.ps1     Renders the PNG icons from art/icon.svg
  make-banner.ps1    Plays a jump in the running app and takes the README banner (images/banner.png)
```

## Running locally

Requires the [.NET 10 SDK](https://dotnet.microsoft.com/download).

```bash
dotnet run --project src/ParachuteJumper
```

Then open http://localhost:5231.

Stop the app before building it again. A running dev server keeps the list of files it started with, and after a rebuild the page can hang while loading.

## Tests

```bash
dotnet run --project tests/ParachuteJumper.Tests
```

The test runner plays the game without a screen: on every level and several screen shapes the right spot must give red without steering. It also checks the zones, the obstacles, the size of a steering step, the time limit and the length of a series. The exit code is the number of failed checks.

## Publishing

Pushing to `main` runs the tests, builds the app and puts it in the `parachutejumper/` folder of the KidsGames GitHub Pages site (<https://kreaton.github.io/KidsGames/parachutejumper/>) with [`.github/workflows/deploy.yml`](.github/workflows/deploy.yml). It needs the repository secret `PAGES_DEPLOY_KEY`, the private half of a deploy key with write access to `kreaton/KidsGames`. The version is `1.0.<run number>`, set in [`Directory.Build.props`](Directory.Build.props).

Pages serves the app from `/KidsGames/parachutejumper/`, so the workflow rewrites `<base href="/" />` in `index.html` to match.

## Icons and banner

Both are made with Windows PowerShell and headless Edge:

```bash
powershell -File tools/make-icons.ps1
powershell -File tools/make-banner.ps1   # with the app running on localhost:5231
```

## Changelog

See [CHANGELOG.md](https://github.com/kreaton/ParachuteJumper/blob/changelog/CHANGELOG.md) for what changed in each deployed version. It is rebuilt from the commit history after every deploy (`.github/workflows/changelog.yml`).

## License & Authorship

This project is distributed under the terms of the [MIT License](LICENSE).

**AI authorship note:** Most of the source code in this repository was generated with AI coding agents (Claude Code), under my direction and review. Purely AI-generated material may not be eligible for copyright protection in some jurisdictions. To the extent any part of this project is protected by copyright, it is licensed under the MIT License, and the license's warranty and liability disclaimers apply to the project as a whole.

<!-- notices:start -->
### Independent development

ParachuteJumper is an independent, personal project developed by Per Hejndorf. It is not affiliated with, endorsed by or sponsored by Microsoft or any other rights holder. Product names and logos are trademarks of their respective owners and are used only to identify the services and tools the project works with.

### Third-party notices and asset provenance

[THIRD-PARTY-NOTICES.md](THIRD-PARTY-NOTICES.md) lists every third-party library, font and online service the project uses, with version, licence, source and whether it was modified. It also records where the icons, images, audio and video came from and how they are licensed.
<!-- notices:end -->
