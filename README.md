<img src="TaskbarVolumeExtension/Assets/Icon.png" width="96" alt="">

# Taskbar Volume

Scroll the mouse wheel on the Windows taskbar to change the volume, and click the middle button to mute. It is an extension for [Command Palette](https://learn.microsoft.com/windows/powertoys/command-palette/overview), which is part of Microsoft PowerToys.

| On the taskbar | What happens |
| --- | --- |
| Wheel, anywhere | The volume goes up or down, by 2% for each notch unless you choose more |
| Middle button, on an empty area or on the volume icon | The sound is muted, or comes back |
| Middle button, on anything else | The same as without the extension. On an app, Windows opens a new window |

Windows shows its own volume indicator, as it does with the volume keys of a keyboard.

The extension is not in the Microsoft Store or in the gallery of Command Palette yet. For now, you [install it from the source code](#install).

## Requirements

- Windows 11, on an x64 or ARM64 computer.
- [PowerToys](https://learn.microsoft.com/windows/powertoys/install), with Command Palette always on. Command Palette runs the extension, so the extension only works while Command Palette is running in the background.

## Install

1. Install [Git](https://git-scm.com/downloads/win), the [.NET 10 SDK](https://dotnet.microsoft.com/download/dotnet/10.0) and [PowerShell 7](https://learn.microsoft.com/powershell/scripting/install/install-powershell-on-windows). You don't need Visual Studio.
2. Turn on [Developer Mode](https://learn.microsoft.com/windows/advanced-settings/developer-mode) in **Settings > System > Advanced**, or on the **For developers** page before Windows 11 25H2. Windows needs it to install an app from a folder.
3. Get the code, build it and install it:

   ```powershell
   git clone https://github.com/promatik/cmdpal-taskbar-volume.git
   cd cmdpal-taskbar-volume
   pwsh tools/Install-Local.ps1
   ```

   The first time, this downloads about 230 MB of packages.

4. If Command Palette is open, run its **Reload** command.

Keep the folder, because Windows runs the extension from the `Installed` folder inside it.

To update, run `git pull` in the folder you cloned, then `pwsh tools/Install-Local.ps1`, and then **Reload** in Command Palette. Your settings stay as they are.

To uninstall, run this command and then delete the folder:

```powershell
Get-AppxPackage promatik.TaskbarVolumeforCommandPalette | Remove-AppxPackage
```

## Use

The extension is on from the start. To turn it off or on, open Command Palette with <kbd>Win</kbd>+<kbd>Alt</kbd>+<kbd>Space</kbd>, type `taskbar volume` and press <kbd>Enter</kbd>.

To turn it off or on without opening Command Palette, give the command a global hotkey. In the settings of Command Palette, go to **Extensions > Installed > Taskbar Volume**.

### Settings

They are in that same place, or press <kbd>Ctrl</kbd>+<kbd>Enter</kbd> on the command. Choose **Save** when you are done.

| Setting | Choices | At the start |
| --- | --- | --- |
| Change the volume by scrolling on the taskbar | On or off. Off stops the middle button too | On |
| How much each notch of the wheel changes the volume | 2%, 4%, 6%, 8% or 10% | 2% |
| Mute with the middle button | On or off | On |

The extension is in English and Portuguese, and follows the language of Windows.

## What it does with the mouse

To know when you scroll on the taskbar, the extension listens to the mouse in all of Windows, not only there. It uses a [low-level mouse hook](https://learn.microsoft.com/windows/win32/winmsg/lowlevelmouseproc): Windows hands it every mouse event before any app gets it. This is what it does with them:

- **Movements and the other buttons:** it lets them through without looking at where the pointer is.
- **The wheel and the middle button outside the taskbar:** it looks at where the pointer is and lets them through.
- **The wheel on the taskbar:** it changes the volume, and no app gets the event.
- **The middle button on the taskbar:** it asks Windows what is under the pointer. On an empty area or on the volume icon, it mutes or unmutes. On anything else, it lets the click through.

It doesn't save or send anything about the mouse, doesn't listen to the keyboard and doesn't use the network. All it saves is its settings, in a file on your computer. While it is off, it doesn't listen to the mouse at all.

To change the volume, it sends the taskbar the same commands as the volume keys of a keyboard. It doesn't change Explorer or any other part of Windows, and it doesn't need administrator permission.

Each movement of the mouse takes about 0.02 ms more while the extension is on, measured on the computer where it was made.

## Limitations

- The middle button depends on how the Windows 11 taskbar is made, so an update of Windows can stop it from working.
- The smallest change is 2%, because that is how much Windows changes the volume with each command.
- Windows can stop sending mouse events to the extension, for example when the computer wakes up. If that happens, the wheel works again within a minute.

It was tested with a mouse, on one ARM64 computer with Windows 11 26H2 and PowerToys 0.103, with both the ARM64 and the x64 versions. These were not tested:

- An x64 computer. The x64 version ran on that ARM64 computer, because Windows runs x64 programs there too.
- A touchpad.
- More than one screen.
- A taskbar that hides itself.
- The taskbar while a program that runs as administrator is in front.
- Programs that replace the Windows taskbar.

## Build and test

You only need the .NET 10 SDK. On an ARM64 computer, use `ARM64` instead of `x64`.

```powershell
dotnet build -p:Platform=x64
dotnet run --project TaskbarVolumeExtension.Tests
```

The tests check the rules of the wheel and of the middle button, without the real mouse, taskbar or volume.

There is also a check on the real taskbar, for after an update of Windows. It moves the pointer, clicks and changes the volume for a few seconds, and then puts the pointer and the volume back. Turn the extension off in Command Palette, run this and leave the mouse alone until it ends:

```powershell
dotnet run --project TaskbarVolumeExtension.Tests -- live
```

`tools/Build-Store.ps1` builds the package for the Microsoft Store, and `tools/New-Icons.ps1` draws the icons.

## License

[MIT](LICENSE). Parts of the project come from the [Command Palette extension template](https://github.com/microsoft/PowerToys/tree/main/src/modules/cmdpal/ExtensionTemplate) of PowerToys, which is also under the MIT license.
