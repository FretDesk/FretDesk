# FretDesk Backstage QoL 2.1.2 · Player guide

**[Download for Windows x64](https://github.com/FretDesk/FretDesk/releases/download/qol-v2.1.2/FretDesk-Backstage-QoL-2.1.2-Windows-x64.zip)** · [Release notes](https://github.com/FretDesk/FretDesk/releases/tag/qol-v2.1.2) · [All controller profiles](CONTROLLERS.md) · [Back to FretDesk](../README.md)

| I want to… | Start here |
| --- | --- |
| Get into the game | [Install or update](#install-or-update) · [Dashboard](#from-the-dashboard-to-your-first-song) |
| Stay up to date | [Automatic updates](#automatic-updates) |
| Track my results | [Personal statistics](#personal-statistics) · [Quickplay history](#quickplay-history) |
| Tune my instrument | [Auto-switch and tuning](#instrument-tuning) |
| Connect an instrument | [Find a profile](#browse-controllers) · [Test inputs](#identify-and-test-an-instrument) · [Controller notes](#controller-profiles) |
| Use an unlisted USB adapter | [Map and share layouts](#add-a-custom-controller) · [Guitar walkthrough](#map-a-usb-guitar-in-soundcheck) |
| Change my buttons | [Link Menu and Gameplay](#set-menu-and-gameplay-together) · [Save several edits](#change-several-bindings-in-one-pass) |
| Play | [Find a song, jump sections and find friend codes](#search-jump-and-play) · [Play Again](#replay-a-song) · [Online highways](#online-highways) |
| Change the look or sound | [Settings → Mod](#in-game-settings) · [Highway and audio previews](#highway-and-audio-previews) |
| Fix a problem | [Troubleshooting and returning to the base game](#troubleshooting-and-returning-to-the-base-game) · [Report a bug](https://github.com/FretDesk/FretDesk/issues) |

This unofficial Windows x64 edition works with Stage Tour’s built-in catalog and performers. Check the rules where you play. Publisher approval and online account safety are unconfirmed.

## Install or update

If you use 2.1.0 or 2.1.1, close Stage Tour and Keybinds and choose **Backstage → Updates → Check now → Update**. Upgrading from a launcher without **Updates** takes one manual install. Use the new 2.1.2 dashboard after installation. The older launcher cannot check for new versions.

1. Install Stage Tour through Steam, launch it once, then close the game. Keep Steam signed in.
2. In File Explorer, right-click `FretDesk-Backstage-QoL-2.1.2-Windows-x64.zip` and choose **Extract All**. Use a new folder outside the game directory, such as `Documents\FretDesk QoL`. Keep the launcher, `mod` folder, and `StockBindings.json` together.
3. In Steam, right-click **Stage Tour → Manage → Browse local files**. Copy the full folder path from File Explorer. Open **FretDesk Backstage QoL.exe**, choose **Choose Game Folder**, and select that exact folder, including the drive letter. This matters if the game has moved or you have multiple Steam libraries.
4. Choose **Install / Repair**. When the dashboard shows **Installed 2.1.2**, set up your controller below before choosing **Play Stage Tour**. The first modded launch can take longer while the loader prepares its files.
5. Choose **Play Stage Tour** once. **Launching…** means Backstage is waiting for the game to start. In Stage Tour, open **Settings → Mod** below Credits. Check for **FretDesk Backstage QoL 2.1.2**, then select a category. The BepInEx console stays hidden.

For updates, extract the new ZIP into a fresh folder and run **Install / Repair** from that launcher. Repair preserves existing QoL settings and saved profiles. You can move the extracted dashboard to your preferred monitor before choosing **Play Stage Tour**.

![Game folder selection in the earlier Backstage dashboard](qol20-dashboard.png)

## Automatic updates

Open **Backstage → Updates**. The default is **Notify me when a new version is available**. Backstage checks stable FretDesk QoL releases on GitHub at startup. The **Updates** button shows the new version when one is ready.

![Update preferences with notifications selected](qol21-updates.png)

- **Install stable QoL updates automatically** lets Backstage install a newer stable build on a future startup. Keep Stage Tour and Keybinds closed. The installed mod should match the dashboard you start. If the versions differ, first open the matching kit.
- **Check manually** stops startup checks. Use **Check now**, then **Update** when you’re ready. If an update pauses, close the game and editor, then reopen Backstage or select **Update**.

Backstage checks both GitHub asset hashes, the ZIP checksum and the launcher and plugin versions. It keeps your previous kit and saves new ones under `%LocalAppData%\FretDesk\QoL-updates`. Settings, local history and profiles carry over. If you need to roll back, choose **Check manually** first and run **Install / Repair** from an earlier kit.

## Personal statistics

Finish a Quickplay song as the main local player, then open **Backstage → Statistics**. Click **Refresh** if the window was already open. Search by song or artist, filter by instrument and difficulty, then use the arrows to review attempts. Personal bests compare the same instrument, difficulty, speed and modifiers. Expand the window for a graph of the last 16 runs with that setup.

![Sample runs, streaks and hit rates in Statistics](qol21-statistics.png)

*The screenshot uses simulated results.* Totals cover all recorded plays. Overall hit rate counts notes across those runs. In the timing breakdown, a chord at one timestamp counts once. The game determines perfect hits. A positive average means late and a negative one means early. Some parts have no timing samples.

**Settings → Mod → Personal statistics → Save Quickplay history** starts on. Completed main-player Quickplay runs share one local history across profiles using this game folder. Failed runs, replays and bots are excluded. The history file contains no account IDs or player names. Close both apps before backing up `FretDeskStock\BepInEx\FretDeskStock\performances-v1.tsv`.

## Quickplay filters and random songs

1. In **Quickplay → Find**, set your sort order and filters. Use green **Submit** to edit a row. Press **Select** to confirm, or **red Back** to clear filters. Both return to the list and show a song count.
2. On the **song list**, press **Select** to open **Options**. Choose **Random in Section** to stay in the highlighted group, or **Random** to pick from all matching songs.
3. Press green **Submit** to choose the highlighted song. You can keep browsing after a random pick.

Hold **Find** and strum to browse section headers. Release **Find** to jump to the highlighted section.

## Quickplay history

Tap **Find** and cycle **History** through Default, Recently played, Play count and Best accuracy. Try a genre, turn on **Hide FCs** to skip songs with a full combo, then select **Random match** to highlight a song within your results. Press Submit to choose it. **Clear Search** resets the text and history options. Press red Back on the main Find panel to clear all filters.

Play counts and recency begin with 2.1.0. Best accuracy and full combos can also use Stage Tour’s displayed best run. These filters span instruments.

## Instrument tuning

1. In **Backstage → Controllers**, turn on **Auto-switch** and restart Stage Tour. A saved profile takes priority. A unique instrument layout or named MIDI device can select a profile automatically. For generic pads, shared USB adapters and keyboard modes, select your profile explicitly.
2. Under **Settings → Mod → Instrument tuning**, enable **Calibrate guitar**. Set rest with the whammy bar released. Increase deadzone a little if it wobbles, or lower full press if the bar never reaches maximum.
3. For analog tilt, enable keybinds and tilt activation under **Controls**. Start at 100%. Raise sensitivity to trigger Octane with less tilt or lower it to reduce accidental activations. Digital tilt switches have fixed travel.
4. For four-lane drums, enable **Filter drum hits**. Minimum strength works with velocity-sensitive pads. Start the double-hit filter at 0 ms. If a pad bounces, try 5 ms and test fast rolls. Higher values can suppress intentional strikes.

## From the dashboard to your first song

**Play Stage Tour** starts this edition on your chosen monitor. **Install / Repair** verifies the included files. **Choose Game Folder** selects your Steam installation. **Controllers** sets up the hardware, **Soundcheck** tests its inputs and **Keybinds** changes individual actions. Press **F1** for **Guide** and **Ctrl+F** to search all 25 topics. **Quit** closes Backstage.

![Searching the built-in Guide for USB setup](qol20-guide.png)

### Browse controllers

Choose **All**, **Guitars**, **Drums**, **Arcade** or **MIDI drums**. The numbers show how many profiles each category contains. Type a model or USB ID in **Find**. With the search box focused, press **Esc** to clear the search. Pick **All** to see every category again. The On or Off column shows which profiles are enabled. Select a row to check connection instructions, then use **Turn on** or **Turn off**.

![Backstage controller profiles with the ELECOM adapter selected](qol20-controllers.png)

### Identify and test an instrument

1. Plug in your instrument or its paired receiver. Open **Soundcheck** before launching the game. It can run even before installation. Check **Input** and the suggested **Test layout**. A shared adapter may identify itself as a keyboard, joystick or Xbox pad. Choose the matching output mode if the automatic choice is wrong.
2. Play freely to see lane lights, hits and the last input. Try both strum directions, each fret or pad, and a chord. For a systematic check, select **Check in order**, press the requested control alone, then release. **Skip** is for a control your kit lacks. **Reset** clears the run.
3. A different lane or multiple lit lanes from one press are clues. Check the layout, saved bindings and any translation software. Two Windows device names can refer to one physical controller. Verify whether one press really produces two game actions before changing anything.
4. If disconnected, reconnect and choose **Rescan**. **Learn guitar buttons** labels seven signals for this test. When a single preset matches, check the USB ID before enabling it. For unlisted guitars, drum kits and arcade controllers, use **Controllers → Add custom controller** below.
5. For electronic drums, select the correct MIDI port and check each pad. Close other programs holding that port. Leave Soundcheck before playing to free it. **Microphone** shows the Windows default input level when selected. It saves no audio.

Soundcheck tests what Windows reports. Confirm Join, strumming and an actual note in Quickplay to check the entire connection.

### Add a custom controller

1. Close Stage Tour. Choose **Controllers → Add custom controller**. Select the Windows input. Check the USB ID. **Rescan** after plugging it in. A known adapter may offer **View profile**. Check the connection mode and turn on its preset.
2. For an unknown USB instrument, choose **Guitar**, **Drums**, **Arcade 4** or **Arcade 5**. Select **Start setup**. Soundcheck opens the right mapping and prompts you immediately.
3. Press and release each input once. On guitar play all five frets, then strum up and down. On drums play red, yellow, blue, green, kick, then up and down. On arcade play all lanes from left to right, then up and down. Finish with **Start** and **Select**. Arcade 4 has eight prompts. The others have nine.
4. Choose **Save USB layout**, confirm the ID and restart the game from Backstage. Check Start, navigation and a solo song. One mapping applies to every device with that USB ID. Map again to replace it or use **Remove** in Saved USB layouts.

Use distinct numbered buttons 1–32, or a paired POV hat for up and down. These layouts need a compatible single-report HID joystick or gamepad. A generic drum layout provides four pads and kick. Analog inputs, velocity and cymbals need dedicated hardware support.

**Share a layout** with **Controllers → Add custom controller → Saved USB layouts → Export**. Send the .fretprofile file to someone with the same device and mode. Use **Import**, review the assignments and confirm the USB ID. Export your existing layout first if you want a backup. The file only contains the format, layout type, USB numbers and input names. It leaves Keybinds edits and personal information on each PC.

![Custom controller setup with Import, Export and Remove under Saved USB layouts](qol20-usb.png)

### Map a USB guitar in Soundcheck

1. In **Soundcheck**, select the correct Windows joystick. Check the USB vendor and product ID beside its name. If the adapter already has a preset, enable that preset in **Controllers**. A guitar that Stage Tour recognizes directly can use **Keybinds** without an adapter preset.
2. For an unlisted USB joystick choose **Test layout → Map USB guitar for play → Label inputs**. Press the five frets in order, strum up and down, then press Start and Select. Release each input before the next. Strums must be two buttons or the up and down directions of a POV hat.
3. Choose **Save USB layout** and confirm the ID. This saves one layout for every adapter with that ID in this QoL installation. It replaces an earlier learned layout with the same ID. Reopen Keybinds after saving. Restart Stage Tour and test Join, menu navigation and a chord.
4. To undo it, select the saved **USB guitar** layout in Soundcheck, choose **Remove USB layout** and restart. This leaves your Keybinds edits intact.

This setup needs a distinct USB ID, a compatible single-report HID joystick with numbered buttons, and all nine inputs. It cannot recover signals discarded by a converter. Whammy, tilt, touch strips, analog-only strums, keyboard emulation and generic Xbox pad output require their own supported layout. Keep a regular controller with the same USB ID disconnected while using a guitar layout.

![All nine controls mapped in Soundcheck and ready to save](qol20-soundcheck.png)

*This example uses a simulated USB guitar. Follow the control names on your instrument. Button numbers vary by adapter.*

### Set Menu and Gameplay together

Open **Backstage → Keybinds**, choose a controller profile and turn on **Link Menu and Gameplay** under the tabs. If your profile has multiple song modes, choose the one you play. The switch starts off each time you open the editor or switch profiles. Turning it on leaves existing bindings intact.

- **For a new binding**, edit a row marked ↔ on either tab. On guitar, Menu Green pairs with the green fret, Up and Down pair with strums, and Select pairs with Octane. Save the row and check the other tab. Only the primary button is linked. Extra buttons stay independent. On five-fret guitars, the **Solo frets** switch applies to both tabs while linked.
- **To reuse your current Menu setup**, choose **Copy Menu to Gameplay**. Review the proposed changes and choose **Copy bindings**. Only different, paired primary buttons are listed. Menu-only actions such as Start and gameplay-only actions such as Whammy stay as they are.
- Choose **Save to Stage Tour** once. Turn linking off whenever you want to edit one tab independently. The saved controls stay in place.

![Keybinds with colored fret actions and optional linked editing](qol20-keybinds.png)

### Change several bindings in one pass

1. Start from **Backstage → Keybinds**. Choose the profile matching the active controller. Use **Menu** for joining, navigation and Find. Use **Gameplay** and the correct song mode for notes, strums and Octane. Search for an action such as `green`.
2. Choose **Edit**, press and release the control, and check the detected name. Use **More options → Pick a button from a list** for manual selection. A button name maps an existing control to an action. Set up a generic joystick in Soundcheck first. Choose **Rebind** to retry or **Save** to keep that row.
3. Repeat for other rows. Click **Save to Stage Tour** once, then reopen the editor to verify your changes. **Solo frets** maps the small second set on supported guitars. Leave it off for ordinary five-fret edits.
4. In the game use **Settings → Mod → Controls**. Turn on **Use FretDesk keybinds**, choose **Controller Profile** and **Controls**, or choose **Open Full Keybind Editor**. A saved edit takes priority for that action. Turn the keybind switch off to return to the underlying controller profile.

**If a save appears to do nothing** check the summary for Menu and Gameplay counts. Reopen the same profile and check **Current**. Use the named instrument layout in Soundcheck to verify the changed lane, then choose **Play Stage Tour** from this kit. A USB profile change requires a restart. Check the log for **Applied controller profile** and **Saved controls for**. The USB adapter translates signals into frets. The five-fret keybinds then apply to all guitars using that group. The standalone 1.4.6 tool cannot register a new device type. Use the Keybinds button on this dashboard.

**Keybinds fixes** include saving an explicitly recorded default fret, keeping earlier edits while recording another row, keeping solo frets independent and preserving an active hardware profile, alternate MIDI triggers and unrelated bindings through keybind changes. Close and reopen the editor after changing game folders.

### Search, jump and play

- **Main menu** shows the current song, artist and available art. Click **Play in Quickplay** or use your mapped **Menu Select** action. The song is highlighted so you can choose your part before starting.
- **Tap Find** in Quickplay. Choose **Search In** and **Find Songs**. Search All, Title, Artist or Genre. Try `artist:"Metallica"` for an exact artist, `title:sea` for a partial title or `genre:metal`. Strum through every match. The Find label and count show the active search. **Clear Search** resets text and history options. Press red Back on the main Find panel to clear all filters.
- **Hold Find** for about half a second. Strum up or down to browse section headers, then release Find to jump. Use **Back** while holding Find to cancel. Switching the sort changes the sections.
- **Online** shows **Your friend code** under Friends, Add Friend and Party Settings while signed in. Click **Copy** to share it privately. Wait for the code if the account is still loading. Hide it in public screenshots.

## In-game settings

Open **Settings → Mod** below Credits. Check that the subtitle reads **FretDesk Backstage QoL 2.1.2**.

Submit a category to open its submenu. Move up from its first setting and choose **Back to categories** to return to the same category. Turn off an override to return to game behavior without losing your preferred values.

Under **Gameplay**, lower stage brightness to dim the venue or use the minimalist HUD to keep health, Octane and the playable track visible. Streamer mode hides FretDesk friend codes, Nerd Statistics and highway names. Turn on Stage Tour’s own Privacy Mode too and check your capture before going live. Other menus and notifications may still show personal information.

| Section | What to change |
| --- | --- |
| Gameplay | Enable lyrics with chart colors when nobody sings. Set focus-loss and controller-disconnect pause for solo play. FretDesk skips automatic pauses online and during matchmaking. Toggle the centered online highway and Play Again. |
| Personal statistics | See the last recorded run, hit rate and timing. Toggle local history. |
| Instrument tuning | Set guitar response and four-lane drum filtering. |
| Note highway | Turn on **Use FretDesk note visuals**. Choose Stage Tour, Colorblind, Neon or Custom lane and fret colors. Enable distinct HOPO caps, tap diamonds and drum markings. Toggle **SFX Phrase Notes**, **Keep lane colors during Octane** and **SFX Octane** independently. The scrolling Octane effect follows the selected highway color. New installations start with Orange. |
| Highway view | Enable **Customize highway**. Set width from 70–115%, length from 70–120%, camera angle from −6° to +5° and board opacity from 0–100%. The animated five-lane sample previews the geometry and palette. The actual stage and instrument can differ. The hit line stays fixed and notes remain visible when the board fades. |
| Audio | Turn on **Use FretDesk audio mix**. Set Gameplay Sounds, Drum Hit Sounds, Menu Sounds, Notification Sounds and Crowd & Ambience. Toggle Mute Track On Miss and Whammy Pitch Bend. Scroll down for lead guitar, bass, rhythm guitar, keys, drums and vocals. |
| Display | Choose window mode, resolution and frame-rate cap. **Nerd Statistics** shows FPS and frame time in the upper right, plus service ping when available in an online room. |
| Controls | Change bindings, toggle tilt activation for Octane and adjust per-controller offsets. Use **Override controller calibration** to change a recognized device’s offset in 5 ms steps. |
| Tour | Change Tour HUD icon size and opacity. |

### Highway and audio previews

| Note highway | Highway view |
| --- | --- |
| ![Note markings and Octane options](qol20-notes.png) | ![Live preview of the five-lane highway](qol20-highway.png) |

Open **Note highway** to choose colors, markings and Octane effects. Open **Highway view** to adjust the board and watch the sample. In **Audio**, enable **Use FretDesk audio mix** and scroll past the main sliders to balance individual instruments.

![Audio mixer showing six instrument controls](qol20-mixer.png)

**Mixing tip.** Start with the instrument at 100% and lower the other parts to hear it more clearly. A slider only changes audio delivered as a separate track. A part combined with the backing mix stays audible. The sliders preserve the game's miss fades.

### Replay a song

Finish a single solo Quickplay song. On your profile, click **Play Again** beside **Ready** or press the **Yellow** action (default keyboard **3**) before you ready up. You keep the song, band, difficulty, modifiers and speed. **Scroll** stays below the buttons.

**Play Again on solo results** is on by default under **Gameplay**. The button and Yellow replay shortcut are unavailable in setlists, Tour, local multiplayer, online rooms and matchmaking. A bandmate leaving during a song does not turn that song into a solo replay.

![Ready and yellow Play Again side by side with Scroll below](qol20-replay.png)

## Controller profiles

[All 92 profiles with connection steps, maps and limits](CONTROLLERS.md) · [Hardware notes and references](controller-references.md)

The catalog has 51 guitar profiles, 12 drum profiles, 13 direct MIDI drum profiles and 16 arcade or gamepad presets. Some models use different profiles for different outputs. The input checks use simulated hardware and game layouts. Physical compatibility varies by adapter, firmware and driver.

In Backstage, open **Controllers**. Press **Ctrl + F** to find a model, USB ID or connection mode. Clear the box to restore all entries. Select your model and read **Connection**. Choose **Turn on** and start Stage Tour. A profile takes effect the next time the game starts. To remove it, return to the same row and choose **Turn off**. Use **Keybinds** for individual edits.

Match the platform printed on the instrument and the receiver or output mode connected to Windows. For example, the Xbox One RB4 Stratocaster uses the Xbox Wireless Adapter for Windows, while the PS4 Stratocaster pairs over Bluetooth. An Xbox 360 wireless guitar needs its Xbox 360 receiver. For a programmed adapter, choose the output it actually presents. The profile panel lists the supported inputs and scope for each setup. Windows can expose multiple arcade sticks as the same XInput device type, or keyboard-mode controllers as one keyboard. In those cases enabling a different preset replaces the previous one for that input type. Direct USB MIDI presets identify the module by its endpoint name.

For Guitar Hero five-lane drum kits, use the standard drum chart. Both the green pad and orange cymbal play green. Choose the Xbox 360 receiver, PlayStation receiver or Santroller output that matches your kit. For electronic drums, the direct USB MIDI profiles use the factory note map and need the module name in the MIDI endpoint. An external MIDI Pro-Adapter has its own console-specific connection instructions under **Drums**.

Hardware references include [RedOctane’s compatibility list](https://stagetour.com/pages/hardware-compatibility), the [CRKD Les Paul guide](https://crkd.gg/pages/crkd-x-gibson), and [Roland’s TD-17 MIDI note map](https://support.roland.com/hc/en-us/articles/39437297510683-TD-17KV2-Default-MIDI-Note-Map).

### New controller modes

| Controller | Setup |
| --- | --- |
| PS2 Guitar Hero converters | Search the exact USB ID in Controllers. The 18 additional converter layouts are experimental. Test a held fret and a strum together. |
| Guitar Hero Live | Select the USB receiver. On a five-fret chart, Black 1–3 play green through yellow and White 1–2 play blue and orange. White 3 also triggers Octane. |
| Rock Band Pro guitar | Use five-fret charts with a device that sends color flags and separate string strikes. |
| Rock Band Pro Keyboard | Select four- or five-lane gamepad mode. Start on key 1 or 13 and use consecutive white keys. |
| DJ Hero turntable | Select gamepad lanes. Green, red and blue on either deck cover 1–3. The bottom and right face buttons cover 4 and 5. |
| Switch Pro, DUALSHOCK 3 and Santroller gamepad | Use the shoulder layout for native HID output. For Xbox pad output choose XInput. |
| PS5 four-lane kit and Roland TD-1 or TD-02 | Check your output in the list. TD-02 uses a configured MIDI map. Verify the numbers before playing. |

The adapted modes use existing Stage Tour charts. For a new instrument-specific scheme, enable it and start the game once so the editor can import its bindings. Pick the matching device layout in Keybinds on the next edit. Some dongles and dedicated instruments expose inputs only inside the game.

### Wii guitar with an ELECOM JC-W01U (056E:2007)

1. Plug the Wii guitar into the adapter first and connect USB. In Steam, choose **Stage Tour → Properties → Controller → Disable Steam Input** for this game.
2. With the game closed, choose **Controllers → Guitars → Guitar Hero five-fret • Wii / ELECOM JC-W01U → Turn on**. The switch applies to matching single-port adapters. Turn it off before using a Classic Controller.
3. Open **Soundcheck**, select the adapter under **Input** and check that **Test layout** says **Wii + ELECOM JC-W01U**. Choose **Check in order**. Press green, red, yellow, blue, orange and then strum up and down. Plus should register as Join and Minus as Power. Exit Soundcheck before playing.
4. Choose **Play Stage Tour** and use **Plus** to join. Try a solo song. Minus activates Octane when charged. Whammy, tilt and the touch strip are unmapped. The adapter ID cannot identify the guitar model.
5. If any control looks wrong, press **Win + R**, run `joy.cpl`, select **JC-W01U → Properties → Test** and record the button numbers and POV directions. Expected frets in order are **4, 3, 2, 1, 7**. Plus is **10** and Minus is **9**. If Windows detects everything but the game does not, look for **Registered gh-wii-elecom (056E:2007)** in the BepInEx log. Report differences and the adapter line only. Remove personal details.

### GH5 Wii guitar with a raphnet WUSBMote v2.2

1. Connect the Wii Guitar Hero 5 guitar to the adapter. In Steam open **Stage Tour → Properties → Controller** and choose **Disable Steam Input** for this game.
2. With Stage Tour closed, open the current dashboard, choose **Install / Repair**, and open **Controllers → Guitars → Guitar Hero five-fret • Wii / raphnet** and choose **Turn on**. Choose **Play Stage Tour**. This setting is specific to this game installation.
3. Press **+** on the guitar to join. Try both strum directions in the menu, then play a short Quickplay passage with single notes and a chord. The profile maps the five fret buttons, both strums, + to Start, and − to Select. Leave the solo-fret option alone for this setup.
4. For individual changes, open **Keybinds**, select the five-fret guitar profile, edit a row, and click **Save**. Repeat for the other rows, then click **Save to Stage Tour** once. Close and reopen Keybinds after changing the game folder.

The native profile targets the one-player adapter with vendor **289B** and product **0080**. The game log records “Registered GH5 Wii guitar” when the adapter matches. If it never appears, include the adapter model, the Steam Input setting and the GH5 lines from the current log in your report. The input paths were tested inside Stage Tour with simulated hardware. A player confirmed the GH5 guitar works. Whammy depends on the adapter descriptor. The touch strip is unmapped. Switch the dashboard profile **Off** and restart the game before using a Classic Controller through the same adapter.

### Bluetooth Wii Remote investigation

Wii Guitar Hero guitars and drums that attach to a Wii Remote can use an external Bluetooth bridge such as [WiitarThing](https://github.com/TheNathannator/WiitarThing). Check which output the bridge presents to Windows. [Some builds expose an ordinary Xbox pad](https://github.com/shockdude/WiitarThing-vigem). In Soundcheck choose the corresponding XInput entry and verify all frets, both strums and Start. Backstage does not install a driver or handle pairing. Physical testing with Stage Tour is still needed. Wireless Wii Rock Band instruments use matching receivers.

### Online highways

**Hide other online highways** under **Gameplay** hides remote instrument tracks on your display when you have a local highway. It keeps local players visible. Audio, scoring and other players’ screens are unchanged.

The 2.1.2 plugin includes the departure fix for the shared highway display. It passed simulated disconnects with the game’s player removal routine. Please report remaining online issues with the number of players and whether you hosted.

**Center my online highway** is on by default under **Mod → Gameplay**. In a joined online room with one local instrumentalist on your PC, your highway and HUD use solo size at screen center. Other instrument highways appear smaller at the sides. The layout applies on your own screen whether you host or join. If a remote instrumentalist leaves mid-song, their highway clears while the remaining players keep playing on their existing highways. This also applies to the standard split layout.


## Troubleshooting and returning to the base game

If Keybinds says **Button detected** and asks for its name, pick the physical control under **Pick a button from a list → Button name**. When it says **Binding detected**, click **Save** in the dialog. Check that the main editor shows an edited action before choosing **Save to Stage Tour**. If you changed the game folder in Backstage, close the old editor and open **Keybinds** from the corrected dashboard.

- **Missing or mismatched release file.** Extract a fresh copy of the entire ZIP into a new folder and rerun **Install / Repair**. Use the launcher that came with that ZIP.
- **Different winhttp.dll loader.** The installer stops before copying files. Keep the existing loader and use its mod manager to return the game to its original loader setup before retrying.
- **The Mod tab is missing.** The **Installed** badge checks the plugin and loader files on disk. It cannot confirm a successful launch. Steam can launch a different copy. Match the full path to **Browse local files**, close the game, run **Install / Repair** in that folder, then use **Play Stage Tour** in Backstage. BepInEx is included. Backstage hides its console on launch. Check the timestamp on `FretDeskStock\BepInEx\LogOutput.log` in that same folder after this launch.
- **Windows Smart App Control.** Open **Windows Security → App & browser control → Smart App Control settings** to check On, Evaluation or Off. If the log says an Application Control policy blocked `Il2Cppmscorlib.dll` (`0x800711C7`), Windows prevented BepInEx from loading plugins. Smart App Control has no per-app exception. Turning it off changes protection for the whole PC. Leave protection enabled on managed devices and contact the administrator. Open **Event Viewer → Applications and Services Logs → Microsoft → Windows → CodeIntegrity → Operational**. Look for event **3077** at the same time and the same file. A block can also come from another Windows policy. Reinstalling the same ZIP will not resolve a policy block. Keep protection enabled and include the error in your report. [Microsoft’s Smart App Control FAQ](https://support.microsoft.com/en-us/windows/smart-app-control-frequently-asked-questions-285ea03d-fa88-4d56-882e-6698afdb7003)
- **No new log.** Recheck Steam’s path against Backstage. Inspect the game folder for `winhttp.dll`, `dotnet\coreclr.dll` and `FretDeskStock\BepInEx\core\BepInEx.Unity.IL2CPP.dll`. Review Windows Security protection history if a file went missing. Avoid replacement DLLs from download sites. A console window alone does not tell you whether the plugin loaded.
- **No input or double strums.** Check the selected mode and receiver in Soundcheck, then press one fret. If the device appears twice, close extra remappers and retest. For direct instrument profiles try Steam → Stage Tour → Properties → Controller → Disable Steam Input for this game. Restore the prior setting if your adapter needs translation. Check **Menu** and **Gameplay** separately.
- **Run a session without the QoL loader.** A fresh QoL-only installation leaves the loader disabled for normal Steam launches. If you already use another loader configuration, you can set Steam’s Stage Tour **Properties → General → Launch Options** to `--doorstop-enabled false` for a base-game session. Restore your previous launch options before using a mod launcher again.
- **Back up preferences.** With the game and editor closed, copy `FretDeskStock\BepInEx\config` and the entire `FretDeskStock\BepInEx\FretDeskStock` folder. This includes controller selections and saved USB layouts alongside the Keybinds subfolder. Other editions can share the root loader and runtime files.

To report a problem, include the QoL version, game build, controller model, connection mode, Steam Input setting, exact steps, what happened and a short log excerpt. Remove usernames, local paths, account IDs and friend codes. Never attach game files or songs.

The highway checks used Windows x64 and Stage Tour Steam build **27382270**. This is a player-made mod. Component notices are in the `licenses` folder.

[Back to FretDesk](../README.md) · [Previous public version for rollback](https://github.com/FretDesk/FretDesk/releases/tag/qol-v2.0.0) · [Community help](https://www.reddit.com/r/RhythmGameMods/)
