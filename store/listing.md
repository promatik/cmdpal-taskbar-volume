# Microsoft Store: what to fill in

The sections and fields have the names and the order of the submission form in Partner Center. Copy each block as it is. Leave everything that is not here as the form has it.

## Product name

Reserved in Partner Center on 29 December 2026, for three months.

```text
Taskbar Volume for Command Palette
```

## Pricing and availability

- **Base price**: Free

## Properties

- **Category**: Utilities + tools, with no subcategory
- **Does this product access, collect, or transmit any personal information?**: No
- **Product declarations**: no changes
- **System requirements**: Mouse, as minimum hardware

**Website**

```text
https://github.com/promatik/cmdpal-taskbar-volume
```

**Support contact info**

```text
https://github.com/promatik/cmdpal-taskbar-volume/issues
```

### Privacy policy

The Store asks every packaged desktop app for one, also when the answer above is No. Paste the text. If the form only takes an address, publish this file on GitHub and use `https://github.com/promatik/cmdpal-taskbar-volume/blob/master/store/listing.md#privacy-policy`.

```text
Taskbar Volume privacy policy
29 December 2026

Taskbar Volume does not collect or send personal information. It has no ads, no analytics and no accounts, and it does not connect to the internet.

While it is on, Windows passes it the mouse events of your computer, so that it knows when you use the wheel or the middle button on the taskbar. It uses them at that moment, and does not save or send them. While it is off, it does not receive them. It never reads the keyboard.

It saves only its own settings (whether it is on, how much each notch changes the volume and whether the middle button mutes), in a file on your computer. Windows deletes that file when you uninstall it.

Questions: https://github.com/promatik/cmdpal-taskbar-volume/issues
```

## Age ratings

It is a utility with no content of its own: no violence, no purchases, no chat, no location, no web pages. The answer to every question is No.

## Packages

`AppPackages\TaskbarVolume_<version>.msixbundle`, which `tools\Build-Store.ps1` creates. `TaskbarVolumeExtension\Package.appxmanifest` has the values of **Product management > Product identity** and the reserved name.

## Store listings

Two languages: English (United States) and Portuguese (Portugal). The logo of both is `store\icon-300.png`, in **Store logos > 1:1 App tile icon (300 x 300)**. Leave **What's new in this version** and **Developed by** empty.

**Copyright and trademark info**, in both

```text
© 2026 António Almeida. An independent project, not made or endorsed by Microsoft.
```

**Additional license terms**, in both

```text
https://github.com/promatik/cmdpal-taskbar-volume/blob/master/LICENSE
```

### English (United States)

**Description**

```text
Taskbar Volume needs Microsoft PowerToys, open and with Command Palette turned on, and a mouse with a wheel. PowerToys is free in the Microsoft Store.

Taskbar Volume integrates with the Windows Command Palette to change the volume when you scroll on the taskbar, and to mute it with the middle button of the mouse.

It works as soon as you install it:

- Scroll on any part of the taskbar to change the volume. Each notch of the wheel changes it by 2%, or by up to 10% if you choose so.
- Press the middle button on an empty area of the taskbar, or on the volume icon, to mute or unmute. On the rest of the taskbar, the middle button does the same as always.
- Windows shows its own volume indicator, as it does with the volume keys of a keyboard.

WHAT YOU CAN CHANGE

To turn it off or on, open Command Palette, type "taskbar volume" and press Enter. The command can also have a global hotkey. In its settings, you choose how much each notch changes the volume, and whether the middle button mutes.

WHAT IT DOES WITH THE MOUSE

While it is on, Windows passes it everything that the mouse does, because that is how it knows that you scrolled on the taskbar. It uses only the wheel and the middle button, and only on the taskbar. It does not save or send anything about the mouse, does not read the keyboard and does not connect to the internet. While it is off, it receives nothing from the mouse.

GOOD TO KNOW

- It has no window of its own and is not in the Start menu. You use it on the taskbar and from Command Palette.
- It is only for Windows 11. An update of Windows can stop the middle button from working.
- It is made for a mouse. It was not tested with a touchpad, with more than one screen, with a taskbar that hides itself, or while a program that runs as administrator is in front.
- It works in English and Portuguese, following the language of Windows.
- It is open source, under the MIT license.
```

**Product features**, one per line

```text
Scroll on any part of the taskbar to change the volume
Press the middle button on an empty area or on the volume icon to mute or unmute
Choose how much each notch changes the volume: 2%, 4%, 6%, 8% or 10%
Turn it off or on from Command Palette, or with a global hotkey
No window, no data collection and no internet access
In English and Portuguese
```

**Short description**

```text
Scroll on the Windows taskbar to change the volume, and press the middle button to mute. Turn it off or on from PowerToys Command Palette, or with a hotkey.
```

**Additional system requirements**, minimum, one per line

```text
Microsoft PowerToys, open and with Command Palette turned on
A mouse with a wheel
```

**Keywords**, one per line

```text
volume
taskbar volume
mouse wheel
scroll wheel
middle click
mute
sound
```

### Portuguese (Portugal)

**Description**

```text
O Taskbar Volume precisa do Microsoft PowerToys, aberto e com a Paleta de Comandos ligada, e de um rato com roda. O PowerToys é gratuito na Microsoft Store.

O Taskbar Volume integra-se na Paleta de Comandos do Windows para mudar o volume com a roda do rato na barra de tarefas e tirar o som com o botão do meio.

Funciona assim que o instala:

- Use a roda do rato em qualquer parte da barra de tarefas para mudar o volume. Cada passo da roda muda-o 2%, ou até 10% se assim escolher.
- Prima o botão do meio numa zona vazia da barra de tarefas, ou no ícone do volume, para tirar ou repor o som. No resto da barra de tarefas, o botão do meio faz o mesmo de sempre.
- O Windows mostra o seu próprio indicador de volume, como faz com as teclas de volume de um teclado.

O QUE PODE MUDAR

Para o desligar ou ligar, abra a Paleta de Comandos, escreva "volume na barra" e prima Enter. O comando também pode ter uma tecla de atalho global. Nas definições dele, escolhe quanto muda o volume a cada passo da roda e se o botão do meio tira o som.

O QUE FAZ COM O RATO

Enquanto está ligado, o Windows passa-lhe tudo o que o rato faz, porque é assim que sabe que usou a roda na barra de tarefas. Usa só a roda e o botão do meio, e só na barra de tarefas. Não guarda nem envia nada sobre o rato, não lê o teclado e não se liga à Internet. Enquanto está desligado, não recebe nada do rato.

CONVÉM SABER

- Não tem janela própria nem está no menu Iniciar. Usa-se na barra de tarefas e na Paleta de Comandos.
- É só para o Windows 11. Uma atualização do Windows pode fazer com que o botão do meio deixe de funcionar.
- Foi feito para um rato. Não foi testado com um touchpad, com mais do que um ecrã, com uma barra de tarefas que se esconde sozinha, nem com um programa executado como administrador à frente.
- Funciona em português e em inglês, conforme o idioma do Windows.
- É de código aberto, com a licença MIT.
```

**Product features**, one per line

```text
Use a roda do rato em qualquer parte da barra de tarefas para mudar o volume
Prima o botão do meio numa zona vazia ou no ícone do volume para tirar ou repor o som
Escolha quanto muda o volume a cada passo da roda: 2%, 4%, 6%, 8% ou 10%
Desligue-o ou ligue-o na Paleta de Comandos, ou com uma tecla de atalho global
Sem janela, sem recolha de dados e sem acesso à Internet
Em português e em inglês
```

**Short description**

```text
Mude o volume com a roda do rato na barra de tarefas do Windows e tire o som com o botão do meio. Desligue-o ou ligue-o na Paleta de Comandos do PowerToys, ou com uma tecla de atalho.
```

**Additional system requirements**, minimum, one per line

```text
Microsoft PowerToys, aberto e com a Paleta de Comandos ligada
Um rato com roda
```

**Keywords**, one per line

```text
volume
barra de tarefas
roda do rato
botão do meio
tirar o som
silenciar
áudio
```

### Screenshots

At least one in each language: PNG, 1366 x 768 or larger, with what matters in the top two thirds. They are in `screenshots`, with the ones for English in `en-` and the ones for Portuguese in `pt-`. The first one has no text, so it is for both. Its pointer was drawn afterwards, because a capture of the screen leaves it out.

| File | Caption in English | Caption in Portuguese |
| --- | --- | --- |
| `1-taskbar.png` | Scroll on the taskbar to change the volume | Use a roda do rato na barra de tarefas para mudar o volume |
| `2-palette.png` | Turn it off or on from Command Palette | Desligue-o ou ligue-o na Paleta de Comandos |
| `3-settings.png` | Choose how much each notch changes the volume | Escolha quanto muda o volume a cada passo da roda |

## Submission options

**Notes for certification**

```text
WHAT IT IS
Taskbar Volume is an extension for Command Palette, which is part of Microsoft PowerToys (Store ID XP89DCGQ3K6VLD). It has no window and no Start menu entry: Command Palette finds it and starts it. No account is needed. It needs a mouse with a wheel.

SET UP
1. Install Microsoft PowerToys and open it. Command Palette is on by default.
2. Install Taskbar Volume. It is on from the start.

TEST
1. Scroll on the taskbar. Each notch changes the volume by 2%, and Windows shows its volume indicator.
2. Press the middle button on an empty area of the taskbar to mute, and again to unmute.
3. Press the middle button on an app in the taskbar. It opens a new window, as it does without the extension.
4. Press Win+Alt+Space to open Command Palette, type "taskbar volume" and press Enter. The wheel stops changing the volume. Run it again to turn it back on. If the command is not there, type "reload", run Reload and try again.
5. Press Ctrl+Enter on the command to see its settings.

HOW IT WORKS
While it is on, it uses a low-level mouse hook (WH_MOUSE_LL). It acts only on the wheel and the middle button over the taskbar, and lets everything else through. On a middle press on the taskbar, it uses UI Automation only to read what is under the pointer. It changes the volume with WM_APPCOMMAND, the same commands as the volume keys. It does not save or send anything about the mouse, read the keyboard, connect to the internet, change other programs or need administrator rights.

Source code: https://github.com/promatik/cmdpal-taskbar-volume
```

**Restricted capabilities**: why the product needs `runFullTrust`, and how it uses it

```text
Taskbar Volume is a packaged .NET desktop program. Command Palette (Microsoft PowerToys) starts it as an out-of-process COM server, as in Microsoft's extension template, which also declares runFullTrust. It needs full trust for the Win32 functions that tell it when the mouse wheel or middle button is used over the taskbar (a WH_MOUSE_LL hook) and that send Windows the volume commands (WM_APPCOMMAND). It never asks for administrator rights.
```
