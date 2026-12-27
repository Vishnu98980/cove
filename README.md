# Cove 4.3 / Island
English WPF implementation based on the supplied Island screenshots and documentation.
Original reference https://github.com/exuupery/island
The supplied repository archive contains documentation and media only. This is an independent partial implementation. No original installer, Pro code or activation mechanism is included.

## Using the panel
Hover, click the top pill or press Ctrl+Alt+I. Use the pin to keep the panel open. Escape collapses it. The wheel changes system volume over the folded pill.
Ctrl+Alt with V opens Clipboard, A opens Chat, S starts area capture, C picks a screen color, R invokes Windows screen recording. Other apps may reserve a shortcut.
If click-through is on, use Cove dock Settings > Island settings to get back in.
Use Settings for theme, accent, size, display, position, individual opacities, holidays, Eyes, hover opening and home section visibility. Change dock style separately.
The Shelf and Stash are intentionally omitted.

## Implementation coverage
* Home uses live Windows media sessions, previous/play/next, album art, elapsed time when provided, volume, pinned apps and launch shortcuts. Music adds player choice, local search and optional web suggestions. No remote lyrics, per-player volume, custom grouping, per-shortcut hotkeys or dedicated AIMP/Winamp adapter.
* Clipboard is opt-in, last 20 text entries only. A click tries to paste back to the previously active window. Keyboard focus can change. Text tools handle case, keyboard layout, transliteration, whitespace, JSON, URL and Base64.
* Three plain-text notes, countdown, pause and a single replaceable reminder. No rich-text checklist, recurring schedule or multiple simultaneous alarms.
* Chat opens browser services. No embedded AI, API proxy, voice commands or terminal agent integration. Dictation uses Windows.
* Weather looks up a city only when requested. Current conditions and seven-day forecast via https://open-meteo.com/ . No hourly timeline, precipitation alerts or multi-city list.
* Area capture, OCR, QR reading, annotations and recording rely on compatible Windows Snipping Tool features. No built-in QR generator, custom recorder, GIF encoder, upload, translation or editing engine. Full screen copies to the clipboard. Color picker copies hex.
* Controls include radios, load, audio and power actions. Brightness and audio device selection open Windows settings. Command opens Cove search.
* Wave motion is decorative, not a spectrum analyzer. Eyes and holiday lights are simplified. No full character library, snow simulation, app-specific hiding, reserved notch, complete notification or live event integrations for downloads, OBS, VPN, mic/camera, peripherals and desktops.
* Test modes check rendering and selected logic. They do not verify external providers or device-specific features.

## Storage and privacy
Preferences, notes and optional clipboard history live in %LOCALAPPDATA%\CoveDock3. Text and Base64 are not encrypted. Clear clipboard history before disabling it. Weather sends the submitted city to Open-Meteo. Optional live music suggestions send the query to YouTube. Chat buttons open sites without sending note or clipboard content.
Run build.ps1 on Windows with .NET Framework 4.8 to rebuild. To change sign-in use the installed copy. Use Exit Cove and restore taskbar before switching builds.
