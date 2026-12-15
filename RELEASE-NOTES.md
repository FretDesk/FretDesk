## Quickplay history, instrument tuning and automatic updates

Finish a song, open **Backstage → Statistics** and see what changed since your last attempt. You can also pick your next song from the tracks you haven’t full-comboed yet, tune how your instrument responds and get future QoL releases directly in Backstage.

**[Download 2.1.0 for Windows x64](https://github.com/FretDesk/FretDesk/releases/download/qol-v2.1.0/FretDesk-Backstage-QoL-2.1.0-Windows-x64.zip)** · [Player guide](https://github.com/FretDesk/FretDesk/blob/qol-v2.1.0/docs/QoL-Guide.md) · [92 controller profiles](https://github.com/FretDesk/FretDesk/blob/qol-v2.1.0/docs/CONTROLLERS.md)

### Install once to get future updates

1. Close Stage Tour and Keybinds. In Steam, right-click **Stage Tour → Manage → Browse local files**. Note the drive and folder containing `StageTour.exe`.
2. Download the **Windows x64 ZIP** above. Use **Extract All** into a fresh folder outside the game directory. Keep the files together. GitHub’s source archives omit the launcher.
3. Open the new **FretDesk Backstage QoL.exe → Choose Game Folder**, select that Steam folder and click **Install / Repair**. Check for **Installed 2.1.0**. The installer preserves your profiles, bindings and settings.
4. Use this launcher from now on. If you have a shortcut to 2.0.0 or earlier, point it to the new EXE. Earlier versions need this one manual upgrade.

**Backstage → Updates** checks for stable QoL releases on startup and notifies you by default. To let it install them, choose **Install stable QoL updates automatically**. Future updates run when the dashboard opens with a matching installation, Stage Tour and Keybinds closed, and the dashboard idle. Select **Check manually** to stop startup checks.

![Backstage update preferences showing the default notification setting](https://raw.githubusercontent.com/FretDesk/FretDesk/22160f37f21e36824bde9349fbd27c5b209b6b73/docs/qol21-updates.png)

### Compare your runs

Filter by instrument and difficulty, then use the arrows to review scores, misses, streaks and overhits. Compare personal bests on the same setup and expand the window to see up to 16 attempts. Timing shows early, perfect and late hits. An average of **+8.4 ms** means you played slightly late. Chords count once for timing.

![Statistics showing a sample Quickplay performance and recent accuracy trend](https://raw.githubusercontent.com/FretDesk/FretDesk/22160f37f21e36824bde9349fbd27c5b209b6b73/docs/qol21-statistics.png)

*Example results with simulated data.* History starts with this version and stays on your PC. Main-player Quickplay runs share one history across local profiles in the same game folder. To turn recording off, go to **Settings → Mod → Personal statistics**.

### Try these next

| Feature | How to use it |
| --- | --- |
| **Quickplay** | Tap **Find → History** to cycle through recently played songs, play count and best accuracy. Combine **Hide FCs** with your filters, then choose **Random match** to highlight an eligible song. |
| **Controller switching** | Enable **Controllers → Auto-switch** and restart the game. Saved choices take priority. Generic adapters may still need a manual selection. |
| **Guitar and drums** | Open **Settings → Mod → Instrument tuning** for whammy range and deadzone, analog tilt sensitivity, minimum drum strength and same-pad double-hit filtering. |
| **Stage and HUD** | Under **Mod → Gameplay**, dim the venue, simplify the HUD or turn on streamer mode to hide FretDesk friend codes, highway names and Nerd Statistics. Use the game’s Privacy Mode too. |
| **Online highways** | Hide remote highways on your own screen. The integrated departure fix keeps the remaining tracks connected when someone leaves mid-song. No separate hotfix is needed. |

We tested upgrades from 2.0.0, settings preservation and simulated player departures in the game. Live party feedback is welcome. [Report an issue](https://github.com/FretDesk/FretDesk/issues/new) with your version and steps to reproduce. For a disconnect, include the party size and whether you hosted. Remove account details, personal file paths and friend codes.

[Share your setup on r/RhythmGameMods](https://www.reddit.com/r/RhythmGameMods/) · [Troubleshooting](https://github.com/FretDesk/FretDesk/blob/qol-v2.1.0/docs/QoL-Guide.md#troubleshooting-and-returning-to-the-base-game) · [ZIP checksum](https://github.com/FretDesk/FretDesk/releases/download/qol-v2.1.0/SHA256SUMS.txt)

FretDesk is an unofficial Windows mod for the Steam edition of Stage Tour. This QoL build uses the built-in songs and performers. Check the rules where you play. Publisher approval and online account safety are unconfirmed.
