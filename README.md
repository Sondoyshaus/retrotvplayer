# Retro TV Video Player

A vintage woodgrain CRT television video player built with **C# and .NET 11 (WPF)** by **Sondoyshaus Apps**.

It downsamples video playback to a retro vertical resolution and layers an exact **200-row RGB phosphor scanline overlay** over a curved glass CRT cabinet—complete with a glowing power LED, animated power-off collapse, and volume/scanline controls.

---

## Features

* **Exact 200 RGB Scanlines:** Generates a 200-row RGB phosphor mask with dark scanline gaps and an adjustable intensity slider.
* **200-Line Retro Picture:** Downsamples frames to 320×200 with nearest-neighbor scaling and subtle analog blur.
* **Realistic CRT Cabinet:** Walnut woodgrain frame, recessed inner tube shadow, convex glass reflection, speaker grille, and LED power indicator.
* **Animated Power Toggle:** Collapses the picture vertically on power-off without squashing the scanline grid.
* **Local Video Playback:** Supports common Windows video formats (`.mp4`, `.wmv`, `.avi`, `.mkv`, `.mov`) with Play, Pause, and Volume controls.

---

## Requirements

* **To run the packaged installer / standalone folder:** Windows 8.1/10/11 (x64). No separate .NET runtime required for the self-contained build.
* **To build from source:** [.NET SDK 11](https://dotnet.microsoft.com/) on Windows.

---

## Download & Installation

1. Go to the **Releases** page on this repository.
2. Download `RetroTV_Setup.exe` (or the zipped `publish-out` folder).
3. Run the installer and launch **Retro TV Video Player** from the Start Menu or Desktop shortcut.

---

## Building from Source

```bash
git clone [https://github.com/Sondoyshaus/retrotvplayer.git](https://github.com/Sondoyshaus/retrotvplayer.git)
cd retrotvplayer
dotnet run
