# Sons Field Kit

A single-player mod for **Sons of the Forest** on Windows. It works with BepInEx 6 IL2CPP or RedLoader. Open the in-game menu with **F5** after loading a single-player world. Use **F5**, **Esc**, or **Close** to return to the game.

| Tab | Controls |
|---|---|
| Player | God mode, unlimited stamina, fast running, cave light, and health, hunger and thirst refills |
| Building | Reusable logs and stones, plus nearby blueprint completion with RedLoader |
| World | Morning, noon, night, seasons, and a toggle that makes enemies ignore the player |
| Items | Choose a preset or enter an item ID and a quantity from 1 to 50. The game's inventory limits apply. |

The menu reports which actions it sent to the game. Use **Turn effects off** to turn off all seven persistent toggles in the menu. Items already added, time and season changes, and completed buildings are applied to the world.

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

در تب **Items** شناسه و تعداد را وارد کن یا یکی از آیتم‌های آماده را انتخاب کن. دکمهٔ **Turn effects off** گزینه‌های دائمی مثل نور غار، دویدن سریع و God Mode را خاموش می‌کند.
