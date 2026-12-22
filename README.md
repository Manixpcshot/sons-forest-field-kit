# Sons Field Kit

A single-player mod for **Sons of the Forest** on Windows. It works with BepInEx 6 IL2CPP or RedLoader. Open the in-game menu with **F5** after loading a single-player world. Use **F5**, **Esc**, or **Close** to return to the game.

| Tab | Controls |
|---|---|
| Quick | Apply Explore, Build, or Photo settings and see how many effects are active |
| Player | God mode, unlimited stamina, fast running, super jump, cave light, and individual or combined survival refills |
| Building | Reusable logs and stones, instant book blueprints, and nearby blueprint completion within 1–100 m on RedLoader |
| World | Four time presets, custom hour, frozen clock, day and night speed, seasons, and enemies ignoring the player |
| Items | 38 items with search by name or ID, category filters, favorites for the current game launch, and manual ID entry. Add 1 to 50 per request. |
| Kits | First aid, camp setup, cave supplies, diving, solar lighting, and ammo |
| Photo | Free camera, game HUD visibility, cave light, and simulation speed presets |
| Waypoints | Four outdoor mark-and-return slots for the current single-player world |

The menu reports which actions it sent to the game. Press **F6** in a single-player world, including when the panel is closed, to reset active effects set by the menu. **Turn effects off** does the same from the panel. Items and kits are added subject to the game's inventory limits. Items, time and season changes, and completed buildings are applied to the world.

In **Waypoints**, mark a location while above ground. **Return** moves you back to that mark and closes the panel. Waypoints are cleared when you leave the single-player world.

## Install

1. Download the Windows ZIP from [Releases](https://github.com/Manixpcshot/sons-forest-field-kit/releases) and extract all files.
2. Close the game and run **Install-SonsFieldKit.cmd**. Confirm the detected Steam path or paste the folder containing `SonsOfTheForest.exe`.
3. If a compatible loader is installed, setup updates only the mod for that loader. For a fresh install it downloads and verifies **BepInExPack IL2CPP 6.0.788**. Start the game yourself, load **Single Player**, and press **F5**. The first modded launch may take longer while the loader generates interop files.

Choose only one loader per game folder. To install manually, copy the ZIP's `Mods` directory for [RedLoader 0.8.6](https://github.com/ToniMacaroni/RedLoader/releases/tag/0.8.6), or copy `BepInEx/plugins/SonsFieldKit.BepInEx.dll` into `BepInEx/plugins` for [BepInExPack IL2CPP](https://thunderstore.io/c/sons-of-the-forest/p/BepInEx/BepInExPack_IL2CPP/).

If the menu opens but the console actions have no effect, close the menu and type `cheatstick` in the single-player world, then try the action again. If RedLoader remains blocked at startup, use BepInEx in a game folder with RedLoader removed.

To remove the mod, close the game and run the following from the extracted installer folder. It removes the mod files and leaves installed loaders in place.

```bat
Install-SonsFieldKit.cmd -Mode Remove
```

## Build from source

Run `pwsh -NoProfile -File scripts/Build.ps1` with the .NET 8 SDK. The build downloads and verifies both loader SDKs, then packages the two plugins and installer in `dist`. To supply local copies of the archives, use `-LoaderArchive <path>` for RedLoader and `-BepInExArchive <path>` for BepInEx. The installer package contains no game assemblies.

## راهنمای فارسی

فایل ZIP ویندوز را کامل استخراج کن. بازی را ببند و **Install-SonsFieldKit.cmd** را اجرا کن. مسیر شناسایی‌شده را تأیید کن یا مسیر پوشهٔ بازی را وارد کن. برای نصب تازه، نصب‌کننده BepInEx را دانلود می‌کند. اگر RedLoader یا BepInEx سازگار نصب باشد، مود به‌روز می‌شود و لودر حفظ می‌شود. بازی را خودت باز کن، وارد **Single Player** شو و **F5** را بزن. برای بستن منو از **F5** یا **Esc** استفاده کن.

تب **Quick** سه حالت آمادهٔ اکتشاف، ساخت و عکاسی دارد. **F6** حتی وقتی منو بسته است، اثرهای فعال‌شده از طریق مود را به حالت پیش‌فرض برمی‌گرداند. در تب **Items** می‌توانی آیتم‌ها را ستاره‌دار کنی و تا بستن بازی در فهرست **Favorites** ببینی.
