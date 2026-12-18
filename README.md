# Sons Field Kit

A RedLoader mod for **Sons of the Forest** on Windows. The in-game menu opens with **F5** after loading a single-player world. Use **F5**, **Esc**, or **Close** to return to the game.

| Tab | Controls |
|---|---|
| Player | God mode, unlimited stamina, restore health |
| Building | Reusable logs and stones, finish blueprints within 25 m |
| World | Morning, noon, night, and a toggle that makes enemies ignore the player |

The menu sends the game's built-in commands. The status shows what it sent. Use the **Off** buttons to switch the corresponding game effects off.

## Install

1. Download the Windows ZIP from [Releases](https://github.com/Manixpcshot/sons-forest-field-kit/releases) and extract all files.
2. Close the game and run **Install-SonsFieldKit.cmd**. Confirm the detected Steam path or paste the folder containing `SonsOfTheForest.exe`.
3. If RedLoader is missing, setup downloads and checks the official 0.8.6 archive. Start the game, load **Single Player**, and press **F5**. The first launch may take longer while RedLoader generates interop files.

For manual installation, install [RedLoader 0.8.6](https://github.com/ToniMacaroni/RedLoader/releases/tag/0.8.6) and merge the ZIP's `Mods` folder into the game directory.

To remove the mod, close the game and run the following from the extracted installer folder. It removes the mod DLL and manifest and leaves RedLoader installed.

```bat
Install-SonsFieldKit.cmd -Mode Remove
```

## Build from source

Run `powershell -NoProfile -File scripts/Build.ps1` with the .NET 8 SDK. The build downloads and verifies RedLoader 0.8.6 and packages the mod and installer in `dist`. To use your own copy of the official RedLoader archive, pass `-LoaderArchive <path>`. The package contains no game assemblies.

## راهنمای فارسی

فایل ZIP ویندوز را کامل استخراج کن. بازی را ببند و **Install-SonsFieldKit.cmd** را اجرا کن. مسیر شناسایی‌شده را تأیید کن یا مسیر پوشهٔ بازی را وارد کن. اگر RedLoader نصب نباشد، نصب‌کننده آن را دانلود می‌کند. وارد **Single Player** شو و **F5** را بزن. برای بستن منو از **F5** یا **Esc** استفاده کن.

برای اینکه دشمن‌ها بازیکن را نادیده بگیرند، در تب **World** روبه‌روی **Enemies ignore player** دکمهٔ **On** را بزن. برای برگرداندن رفتار عادی، **Off** را بزن.
