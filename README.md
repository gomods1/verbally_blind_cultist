# Cultist Simulator Accessibility

A screen reader mod for Cultist Simulator (Steam / GOG, Windows). It lets you play the whole game with the keyboard
and a screen reader: the menus, the table of cards and verbs, verb windows, the Mansus, endings and new legacies.
Speech goes to NVDA, JAWS and other screen readers through the Prism library; with no screen reader running it uses
Windows speech.

## Installing

The easiest way is the installer: download `CultistSimulatorAccessibilityInstaller.exe` from the
[latest release](https://github.com/gomods1/verbally_blind_cultist/releases/latest) and run it. It finds the game
(through Steam, or Browse for a GOG or manual install), downloads the mod, installs it, and can update or remove it
later. It is keyboard and screen reader accessible; run it with `--cli` for a text flow.

To install by hand instead:

1. Unzip the whole release zip into the game folder, for example
   `C:\Program Files (x86)\Steam\steamapps\common\Cultist Simulator`, so that `winhttp.dll` ends up next to
   `cultistsimulator.exe`. The zip contains BepInEx 5 for **32-bit** games (Cultist Simulator is a 32-bit game; the
   64-bit BepInEx does not work with it) and the mod in `BepInEx\plugins\CultistAccessibility`.
   If you already use BepInEx x86, copy only `BepInEx\plugins\CultistAccessibility`.
2. The mod folder holds `CultistAccessibility.dll` and a `SpeechHost` folder: a small 64-bit helper program with
   `prism.dll`. The game itself is 32-bit and cannot load Prism, so the mod speaks through this helper.
3. Start the game. After a few seconds you hear "Cultist Simulator accessibility loaded".

Requirements: Windows 10 or 11 (64-bit), .NET Framework 4.8 (built into Windows 10 1903 and later and Windows 11).
If your screen reader starts after the game, the mod switches to it automatically within a few seconds.

To uninstall, use the installer, or delete `BepInEx\plugins\CultistAccessibility` (and `winhttp.dll` to remove BepInEx).

## Keys

Everywhere:

| Key | Action |
|---|---|
| Up / Down arrows | Move through the items of the current screen, window or list |
| Home / End | First / last item |
| Enter | Activate: press a button, open a verb, choose from a list |
| Left / Right arrows | Change sliders and choices; on the table, switch between Verbs, Cards and Controls |
| Escape | Close a window, list or help (on the table, Escape with nothing open opens the game's options) |
| F1 | Help for the current screen, as a list you read with the arrows |
| F2 | Cycle verbosity: terse, normal, verbose |
| R | Repeat the focused item |
| I | Inspect: everything about the focused item (description, every aspect and what it means, slot rules) |
| A | Read the whole screen, or the whole group on the table |
| Control + Up / Down | Read the review buffers (older / newer) |
| Control + Left / Right | Switch review buffer: Events, Details, Story, Verbs, Table, Status |

Every time focus moves, the Details buffer becomes the current one, holding everything about the focused item:
Control + Up then reads it line by line, from the top.

Your character's name is in the Controls group on the table. Enter on it starts editing: each character you type
or delete is read, Left / Right read the character at the cursor, Up / Down read the whole name. Enter confirms the
name, Escape cancels.

On the table:

| Key | Action |
|---|---|
| Left / Right | Switch group: Verbs (and Mansus portals), Cards, Controls |
| Enter on a verb | Open its window |
| Enter on a card | List the verbs that can take it; Enter puts the card in |
| Page Down / Page Up | In Cards: next section; start of this section, or the previous one |
| 1 to 9 on a card | Put this card, and every card with the same name, in your own section with that number |
| Ctrl + number on a card | Hold Ctrl, type a section number up to 99, release Ctrl: same, for sections 10 to 99 |
| 0 on a card | Give it back to its automatic section |
| H | Your character and the status bar: health, passion, reason, funds and the game speed |
| T | Game speed, every busy verb with its time left (soonest first), finished verbs, decaying cards |
| G | Jump to the next verb with results waiting |

The Cards group is sorted into sections by kind, as sighted players arrange the table by hand: Abilities, Funds and
assets, Ill health, Influences, Followers, People, Lore, Books, Tools, Ingredients, Memories, Work, Cult and places,
Reputation, Other cards, then Face down. Only sections that have cards appear. The section's name and card count are
read when focus enters it; inside a section cards are alphabetical, and a stack is one entry with its count.
A reads the whole group section by section, and the Table buffer lists the cards in the same order.

You can also sort cards yourself. Press a number from 1 to 9 on a card: that card, and every card with the same name,
moves to your section with that number (Section 1, Section 2...), and your sections come first in the Cards group.
For more than nine sections, hold Ctrl, type the
number (one or two digits, so up to 99; each digit is read as you type) and release Ctrl. Cards of that name that arrive later join the same section. 0 gives the card back to its automatic section. Your
choices are kept in `CultistAccessibility_sections.txt` next to the mod and apply to every game. A face-down card
has to be turned over first. The number keys replace the game's 1, 2 and 3 zoom levels, which change nothing you can
hear. They work the same way in the list of cards for a slot.

A short beep when focus lands on a card means Enter can use it: a verb would take it now, or it is face down and
turns over. In a verb window the beep marks a slot that a card on the table fits (or that holds a card you can take
out), and Start when the recipe will start. Items without the beep would only be refused.

In a verb window:

| Key | Action |
|---|---|
| Up / Down | Story text, slots, Start, cards inside, results, Collect all, aspect totals |
| Enter on a slot | List the cards on the table that fit it, in the same sections as the Cards group: Page Up / Down jump between sections, A reads the list (the first choice empties a full slot). Number keys and Ctrl + number sort the focused card into your sections, as in the Cards group |
| Delete or Backspace | Take the card out of the focused slot |
| Enter on Start (or the game's S key) | Begin the recipe |
| Enter on a face-down result | Turn it over; Enter again takes it to the table |
| Enter on Collect all (or the game's C key) | Take every result to the table |
| Page Up / Page Down | Turn the pages of a long story (also Left / Right on the story line) |
| Escape | Close the window |

The cards a running verb holds are read as "Inside:", as the window shows them. During an expedition this includes
its obstacles, by name, once the expedition has begun (the game creates them when "Beginning an Expedition" ends).
Enter on one reads the card, like clicking its picture: its description says what overcomes it (for example
Treacherous Ground: Forge, or Lantern).

In the Mansus: Up / Down move between the places. Enter on a face-up card takes it; Enter on a face-down card turns it over, Enter again takes it back.
Each place is named, with its position, as on the map: the middle place shares the name of the Way and its card is
face up (The Wood, centre), the places on the left and right hide theirs (The Well, The Temple of the Wheel). Each
place has its own small deck: I lists every card that place can give, so you can choose where to dream.
The card then waits in the portal, listed with the verbs: Enter on the portal to read what you remember and take the
card.

The game's own keys still work: Space pause, N normal speed, M fast forward, S start, C collect all, Tab stack cards,
Escape options. The mod uses the arrow keys itself, so they no longer move the camera (the camera follows the focused
card or verb instead).

## What is announced

Verbs starting, continuing, finishing (with how many cards are waiting), appearing and vanishing; a running verb
that opens a slot and wants a card (the slot is also named when you focus the verb and in the T readout), and what
the verb will become when you put a card there; a warning when a dangerous countdown is about to run out; cards that decay, change or vanish on the table; cards that arrive on the
table; greedy slots taking cards; the game's pop-up messages; pause and speed changes; the Mansus. Everything
announced, except pause and speed changes, is also kept in the Events review buffer. The Story buffer tells your character's story: when a verb finishes, all
the pages of its story go there once, in order (opening a verb or hovering it adds nothing), along with the Mansus
dreams and the ending.
The events are also written to `CultistAccessibility_events.log` next to the mod, which helps with bug reports.

## Languages

The mod speaks the language the game is set to (Options, Language): English, Spanish, German, French, Russian,
Japanese and Simplified Chinese. Changing the game's language changes the mod's speech at once. Your screen reader or
Windows voice must have a voice for that language.

The game saves the story text of each verb as it was written, so a game started in one language and continued in
another still shows the old language in the verb windows. The mod reads the latest text of each verb in the current
language instead (older pages of a long story stay as they were saved), and the slot names too.

To correct a translation or add one, put a text file named after the game's language id (`en`, `es`, `de`, `fr`,
`ru`, `jp`, `zh-hans`) in a `lang` folder next to the mod, for example
`BepInEx\plugins\CultistAccessibility\lang\es.txt`, with lines such as `Paused = En pausa`. Only the lines you want to
change are needed; anything missing falls back to the built-in text, then to English. The built-in files, with every
key, are in the `translations` folder of the release zip.

## Settings

Edit `BepInEx\config\accessibility.cultistsimulator.screenreader.cfg` with a text editor while the game is closed.

- General: `Verbosity`, `SpeechBackend` (`Auto` uses your screen reader, or Windows speech when none runs; you can
  force `NVDA`, `JAWS`, `SAPI`, `OneCore`...), `Braille`, `InterruptOnNavigation` (arrow keys cut off speech),
  `SpeakHints`, `MoveCameraToFocus`, `DebugLogging` (writes every spoken line to `BepInEx\LogOutput.log`).
- Announcements: turn each kind of announcement on or off; `ReadCompletionText` reads the whole story when a verb
  finishes; `TimerWarningSeconds` sets how early the danger warning comes.
- Sounds: `ActionableSound` turns the actionable beep on or off; `SoundVolume` (0 to 100) sets its volume, separate
  from the game's own volume settings.
- Keys: every mod key can be changed (names from Unity's key list, for example `F1`, `R`, `Delete`).

Leave `DeveloperTestKeys` set to false: it enables test shortcuts that change your game.

## Credits and licences

Speech uses Prism (MPL-2.0); its licence files are in `SpeechHost\LICENSES` together with its `NOTICE`. BepInEx is
LGPL-2.1. Cultist Simulator is © Weather Factory; no game code or assets are included in this mod.
