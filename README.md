# FretDesk Backstage QoL

**Stage Tour on Steam · Windows x64 · 1.1.26**

Test a guitar before you launch, find the song you want, and practice it again with the same band and difficulty.

[**Download Backstage QoL 1.1.26**](https://github.com/FretDesk/FretDesk/releases/tag/qol-v1.1.26) · [Illustrated player guide](docs/QoL-Guide.md) · [All 53 controller profiles](docs/CONTROLLERS.md) · [Report an issue](https://github.com/FretDesk/FretDesk/issues)

![Soundcheck stepping through five frets and two strum directions using a simulated Wii guitar](docs/qol26-soundcheck.png)

### Start with your instrument

1. Download the **Windows x64 ZIP** from the release assets and use **Extract All**. Keep the folder together. The source archives are for the repository.
2. Close Stage Tour. In Steam, right-click **Stage Tour → Manage → Browse local files**. Choose that exact folder in **FretDesk Backstage QoL.exe → Choose Game Folder**. Check the drive letter.
3. Use **Install / Repair**. Open **Controllers** for your model and connection mode. Choose **Turn on**. In **Soundcheck**, select your input and **Check in order**. Use **Keybinds** for individual edits.
4. Choose **Play** in Backstage. In the game, open **Settings → Mod** below Credits. Use **Settings section** to change pages.

If Mod is missing, [check the Steam path, BepInEx log and Windows Smart App Control](docs/QoL-Guide.md#troubleshooting-and-returning-to-the-base-game). This unofficial mod uses the built-in library. Check the rules for where you play. Publisher approval and online account safety are unconfirmed.

### What's new in 1.1.26

| Before a song | During a song | At results |
| --- | --- | --- |
| Test frets, strums, pads, MIDI and the default microphone. Adjust the highway with an animated preview. | Control six instrument levels on songs with separate tracks. Keep your preferred note colors during Octane. | Click **Play Again** beside **Ready** or press **Yellow** for another solo Quickplay run. |

![Green Ready and Yellow Play Again side by side in the solo results panel](docs/qol26-play-again.png)

### Quick shortcuts

- **Tap Find** to search by title, artist or genre. **Hold Find**, strum and release to jump between section headers.
- Use **Play in Quickplay** on the main-menu Now Playing card to highlight that song.
- Copy your code in **Friends**, **Add Friend** or **Party Settings**. Keep your own online highway centered with bandmates at the sides.
- Set note and fret colors, Octane effects, lyric display, calibration, window mode, frame cap, Tour HUD and solo auto-pause in **Settings → Mod**.

[Share your setup on r/RhythmGameMods](https://www.reddit.com/r/RhythmGameMods/) · [Get help with a reproducible bug](https://github.com/FretDesk/FretDesk/issues/new)

---

## Standalone FretDesk Keybind Editor · 1.4.6 beta

A player-made keyboard and controller binding editor for Stage Tour on Windows. Menu navigation and song controls have separate tabs.



[Download the Windows x64 beta](https://github.com/FretDesk/FretDesk/releases/download/v1.4.6-beta/FretDesk-Stage-Tour-Keybind-Editor-v1.4.6-beta-Windows-x64.zip) · [VirusTotal report for the release ZIP](https://www.virustotal.com/gui/file/98fb30e437fa025d5df59a15994c60ad42f803c57a15f3fdffbeadbeb41ddef1/detection)



![Gameplay bindings in the interactive preview](docs/gameplay-preview.png)



### Get started



Extract the whole ZIP and open FretDesk.exe. Choose **File → Open interactive preview** to try the recorder. To apply changes, quit Stage Tour, choose **File → Open installed bindings**, select your controller and tab, record and save your actions, then choose **Install changes**. **Restore Defaults** restores all controller profiles.



Supports Stage Tour Steam build **27266962**. This community beta is unsigned. Read the [player guide](docs/Player-guide.txt) for setup and restore details, or see the [source and build instructions](src/README.md) and [release checksums](src/CHECKSUMS.txt).





Share your controller setup or ask other players for help on [r/RhythmGameMods](https://www.reddit.com/r/RhythmGameMods/). To report a reproducible FretDesk bug, [open a GitHub issue](https://github.com/FretDesk/FretDesk/issues/new).
