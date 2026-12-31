# SOURCES_AUDIO.md — JumpGame Cloud Bounce SFX (Zero-Foley Web Workflow)

- **Workflow / Skill:** `sfx-designer-web` (Zero External Foley, Zero Python/Code Synthesis, Zero AI Audio)
- **Raw Audio Source:** **100% manual exports from Bfxr 2 HTML5** (`https://www.bfxr.net/`) — including `Bfxr` (`Jump`, `Powerup`, `Pickup/Coin`) and `Rustler` (`Cloth Flick`, `Cloth Slide`) tabs.
- **Layering & Mastering:** Multi-track session built in **SoundCraft (`.scraft`)** + final per-SFX DSP exports rendered via **FFmpeg** (strictly slicing, pitch-shifting, filtering, echo/space, and peak-normalizing real Bfxr 2 `.wav` exports — zero oscillators/noise generated in code).
- **Game Over SFX:** Unchanged byte-for-byte copy from `Burung-Terbang/Assets/Audio/SFX/GameOver/sfx_gameover_simple.wav` (`SHA-256: 47A35EF5B3A4B6845E868471861AF6B4B2AACFA60355CA43CAB35936466DB2F5`).

---

## 1. Raw Tool Exports (`01_Raw_Bfxr2/`)

| Raw File | Tool / Tab | Preset / Wave | Key Parameters | Screenshot Proof |
| :--- | :--- | :--- | :--- | :--- |
| `cloud_normal_boing.wav` | Bfxr 2 (`Bfxr`) | `Jump` / `Sin` | Att `0.02`, Sus `0.25`, Dec `0.30`, Freq `0.40`, Slide `0.22`, VibDepth `0.22`, VibSpd `0.45` | `step_16_shot_1_cloud_normal_boing.png` |
| `cloud_normal_puff.wav` | Bfxr 2 (`Rustler`) | `Cloth Fold` / `Cloth` + `Flick` | Dur `0.55`, Var `0.15`, Grain `0.35`, Dens `0.45`, Mot `0.10`, Press `0.40`, Bright `0.42` | `step_22_shot_1_rustler_cloud_normal_puff.png` |
| `cloud_mushroom_boing.wav` | Bfxr 2 (`Bfxr`) | `Jump` / `Sin` | Att `0.02`, Sus `0.30`, Dec `0.36`, Freq `0.32`, Slide `0.28`, Delta `0.08`, VibDepth `0.42`, VibSpd `0.62` | `step_28_shot_1_cloud_mushroom_boing.png` |
| `cloud_mushroom_sparkle.wav` | Bfxr 2 (`Bfxr`) | `Powerup` / `Sin` | Att `0.01`, Sus `0.23`, Dec `0.32`, Freq `0.56`, Slide `0.14`, PJ1 `+0.28@0.33`, PJ2 `+0.36@0.62` | `step_32_shot_1_cloud_mushroom_sparkle.png` |
| `cloud_moving_zip.wav` | Bfxr 2 (`Bfxr`) | `Jump` / `Triangle` | Att `0.01`, Sus `0.11`, Dec `0.18`, Punch `0.05`, Freq `0.42`, Slide `0.15`, Delta `0.11` | `step_41_shot_1_cloud_moving_zip.png` |
| `cloud_moving_slide.wav` | Bfxr 2 (`Rustler`) | `Item Slide` / `Cloth` + `Slide` | Dur `0.26`, Var `0.91`, Grain `0.30`, Dens `0.55`, Mot `0.44`, Press `0.42`, Bright `0.48` | `step_26_shot_1_rustler_cloud_moving_slide.png` |
| `cloud_vanishing_boing.wav` | Bfxr 2 (`Bfxr`) | `Jump` / `Sin` | Att `0.04`, Sus `0.18`, Dec `0.36`, Freq `0.38`, Slide `0.11`, Delta `0.04`, VibDepth `0.20`, VibSpd `0.48` | `step_45_shot_1_cloud_vanishing_boing.png` |
| `cloud_vanishing_shimmer.wav` | Bfxr 2 (`Bfxr`) | `Pickup/Coin` / `Sin` | Att `0.02`, Sus `0.16`, Dec `0.36`, Freq `0.58`, Slide `0.04`, Repeat `0.55`, PJ1 `0.35`, PJ2 `0.55` | `step_51_shot_1_cloud_vanishing_shimmer.png` |

---

## 2. Final Unity SFX (`03_Final_SFX/` → `Assets/_Project/Audio/SFX_Web/Bounce/`)

Format: **`44.1 kHz / mono / 16-bit PCM`**, Unity import **`PCM` + `DecompressOnLoad` + `preloadAudioData = true`**.

| Final File | `AudioManager` Slot | Layers & Processing | Measured QA (`sfx_engine.py`, `game_ui`) |
| :--- | :--- | :--- | :--- |
| `sfx_cloud_normal.wav` | `bounceNormal` & `bounceFallback` | `cloud_normal_boing` (`-8 st`, HPF `150`, LPF `3600`) + `cloud_normal_puff` (HPF `280`, LPF `4800`) + subtle echo | `0.34s`, Peak `-5.0 dBFS`, TP `-4.99 dBTP`, Onset `0.48 ms`, Cent `603 Hz`, Sub `0.0%` (**8/8 PASS**) |
| `sfx_cloud_mushroom.wav` | `bounceMushroom` *(Unity `1.12x`)* | `cloud_mushroom_boing` (trim `0.30s`, `-8 st`, HPF `135`, LPF `3800`) + `cloud_mushroom_sparkle` (`-2.5 st`, `+45 ms`) + echo | `0.46s`, Peak `-4.0 dBFS`, TP `-3.99 dBTP`, Onset `0.68 ms`, Cent `1060 Hz`, Sub `0.0%` (**8/8 PASS**) |
| `sfx_cloud_moving.wav` | `bounceMoving` *(Unity `1.03x`)* | `cloud_moving_zip` (HPF `200`, LPF `4800`) + `cloud_moving_slide` (trim lead `12 ms`, HPF `260`, LPF `5400`) + tight echo | `0.24s`, Peak `-5.0 dBFS`, TP `-4.99 dBTP`, Onset `0.20 ms`, Cent `1116 Hz`, Sub `0.0%` (**8/8 PASS**) |
| `sfx_cloud_vanishing.wav` | `bounceVanishing` *(Unity `0.94x`)* | `cloud_vanishing_boing` (`+1 st`, HPF `180`, LPF `4200`) + `cloud_vanishing_shimmer` (`+35 ms`, HPF `480`, LPF `7600`) + dual airy echo | `0.48s`, Peak `-5.0 dBFS`, TP `-4.99 dBTP`, Onset `1.13 ms`, Cent `950 Hz`, Sub `0.0%` (**8/8 PASS**) |

---

## 3. SoundCraft Showcase Session (`05_SoundCraft_Session/`)
- **Session:** `JumpGame_Clouds_WebSFX.scraft` (`44100 Hz`, 8 color-coded tracks, `eq_7band` HPF + `room_reverb` inserts, 4 timeline markers at `0`, `44100`, `88200`, `132300` samples).
- **Showcase Bounce:** `JumpGame_Clouds_WebSFX_showcase.wav` (`4.0s`, `24-bit WAV`, Peak **`-4.64 dBFS`**, True Peak **`-4.29 dBTP`**, `-12.98 LUFS`).
