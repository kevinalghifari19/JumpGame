# SFX BRIEF — JumpGame Cloud Bounce ("Boing") & Game Over Wiring

> Locked cohesive sonic DNA — **Cozy Cute Boing** (100% real recorded foley, zero synthesis, zero AI audio).

## 1. Visual Analysis & Interview Decisions
- **Game:** `JumpGame` (`D:\Users\User\Documents\GitHub\JumpGame`) — 2D vertical cloud-jumping platformer (*Jump Up*), mushroom protagonist (`chara jump.png`), fluffy cream normal cloud (`awan normal.png`), red-spotted bouncy mushroom cloud (`awan jamur.png`), mossy moving cloud (`awan moving.png`), sparkling purple vanishing cloud (`awan fade.png`), spiky thorn cloud (`awan duri.png`).
- **BGM Context:** `BGM_JumUp_Loop.mp3` — **34.44s**, RMS `-16.6 dBFS`, Peak `-3.3 dBFS`, key **F major** (`0.787` correlation; relative D minor `0.760`).
- **Style Choice (User Approved):** **Cozy Cute Boing** — soft, elastic, warm, rounded, non-fatiguing across repeated hops. Built strictly from genuine real-world acoustic recordings (rubber/balloon/mouth-pop/jaw-harp/coiled-spring/soft-pillow-puff).
- **Scope (User Approved):**
  1. `sfx_bounce_normal.wav` — main cozy elastic cloud boing (used on `bounceNormal`, `bounceFallback`, plus `bounceMoving` & `bounceVanishing` with `AudioManager`'s built-in pitch multipliers `1.03x` / `0.94x` and volume trims).
  2. `sfx_bounce_mushroom.wav` — taller, springier, deeper-squash red-mushroom-cloud boing (used on `bounceMushroom`, matching `springMultiplier = 1.3` and `dentDepthMushroom = 0.50`).
  3. `sfx_gameover_simple.wav` — copied verbatim from `Burung-Terbang/Assets/Audio/SFX/GameOver/sfx_gameover_simple.wav` (already in **F major** `C5 → A4 → G4 → F4`, CC0 1.0, 100% real foley) and wired into `AudioManager.deathFall`.
- **Target Use & Loudness:** Unity 2D game SFX (`48 kHz / stereo / 16-bit PCM`), non-fatiguing Mode 1 Cozy Indie 2D dynamics:
  - Normal cloud bounce: compact `180–340 ms` active duration, Peak `-6.0` to `-4.5 dBFS` (sits warmly with BGM), True Peak `<= -1.2 dBTP`, gentle HPF `130–160 Hz` (no heavy sub-boom mud across repeated jumps).
  - Mushroom bounce: slightly richer `280–460 ms` active duration, Peak `-4.5` to `-3.0 dBFS`, True Peak `<= -1.2 dBTP`, punchier upward elastic contour.
- **Workflow / Tool (User Approved):** **SoundCraft multi-track session (`.scraft`) + bounce** (layered from verified real-foley stems prepared via `sfx_engine.py` so every stem is frame/peak-locked, clean, and independently tweakable in SoundCraft).

## 2. Single Sonic DNA (Shared Across Both Bounce SFX)
- **Source Rule:** 100% real recorded foley (`gen="sample"` only). Zero code synthesis, zero AI audio, zero NC licenses, zero banned files.
- **3-Layer Cute Elastic Boing Anatomy:**
  1. **`SQUISH` (Soft Landing Cushion / Puff):** real soft pillow/cloth/foam tap or gentle air puff (`LPF 2.8–4.5 kHz`, compact `60–110 ms`) so it sounds like landing on a *fluffy cloud*.
  2. **`BOING` (Elastic Pitch/Spring Core):** real acoustic elastic spring/jaw-harp/balloon-flick/mouth-boing/toy-spring (`HPF 140–180 Hz`, rounded mids, warm subtle saturation, zero harsh metallic ring) giving the unmistakable *kenyal boing!* feel.
  3. **`POP / RELEASE` (Cute Upward Lift):** tiny real mouth-pop / rubber-plop / soft wood-marimba hint tuned cleanly to **F major** (F/A/C) for cheerful harmony with `BGM_JumUp_Loop.mp3` and `sfx_gameover_simple.wav`.
- **Unified Space:** Warm tight micro-reverb (`room_size 0.14–0.20`, `damping 0.72–0.80`, `wet 0.08–0.14`) so every jump sits naturally in the breezy sky world without washing out rapid bounces.
- **Note on `AudioManager` Pitch Multipliers:** `AudioManager.cs` applies `bouncePitchRange = [0.96, 1.06]` plus `Mushroom: 1.12x`, `Moving: 1.03x`, `Vanishing: 0.94x`. Therefore `sfx_bounce_mushroom.wav` is authored with `1.12x` (`+1.96 st`) in mind so it doesn't sound overly squeaky when played in-game!

## 3. Anti-Regression & Licensing Rules
- Zero code synthesis (`sine`, `noise`, `fm`, `modal`, `grain_burst`), zero AI audio.
- Reject any Freesound recording mentioning `synth`, `oscillator`, `digital`, `electronic`, `modulation`, `LMMS`, `Serum`, `Vital`, `8-bit`, `chiptune`, `procedural`, or `AI`.
- Prefer **CC0 1.0** original lossless WAV/FLAC via `FREESOUND_OAUTH_TOKEN`. Flag any `NC` license explicitly (goal: 0 NC).
- Never overwrite approved versions — keep `v1`, `v2`, etc. intact.
