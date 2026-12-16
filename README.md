<div align="center">

# FCSplash 0.5.1 | Reworked Update

<img width="800" height="493" alt="FCSplash 0 5 1" src="https://github.com/user-attachments/assets/b41d5edb-a48a-45fc-9bbb-d11d97ef4f93" />

<p>
  <img src="https://img.shields.io/badge/Status-Release-blue" alt="Status Release">
  <img src="https://img.shields.io/badge/Version-v0.5.1-purple" alt="0.5.1">
</p>

A Beat Saber mod that adds a splash animation at the end of a song on Full Combo—or on the last note without FC when enabled—with custom image, GIF, text, effect, and audio support.

</div>

---

# Screenshots

<img width="1920" height="1080" alt="image" src="https://github.com/user-attachments/assets/5594450e-fdb4-4c29-8909-a5ab8117f622" />
<img width="1920" height="1080" alt="image" src="https://github.com/user-attachments/assets/a48670a5-c953-43a1-b2d6-83f63511db5f" />
<img width="1920" height="1080" alt="image" src="https://github.com/user-attachments/assets/5a2f6581-8916-4e22-8049-17238a15a4e1" />

---

# Features

- Very in-depth UI with live preview, audio preview, and folder shortcut
- Optional **Show without FC** mode to trigger on the last note even if you break combo
- 3D text (5-layer depth stack)
- Custom text with color, font size, bold, and italic options
- Dynamic rounded corners on images and GIFs
- Randomize image and audio feature (avoids repeating the last pick)
- Fireworks when the splash appears with colour customization
- Delays taking you back to the results screen so you can actually appreciate the mod 💀
- Custom audio (`.wav`, `.ogg`, `.mp3`) and pre-packaged fallback tick sound
- Smooth animations (`Jackpot Spin`, easing curves, bounciness, hover, and tilt)
- Optional toggle to disable splashes during BeatLeader replays

---

## Configuration

Found in `UserData/FCSplash.json`:

### General

| Setting | Type | Default | Description |
| :--- | :--- | :--- | :--- |
| Mod Enabled | `bool` | `true` | Enables / Disable the mod |
| Disable in Replays | `bool` | `true` | Skips spawning splashes during active BeatLeader replays |
| Show without FC | `bool` | `false` | Spawns the splash on the final note and applies the finish delay even without a Full Combo |
| Size | `float` | `0.8` | Global Splash Scale (`0.1` – `5.0`) |
| Splash Distance | `float` | `3.5` | Distance away from the player (`0.0` – `10.0`) |
| Post-Song Wait Time | `float` | `2.0` | How long the game waits before taking you back after finishing the level (`0.0` – `15.0`) |
| Round Corners | `bool` | `true` | Toggle Rounded Corners for Images and GIF's |
| Randomize Image | `bool` | `false` | Picks a random image or GIF instead of the selected one |
| Selected Image | `string` | `""` | File name of the selected image or GIF |

### Text Settings

| Setting | Type | Default | Description |
| :--- | :--- | :--- | :--- |
| Enable Text | `bool` | `true` | Toggle the Splash Text |
| Enable 3D Text | `bool` | `true` | Toggle 3D Text |
| Text Content | `string` | `"FULL COMBO"` | Customise the text |
| Font Size | `int` | `50` | Font size (`10` – `120`) |
| Enable Bold | `bool` | `true` | Toggle Bold Text |
| Enable Italic | `bool` | `true` | Toggle Italics |
| Text Color | `RGB` | `0, 255, 0` | Color of the splash text |

### Effect Settings

| Setting | Type | Default | Description |
| :--- | :--- | :--- | :--- |
| Enable Fireworks | `bool` | `true` | Triggers firework particles when the splash appears |
| Firework Color | `RGB` | `255, 230, 100` | Color of the firework particles |

### Animation Settings

| Setting | Type | Default | Description |
| :--- | :--- | :--- | :--- |
| Animation Duration | `float` | `1.0` | Entrance animation duration in seconds (`0.1` – `10.0`) |
| Animation Type | `string` | `"Bounce"` | Entrance animation (`Linear`, `Ease In Quad`, `Ease Out Quad`, `Ease In Out Quad`, `Ease Out Back`, `Elastic`, `Bounce`, `Jackpot Spin`) |
| Enable Bounciness | `bool` | `true` | Enables end-of-animation squash-and-stretch bounce |
| Hover Motion | `bool` | `true` | Enables gentle up-and-down hovering |
| Tilt Motion | `bool` | `true` | Enables gentle left-and-right tilting after the entrance finishes |

### Audio Settings

| Setting | Type | Default | Description |
| :--- | :--- | :--- | :--- |
| Enable Audio | `bool` | `true` | Plays a sound effect when a splash triggers |
| Audio Volume | `float` | `100` | Audio volume percentage (`0` – `100`) |
| Randomize Sound | `bool` | `false` | Picks a random sound instead of the selected one |
| Selected Audio | `string` | `""` | File name of the selected audio file |

---

## Usage

1. Launch Beat Saber once with Mod installed to generate the necessary folders
2. Place 1 or more images in "UserData/FCSplash/Images & Gifs"
3. [OPTIONAL] Place 1 or more sounds in "UserData/FCSplash/Sounds"
4. Configure your settings in the In-Game Mod Menu
5. Full Combo (FC) a song—or clear the final note with **Show without FC** enabled.

---

## Dependencies

- SiraUtil ^3.1.0
- BSML ^1.12.5
---
