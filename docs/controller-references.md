# Controller references for Backstage QoL 1.1.26

Choose a profile in **Backstage → Controllers** and restart Stage Tour. Use the output Windows receives. The same guitar can send a keyboard, gamepad or instrument report depending on its adapter. **Keybinds** edits take priority over the matching profile action while enabled. Disabling keybinds leaves the controller selection in place.

## Guitar adapters

| Setup | Connection and checks |
| --- | --- |
| [RetroCultMods V3](https://wiki.retrocultmods.com/adapters/v3-adapter/) or [solderless Revival kit](https://wiki.retrocultmods.com/revivalkit/revkitoverview/) | Choose **USB guitar** for standard operation. Set the V3 to D if it has a switch, attach the instrument and connect the adapter with a USB data cable. Connect a Revival guitar with no fret held. The profile accepts the registered Santroller HID and XInput five-fret GH and RB layouts. Hardware identification follows the output mode, so other guitars using those reports share the selection. See the [RCM tool](https://retrocultmods.com/programming-tool/) for compatible firmware and calibration. |
| RetroCultMods keyboard mode | On a switched V3 use K. On a Revival guitar hold Green while plugging it in. Choose **keyboard** for the game's KeyJam scheme. Only one instrument can use the shared keyboard. Other USB guitars can remain in instrument mode. |
| PS2 Guitar Hero SG on Twin USB Joystick | Turn on this preset only for a joystick reporting **0810:0001**, twelve buttons and an eight-way hat. Connect the guitar before the USB adapter, then disable Steam Input for this game. On the [Windows SDL adapter map](https://github.com/mdqinc/SDL_GameControllerDB/blob/master/gamecontrollerdb.txt), search for `03000000100800000100000000000000`. The green-to-orange buttons in Windows are 6, 2, 1, 3 and 4. Both matching ports use the profile. Turn it off before using a pad. |
| PS2 adapter with Xbox pad output | Use an XInput adapter or remapper that preserves the original PlayStation button positions. Confirm RT, B, Y, A and X for green through orange. Both strums must reach D-pad up/down. This preset affects all standard XInput pads. Use **Keybinds → Gamepad guitar (other)** for changes. |

The [PS2 protocol measurements](https://store.curiousinventor.com/guides/PS2) give the fret and whammy signals. [PCSX2's discussion of guitar input](https://github.com/PCSX2/pcsx2/issues/11011) explains the held left direction. Both PS2 profiles ignore that direction. Select or Back activates Octane. Tilt is unavailable. Whammy needs analog left-stick Y data. Missing digital strums or analog data require a different adapter or output mode.

The native adapter profile reads button, hat and axis offsets from the USB descriptor. The replay uses the eight-byte report from a [published Twin USB Joystick descriptor capture](https://forums.obdev.at/viewtopiccbe3.html?t=4123). [DsHidMini documents the two Windows collections and other hardware sharing the identifier](https://github.com/nefarius/DsHidMini/blob/master/docs/TWIN_USB_ADAPTER.md). Other converters or firmware can use different button numbers.

## Arcade pads

Use native PlayStation HID input. Connect a [DualSense](https://www.playstation.com/en-gb/support/hardware/pair-dualsense-controller-bluetooth/) by USB-C or Bluetooth, or a [DUALSHOCK 4](https://www.playstation.com/en-gb/support/hardware/ps4-pair-dualshock-4-wireless-with-pc-or-mac/) by micro-USB or its USB wireless adaptor. Use the XInput pad preset when remapping to an Xbox pad. The retail shoulder scheme puts L2, L1, R1 and R2 on the four lanes. Arcade 5 adds D-pad right or Square between L1 and R1. Create or Share activates Octane.

[Unity's PlayStation device support](https://docs.unity3d.com/Packages/com.unity.inputsystem@1.14/manual/Gamepad.html) lists native DUALSHOCK 3 HID input as macOS-only. On Windows, use the XInput preset if a driver already presents your controller as an Xbox pad.

## Direct USB MIDI

Connect the module's USB computer port and use factory pad notes. Its name must be present in the MIDI endpoint. A generic MIDI interface name cannot identify the module. Choose the console-specific drum profile for a MIDI Pro-Adapter. The direct MIDI profiles use **MIDI drum kit (swapped cymbals)** in Keybinds. Yellow is hi-hat, blue is ride and green is crash.

| Modules and factory note references | Specific behavior |
| --- | --- |
| Alesis [Nitro / Nitro Mesh](https://www.alesis.com/rscdn/1886/documents/Nitro%20Drum%20Module%20-%20User%20Guide%20-%20v1.2.pdf#page=38), [Nitro Max](https://www.alesis.com/rscdn/2102/documents/Nitro%20Max%20Drum%20Module%20-%20User%20Guide%20-%20v1.1.pdf#page=25), [Nitro Pro](https://cdn.inmusicbrands.com/alesis/DoC/nitro/nitrop/Nitro%20Pro%20Drum%20Module%20-%20User%20Guide%20-%20v1.2.pdf#page=19), [Surge](https://www.alesis.com/rscdn/1864/documents/Surge%20Drum%20Module%20-%20User%20Guide%20-%20v1.2.pdf#page=38) | The optional fourth tom uses green like the third tom. Rim notes depend on pad support. Both crashes and the half-open, pedal and splash hi-hat notes are included. |
| Roland [TD-07](https://support.roland.com/hc/en-us/articles/24553430488091-TD-07-Default-MIDI-Note-Map), [TD-17](https://support.roland.com/hc/en-us/articles/39437363160987-TD-17KV-Default-MIDI-Note-Map), [TD-25](https://support.roland.com/hc/en-us/articles/115000201706-TD-25-Default-MIDI-Note-Number-Map), [TD-27](https://support.roland.com/hc/en-us/articles/4407474950811-TD-27-Default-MIDI-Note-Map) | Use GENERIC for USB MIDI and restart after a driver change. The TD-07 map lists tom heads only. The TD-25 map adds a snare brush. AUX pads need individual bindings. See [TD-07 USB](https://support.roland.com/hc/en-us/articles/360051164072-TD-07-How-do-I-record-my-performance), [TD-25 USB](https://static.roland.com/assets/media/pdf/TD-25_param_e01_W.pdf#page=11) and [TD-27 USB](https://static.roland.com/assets/media/pdf/TD-27_Data_List_eng04_W.pdf#page=38). |
| Yamaha [DTX400K, DTX430K, DTX450K](https://data.yamaha.com/files/download/other_assets/6/328196/dtx400k430k450k_en_mr_a0.pdf#page=8) and [DTX402K, DTX432K, DTX452K](https://data.yamaha.com/files/download/other_assets/8/1181128/dtx402k_432k_452k_en_rm_a0.pdf#page=2) | Connect USB TO HOST. The middle tom sends 47. The TP70S supports distinct snare rim notes. The optional KP65 expansion input needs a manual assignment. |
| Yamaha [DTX502](https://data.yamaha.com/files/download/other_assets/9/329779/dtx502_en_rm_a0.pdf#page=11) | Choose a preset from 1 through 49. The profile includes snare-off notes, optional hi-hat zones and double bass mode. Kit 50 swaps ride edge with pad 8, so the same profile cannot identify both correctly. |

## Verification scope

The game-side check uses the installed retail input action asset, the registered device layouts and simulated input events. It checks menu and gameplay actions, MIDI endpoints, extra trigger zones, manual overrides and raw PS2 reports. These checks do not validate physical hardware, firmware revisions, drivers, radio pairing or latency.
