# FretDesk Backstage QoL 1.1.26

A Windows x64 companion for the Steam edition of Stage Tour. Use the official song library and performers with searchable Quickplay, clearer notes, lyrics, mix controls, and keyboard or controller profiles.

[Download 1.1.26 for Windows x64](https://github.com/FretDesk/FretDesk/releases/tag/qol-v1.1.26) · [Controller compatibility](CONTROLLERS.md) · [Report a bug](https://github.com/FretDesk/FretDesk/issues) · [Community help](https://www.reddit.com/r/RhythmGameMods/)

This unofficial edition uses the built-in catalog. It contains no custom songs, character packs or private server. Check the rules for where you play. Publisher approval and online account safety are unconfirmed.

## Install or update

1. Install Stage Tour through Steam, launch it once, then close the game. Keep Steam signed in.
2. Download `FretDesk-Backstage-QoL-1.1.26-Windows-x64.zip`. In File Explorer, right-click the ZIP and choose **Extract All**. Use a new folder outside the game directory, such as `Documents\FretDesk QoL`. Keep the launcher, `mod` folder, and `StockBindings.json` together.
3. In Steam, right-click **Stage Tour → Manage → Browse local files**. Copy the full folder path from File Explorer. Open **FretDesk Backstage QoL.exe**, choose **Choose Game Folder**, and select that exact folder, including the drive letter. This matters if the game has moved or you have multiple Steam libraries.
4. Choose **Install / Repair**. When the dashboard shows **Installed 1.1.26.1**, choose **Play**. The first modded launch can take longer while the loader prepares its files.
5. Open **Settings → Mod** in Stage Tour. Use **Settings section** to switch between Gameplay, Note highway, Audio, Display, Controls, Tour, and Highway view. The Mod tab appears below Credits.

For updates, extract the new ZIP into a fresh folder and run **Install / Repair** from that launcher. Repair preserves existing QoL settings and saved profiles. You can move the extracted dashboard to your preferred monitor before choosing **Play**.

![The launcher's Soundcheck entry](qol26-main-menu.png)

## From the dashboard to your first song

**Play** starts this edition on your chosen monitor. **Install / Repair** verifies the included files. **Choose Game Folder** selects your Steam installation. **Controllers** sets up the hardware, **Soundcheck** tests its inputs and **Keybinds** changes individual actions. **Quit** closes Backstage.

### Identify and test an instrument

1. Plug in your instrument or its paired receiver. Open **Soundcheck** before launching the game. It can run even before installation. Check **Input** and the suggested **Test layout**. A shared adapter may identify itself as a keyboard, joystick or Xbox pad. Choose the matching output mode if the automatic choice is wrong.
2. Play freely to see lane lights, hits and the last input. Try both strum directions, each fret or pad, and a chord. For a systematic check, select **Check in order**, press the requested control alone, then release. **Skip** is for a control your kit lacks. **Reset** clears the run.
3. A different lane or multiple lit lanes from one press are clues. Check the layout, saved bindings and any translation software. Two Windows device names can refer to one physical controller. Verify whether one press really produces two game actions before changing anything.
4. If disconnected, reconnect and choose **Rescan**. Use **Label inputs** for unidentified Windows joystick buttons. Labels last only for this test. Use **Controllers** or **Keybinds** to change gameplay. Rescan after changes.
5. For electronic drums, select the correct MIDI port and check each pad. Close other programs holding that port. Leave Soundcheck before playing to free it. **Microphone** shows the Windows default input level when selected. It saves no audio.

Soundcheck tests what Windows reports. Confirm Join, strumming and an actual note in Quickplay to check the entire connection.

![Soundcheck tests a simulated Wii guitar one fret at a time](qol26-soundcheck.png)

### Change several bindings in one pass

1. Start from **Backstage → Keybinds**. Choose the profile matching the active controller. Use **Menu** for joining, navigation and Find. Use **Gameplay** and the correct song mode for notes, strums and Octane. Search for an action such as `green`.
2. Choose **Edit**, press and release the control, and check the detected name. If Windows supplies only a number, use **Pick a button from a list → Button name**. Choose **Rebind** to retry or **Save** to keep that row.
3. Repeat for other rows. Click **Save to Stage Tour** once, then reopen the editor to verify your changes. **Solo frets** maps the small second set on supported guitars. Leave it off for ordinary five-fret edits.
4. In the game use **Settings → Mod → Controls**. Turn on **Use FretDesk keybinds**, choose **Controller Profile** and **Controls**, or choose **Open Full Keybind Editor**. A saved edit takes priority for that action. Turn the keybind switch off to return to the underlying controller profile.

**Changes since 1.1.23** include saving an explicitly recorded default fret, keeping earlier edits while recording another row, keeping solo frets independent and preserving an active hardware profile, alternate MIDI triggers and unrelated bindings through keybind changes. Close and reopen the editor after changing game folders.

### Search, jump and play

- **Main menu** shows the current song, artist and available art. Click **Play in Quickplay** or use your mapped **Menu Select** action. The song is highlighted so you can choose your part before starting.
- **Tap Find** in Quickplay. Choose **Search In** and **Find Songs**. Search All, Title, Artist or Genre. Try `artist:"Metallica"` for an exact artist, `title:sea` for a partial title or `genre:metal`. Strum through every match. The Find label and count show the active search. **Clear Search** removes the text. Clear any remaining native filters separately.
- **Hold Find** for about half a second. Strum up or down to browse section headers, then release Find to jump. Use **Back** while holding Find to cancel. Switching the sort changes the sections.
- **Online** shows **Your friend code** under Friends, Add Friend and Party Settings while signed in. Click **Copy** to share it privately. Wait for the code if the account is still loading. Hide it in public screenshots.

## Settings → Mod

Use **Settings section** at the top. Turn off an override to return to game behavior without losing your preferred values.

| Section | What to change |
| --- | --- |
| Gameplay | Enable lyrics with chart colors when nobody sings. Set focus-loss and controller-disconnect pause for solo play. FretDesk skips automatic pauses online and during matchmaking. Toggle the centered online highway and Play Again. |
| Note highway | Turn on **Use FretDesk note visuals**. Choose Stage Tour, Colorblind, Neon or Custom lane and fret colors. Enable distinct HOPO caps, tap diamonds and drum markings. Toggle **SFX Phrase Notes**, **Keep lane colors during Octane** and **SFX Octane** independently. The scrolling Octane effect follows the selected highway color. New installations start with Orange. |
| Highway view | Enable **Customize highway**. Set width from 70–115%, length from 70–120%, camera angle from −6° to +5° and board opacity from 0–100%. The animated five-lane sample previews the geometry and palette. The actual stage and instrument can differ. The hit line stays fixed and notes remain visible when the board fades. |
| Audio | Turn on **Use FretDesk audio mix**. Set Gameplay Sounds, Drum Hit Sounds, Menu Sounds, Notification Sounds and Crowd & Ambience. Toggle Mute Track On Miss and Whammy Pitch Bend. Scroll down for lead guitar, bass, rhythm guitar, keys, drums and vocals. |
| Display | Choose window mode, resolution and frame-rate cap. **Nerd Statistics** shows FPS and frame time in the upper right, plus service ping when available in an online room. |
| Controls | Change bindings, toggle tilt activation for Octane and adjust per-controller offsets. Use **Override controller calibration** to change a recognized device’s offset in 5 ms steps. |
| Tour | Change Tour HUD icon size and opacity. |

![Highway view with four adjustable controls and a five-lane sample](qol26-highway-view.png)

![The mixer includes six instrument sliders](qol26-audio-mixer.png)

**Mixing tip.** Start with the instrument at 100% and lower the other parts to hear it more clearly. A slider only changes audio delivered as a separate track. A part combined with the backing mix stays audible. The sliders preserve the game's miss fades.

### Replay a song

Finish a single solo Quickplay song. On your profile, click **Play Again** beside **Ready** or press the **Yellow** action (default keyboard **3**) before you ready up. You keep the song, band, difficulty, modifiers and speed. **Scroll** stays below the buttons.

**Play Again on solo results** is on by default under **Gameplay**. The button stays out of setlists, Tour, multiplayer and matchmaking.

![The results controls with Ready and Play Again side by side](qol26-play-again.png)

*These captures show the launcher and game UI in isolated tests. Instrument examples use simulated input.*

## Controller profiles

[All 53 profiles with connection steps, maps and limits](CONTROLLERS.md) · [Hardware notes and references](controller-references.md)

The catalog has 24 guitar profiles, 11 drum profiles, 11 direct MIDI drum profiles and 7 arcade or gamepad presets. Some models use different profiles for different outputs. The input checks use simulated hardware and game layouts. Physical compatibility varies by adapter, firmware and driver.

In Backstage, open **Controllers**, expand the instrument category, select your model and read **Connection**. Choose **Turn on** and start Stage Tour. A profile takes effect the next time the game starts. To remove it, return to the same row and choose **Turn off**. Use **Keybinds** for individual edits.

Match the platform printed on the instrument and the receiver or output mode connected to Windows. For example, the Xbox One RB4 Stratocaster uses the Xbox Wireless Adapter for Windows, while the PS4 Stratocaster pairs over Bluetooth. An Xbox 360 wireless guitar needs its Xbox 360 receiver. For a programmed adapter, choose the output it actually presents. The profile panel lists the supported inputs and scope for each setup. Windows can expose multiple arcade sticks as the same XInput device type, or keyboard-mode controllers as one keyboard. In those cases enabling a different preset replaces the previous one for that input type. Direct USB MIDI presets identify the module by its endpoint name.

For Guitar Hero five-lane drum kits, use the standard drum chart. Both the green pad and orange cymbal play green. Choose the Xbox 360 receiver, PlayStation receiver or Santroller output that matches your kit. For electronic drums, the direct USB MIDI profiles use the factory note map and need the module name in the MIDI endpoint. An external MIDI Pro-Adapter has its own console-specific connection instructions under **Drums**.

Hardware references include [RedOctane’s compatibility list](https://stagetour.com/pages/hardware-compatibility), the [CRKD Les Paul guide](https://crkd.gg/pages/crkd-x-gibson), and [Roland’s TD-17 MIDI note map](https://support.roland.com/hc/en-us/articles/39437297510683-TD-17KV2-Default-MIDI-Note-Map).

### GH5 Wii guitar with a raphnet WUSBMote v2.2

1. Connect the Wii Guitar Hero 5 guitar to the adapter. In Steam open **Stage Tour → Properties → Controller** and choose **Disable Steam Input** for this game.
2. With Stage Tour closed, open the 1.1.26 dashboard, choose **Install / Repair**, and open **Controllers → Guitars → Guitar Hero five-fret • Wii / raphnet** and choose **Turn on**. Choose **Play**. This setting is specific to this game installation.
3. Press **+** on the guitar to join. Try both strum directions in the menu, then play a short Quickplay passage with single notes and a chord. The profile maps the five fret buttons, both strums, + to Start, and − to Select. Leave the solo-fret option alone for this setup.
4. For individual changes, open **Keybinds**, select the five-fret guitar profile, edit a row, and click **Save**. Repeat for the other rows, then click **Save to Stage Tour** once. Close and reopen Keybinds after changing the game folder.

The native profile targets the one-player adapter with vendor **289B** and product **0080**. The game log records “Registered GH5 Wii guitar” when the adapter matches. If it never appears, include the adapter model, the Steam Input setting and the GH5 lines from the current log in your report. The input paths were tested inside Stage Tour with simulated hardware. A player confirmed the GH5 guitar works. Whammy depends on the adapter descriptor. The touch strip is unmapped. Switch the dashboard profile **Off** and restart the game before using a Classic Controller through the same adapter.

### Online highways

**Center my online highway** is on by default under **Mod → Gameplay**. In a joined online room with one local instrumentalist on your PC, your highway and HUD use solo size at screen center. Other instrument highways appear smaller at the sides. The layout applies on your own screen whether you host or join. If a remote instrumentalist leaves mid-song, their highway clears while the remaining players keep playing on their existing highways. This also applies to the standard split layout.


## Troubleshooting and returning to the base game

If Keybinds says **Button detected** and asks for its name, pick the physical control under **Pick a button from a list → Button name**. When it says **Binding detected**, click **Save** in the dialog. Check that the main editor shows an edited action before choosing **Save to Stage Tour**. If you changed the game folder in Backstage, close the old editor and open **Keybinds** from the corrected dashboard.

- **Missing or mismatched release file.** Extract a fresh copy of the entire ZIP into a new folder and rerun **Install / Repair**. Use the launcher that came with that ZIP.
- **Different winhttp.dll loader.** The installer stops before copying files. Keep the existing loader and use its mod manager to return the game to its original loader setup before retrying.
- **The Mod tab is missing.** The **Installed** badge checks the plugin and loader files on disk. It cannot confirm a successful launch. Steam can launch a different copy. Match the full path to **Browse local files**, close the game, run **Install / Repair** in that folder, then use **Play** in Backstage. BepInEx is included. Check the timestamp on `FretDeskStock\BepInEx\LogOutput.log` in that same folder after this launch.
- **Windows Smart App Control.** Open **Windows Security → App & browser control → Smart App Control settings** to check On, Evaluation or Off. If the log says an Application Control policy blocked `Il2Cppmscorlib.dll` (`0x800711C7`), Windows prevented BepInEx from loading plugins. Smart App Control has no per-app exception. Turning it off changes protection for the whole PC. Leave protection enabled on managed devices and contact the administrator. Open **Event Viewer → Applications and Services Logs → Microsoft → Windows → CodeIntegrity → Operational**. Look for event **3077** at the same time and the same file. A block can also come from another Windows policy. Reinstalling the same ZIP will not resolve a policy block. Keep protection enabled and include the error in your report. [Microsoft’s Smart App Control FAQ](https://support.microsoft.com/en-us/windows/smart-app-control-frequently-asked-questions-285ea03d-fa88-4d56-882e-6698afdb7003)
- **No new log.** Recheck Steam’s path against Backstage. Inspect the game folder for `winhttp.dll`, `dotnet\coreclr.dll` and `FretDeskStock\BepInEx\core\BepInEx.Unity.IL2CPP.dll`. Review Windows Security protection history if a file went missing. Avoid replacement DLLs from download sites. A console window alone does not tell you whether the plugin loaded.
- **No input or double strums.** Check the selected mode and receiver in Soundcheck, then press one fret. If the device appears twice, close extra remappers and retest. For direct instrument profiles try Steam → Stage Tour → Properties → Controller → Disable Steam Input for this game. Restore the prior setting if your adapter needs translation. Check **Menu** and **Gameplay** separately.
- **Run a session without the QoL loader.** A fresh QoL-only installation leaves the loader disabled for normal Steam launches. If you already use another loader configuration, you can set Steam’s Stage Tour **Properties → General → Launch Options** to `--doorstop-enabled false` for a base-game session. Restore your previous launch options before using a mod launcher again.
- **Back up preferences.** With the game and editor closed, copy `FretDeskStock\BepInEx\config` and `FretDeskStock\BepInEx\FretDeskStock\FretDesk`. These folders hold QoL settings and editor profiles. Other editions can share the root loader and runtime files.

To report a problem, include the QoL version, game build, controller model, connection mode, Steam Input setting, exact steps, what happened and a short log excerpt. Remove usernames, local paths, account IDs and friend codes. Never attach game files or songs.

Tested on Windows x64 with Stage Tour Steam build **27266962**. This is a player-made mod. Component notices are in the `licenses` folder.
