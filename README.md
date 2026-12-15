# FretDesk Backstage QoL 2.1.6

**Set up your instrument, find a song and tune your highway in Stage Tour on Windows.** Backstage works with the Steam game’s built-in catalog and performers.

**[Download 2.1.6 for Windows x64](https://github.com/FretDesk/FretDesk/releases/download/qol-v2.1.6/FretDesk-Backstage-QoL-2.1.6-Windows-x64.zip)** · [Release notes and checksum](https://github.com/FretDesk/FretDesk/releases/tag/qol-v2.1.6) · [Illustrated guide](docs/QoL-Guide.md) · [All 92 profiles](docs/CONTROLLERS.md) · [Get help](https://github.com/FretDesk/FretDesk/issues)

**Which FretDesk do I need?** Use this QoL mod for the built-in song catalog and in-game options. For a controller mapper that runs outside the game, see [FretDesk Standalone](https://github.com/FretDesk/Standalone). For custom song libraries and private parties, see [Backstage Unchained](https://github.com/FretDesk/Unchained).

## Quickplay in 2.1.6

1. Tap **Find**. Open **Search...** beside **Find Songs**, enter a title, artist or genre, then choose **Done**. You can adjust **Sort By** and other filters before the song list refreshes.
2. Press **Find** again, press **Select**, or choose **Confirm** at the top to apply your changes. On the main Find panel, **red Back** clears the filters and returns to the full list.
3. On the song list, press **Select** for **Options**. **Random in Section** picks from the highlighted group. **Random** picks from all matching songs. Press green **Submit** to choose the highlighted song or keep browsing.

Hold **Find** and strum to browse section headers. Release **Find** to jump to the highlighted section.

## More from 2.1

**See where your last run improved.** Finish a Quickplay song, then open **Backstage → Statistics**. Pick a song and use the arrows to compare attempts on the same setup. See hit rate, misses, streaks, overhits and early, perfect and late hits. Positive timing means late, negative means early.

![Statistics showing a history of 16 attempts and timing results for a sample song](docs/qol21-statistics.png)

*Example data. Recorded history starts with your first run on 2.1 or later and stays on this PC.*

| Try this | Where to find it |
| --- | --- |
| Sort by best accuracy or hide songs with a full combo | **Quickplay → Find** |
| Switch profiles for recognized instruments | **Controllers → Auto-switch** |
| Adjust whammy travel, analog tilt, drum strength and double hits | **Settings → Mod → Instrument tuning** |
| Dim the venue, simplify your HUD, mask names or hide remote highways on your screen | **Settings → Mod → Gameplay** |
| Get notified or install new stable versions automatically | **[Backstage → Updates](docs/QoL-Guide.md#automatic-updates)** |

**Online play** includes the highway departure fix. When a remote instrumentalist leaves mid-song, the remaining players should keep their lanes. The fix is built in. No extra DLL is needed.

## Install or update

**Updating an earlier 2.1 build?** Close Stage Tour and Keybinds, then choose **Backstage → Updates → Check now → Update to 2.1.6**. If your launcher has no Updates button, install the Windows ZIP once using the steps below.

1. Run Stage Tour through Steam once, then close it. In Steam, right-click **Stage Tour → Manage → Browse local files**. Keep that folder open.
2. Download the **Windows x64 ZIP** above. Choose **Extract All** into a new folder outside the game. Keep the extracted files together. GitHub’s automatic source archives do not contain the launcher.
3. Open **FretDesk Backstage QoL.exe → Choose Game Folder**. Match the folder containing `StageTour.exe`, **including the drive letter**. Choose **Install / Repair**. Updating this way preserves your QoL settings and profiles.
4. Set up your instrument below or go straight to **Play Stage Tour**. The button reads **Launching…** during startup. The first launch can take longer. Look for **Settings → Mod** below Credits and check for **2.1.6**.

**For automatic installs**, open **Updates → Install stable QoL updates automatically**. By default Backstage checks GitHub when you open it and alerts you. Automatic installation runs on a future startup with the current version installed, Backstage idle, and Stage Tour and Keybinds closed. Choose **Check manually** to stop startup checks.

Press **F1** in Backstage to open the 25-topic Guide. Use **Ctrl+F** to search it. Move Backstage to the monitor you want to play on before launching.

## Get your controller playing

| Find your connection | Check each input |
| --- | --- |
| [![Controller profiles filtered to a Wii guitar adapter](docs/qol20-controllers.png)](docs/QoL-Guide.md#browse-controllers) | [![Example USB guitar with all nine controls detected](docs/qol20-soundcheck.png)](docs/QoL-Guide.md#map-a-usb-guitar-in-soundcheck) |
| In **Controllers**, search by model, adapter or USB ID. Read the connection instructions and choose **Turn on**. | Open **Soundcheck**, select the input and use **Check in order**. Test a chord and both strums, or each pad and kick. |

**Can’t find your USB controller?**

1. Close Stage Tour. Open **Controllers → Add custom controller**, select the device and check its USB ID. Use **View profile** if a matching preset is available.
2. Choose **Guitar**, **Drums**, **Arcade 4** or **Arcade 5**, then **Start setup**. Press and release each requested control. A guitar needs five frets, both strums, Start and Select.
3. Choose **Save USB layout**, confirm the ID and restart Stage Tour from Backstage. Check Join and a solo song. **Learn guitar buttons** only labels a test. Use **Map USB guitar for play** to save a playable layout.
4. Under **Saved USB layouts**, **Export** a `.fretprofile` for someone with the same adapter and mode. Before importing, back up your old layout and review the assignments. One layout applies to every device with that USB ID.

See [the illustrated USB walkthrough](docs/QoL-Guide.md#add-a-custom-controller) for supported signals and [the compatibility list](docs/CONTROLLERS.md) for 51 guitar, 12 drum, 16 arcade or gamepad and 13 MIDI drum profiles. Hardware and firmware vary. The 18 additional PS2 converter layouts are experimental.

### Change several keybinds at once

Open **Keybinds**, pick your profile and select **Menu** or **Gameplay**. Choose **Edit**, press a button and click **Save** for each row. When you’re done, click **Save to Stage Tour** once. In the game, check **Settings → Mod → Controls → Use FretDesk keybinds**.

**Link Menu and Gameplay** starts off. Turn it on to edit paired primary controls marked ↔ together. **Copy Menu to Gameplay** lets you review and copy existing pairs. Extra buttons stay independent. Enable **Solo frets** only for the small second set on supported guitars.

[![Keybinds editor showing the Menu and Gameplay tabs, linked controls and colored fret actions](docs/qol20-keybinds.png)](docs/QoL-Guide.md#set-menu-and-gameplay-together)

## Play your first song

- **Now Playing** shows the main-menu song, artist and available art. Choose **Play in Quickplay** or press **Menu Select** to highlight it.
- **Tap Find** to search by title, artist or genre. Try `artist:"Metallica"` or `genre:metal`. Choose **Done**, then tap **Find** again to see the matches. Press **red Back** on the main Find panel to clear your filters.
- **Hold Find and strum** to browse section headers. Release Find to jump, or press Back to cancel.
- **Press Yellow** beside Ready after a single solo Quickplay song to play it again with the same difficulty, modifiers and speed. The default keyboard shortcut is **3**. Multiplayer keeps its regular results controls.
- **Playing online?** Copy your friend code from **Friends**, **Add Friend** or **Party Settings**. With one local instrumentalist, your highway and HUD stay centered at solo size and bandmates use the sides.

## Inside Settings → Mod

| Choose a category | Preview your highway |
| --- | --- |
| ![Earlier category layout in Backstage QoL 2.0](docs/qol20-mod.png) | ![Highway view with an animated five-lane preview](docs/qol20-highway.png) |

| Category | What you can change |
| --- | --- |
| **Gameplay** | Scrolling colored lyrics without a singer, solo auto-pause on focus loss or disconnect, centered online highways and solo Play Again. |
| **Personal statistics** | Save Quickplay history and review your latest timing and overall hit rate. |
| **Instrument tuning** | Set whammy range and deadzone, analog tilt sensitivity and four-lane drum hit filtering. |
| **Note highway** | Stage Tour, Colorblind, Neon or custom lane and fret colors. Distinct HOPO, tap and drum markings. Toggle blue phrase effects, keep lane colors during Octane and match the scrolling flames to your highway color. Fresh installs start with orange. |
| **Highway view** | Preview width, length, angle and opacity while adjusting them. |
| **Audio** | Mix gameplay, drum hits, menus, notifications and crowd ambience. Set miss muting and whammy bend. Scroll down to mix lead, bass, rhythm guitar, keys, drums and vocals where separate tracks exist. |
| **Display** | Set window mode, resolution and FPS cap. Nerd Statistics shows FPS, frame time and online service ping when available. |
| **Controls** | Adjust bindings, tilt activation and per-device calibration. |
| **Tour** | Set HUD icon size and opacity. |

Choose **Back to categories** at the top of a submenu. Turn an override off to restore the game’s behavior while keeping your preferred settings.

## Need help?

**Missing Mod menu?** The BepInEx console stays hidden by default. Check Steam’s actual game folder and look for a fresh `FretDeskStock\BepInEx\LogOutput.log` there. If Windows reports an Application Control block such as `0x800711C7`, keep protection enabled and follow the [troubleshooting guide](docs/QoL-Guide.md#troubleshooting-and-returning-to-the-base-game).

[Report a bug](https://github.com/FretDesk/FretDesk/issues/new) with your game build, connection mode, controller and steps to reproduce. Remove personal paths, account information and friend codes. Share setups or ask other players on [r/RhythmGameMods](https://www.reddit.com/r/RhythmGameMods/).

FretDesk is an unofficial community mod for Windows x64. The highway checks used simulated players on Steam build **27382270**. Check the rules where you play. Publisher approval and online account safety are unconfirmed. QoL includes no custom songs, custom characters or private servers.

---

## Legacy FretDesk Keybind Editor · 1.4.6 beta

A player-made keyboard and controller binding editor for Stage Tour on Windows. Menu navigation and song controls have separate tabs.

[Download the Windows x64 beta](https://github.com/FretDesk/FretDesk/releases/download/v1.4.6-beta/FretDesk-Stage-Tour-Keybind-Editor-v1.4.6-beta-Windows-x64.zip) · [VirusTotal report for the release ZIP](https://www.virustotal.com/gui/file/98fb30e437fa025d5df59a15994c60ad42f803c57a15f3fdffbeadbeb41ddef1/detection)

![Gameplay bindings in the interactive preview](docs/gameplay-preview.png)

### Get started

Extract the whole ZIP and open FretDesk.exe. Choose **File → Open interactive preview** to try the recorder. To apply changes, quit Stage Tour, choose **File → Open installed bindings**, select your controller and tab, record and save your actions, then choose **Install changes**. **Restore Defaults** restores all controller profiles.

Supports Stage Tour Steam build **27266962**. This community beta is unsigned. Read the [player guide](docs/Player-guide.txt) for setup and restore details, or see the [source and build instructions](src/README.md) and [release checksums](src/CHECKSUMS.txt).

Share your controller setup or ask other players for help on [r/RhythmGameMods](https://www.reddit.com/r/RhythmGameMods/). To report a reproducible FretDesk bug, [open a GitHub issue](https://github.com/FretDesk/FretDesk/issues/new).
