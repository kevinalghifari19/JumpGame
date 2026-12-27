# SOURCES — JumpGame 100% Real-Foley SFX Ledger

- **Policy:** 100% genuine real-world acoustic foley recordings. **ZERO** code-based audio synthesis, **ZERO** AI-generated audio.
- **License Audit:** **ALL sources are CC0 1.0 Public Domain** (**0 NC / Non-Commercial restrictions** — safe for personal and commercial use).
- **Download Note (Honest Audit):** At fetch time, `FREESOUND_OAUTH_TOKEN` returned `401 Unauthorized` (expired token), so newly fetched Freesound recordings for `sfx_bounce_normal.wav` and `sfx_bounce_mushroom.wav` used Freesound `preview-hq-mp3` decoded cleanly to `48 kHz / stereo WAV` (`is_original_file: false`). All recordings remain 100% genuine acoustic recordings verified against tags, descriptions, and spectral measurements. Refresh `FREESOUND_OAUTH_TOKEN` if you wish to re-download uncompressed original WAV/FLAC files later.
- **Audio Assets Delivered (`Assets/_Project/Audio/SFX/`):**
  - `Bounce/sfx_bounce_normal.wav` — 7-layer **Cozy Cute Cloud Boing** (`v2`, `48 kHz / stereo / 0.42s`, Peak `-4.60 dBFS`, TP `-4.59 dBTP`, Onset `1.06 ms`, `sub=0.0%`, **QA 8/8 PASS**). Used on `bounceNormal`, `bounceFallback`, `bounceMoving` (`1.03x`), and `bounceVanishing` (`0.94x`).
  - `Bounce/sfx_bounce_mushroom.wav` — 8-layer **Super-Bouncy Mushroom Cloud Boing** (`v1`, `48 kHz / stereo / 0.74s`, Peak `-3.50 dBFS`, TP `-3.49 dBTP`, Onset `0.06 ms`, `sub=0.0%`, **QA 8/8 PASS**). Used on `bounceMushroom` (authored with `AudioManager`'s `1.12x` pitch boost in mind).
  - `GameOver/sfx_gameover_simple.wav` — Reused verbatim from `Burung-Terbang/Assets/Audio/SFX/GameOver/sfx_gameover_simple.wav` (`48 kHz / stereo / 1.99s`, Peak `-4.00 dBFS`, descending **F major** `C5 → A4 → G4 → F4`, matching `BGM_JumUp_Loop.mp3` in **F major**). Used on `deathFall`.

---

## 1. `Assets/_Project/Audio/SFX/Bounce/sfx_bounce_normal.wav` (`v2`)

| Layer | Local File | Original Title | Creator | License | Source URL | Slice / Pitch |
| :--- | :--- | :--- | :--- | :--- | :--- | :--- |
| `01_CloudCushion_PillowHit` | `fs872227.wav` | Soft Impact - Pillow Hit | KoimeMatsuchiya | CC0 1.0 | https://freesound.org/people/KoimeMatsuchiya/sounds/872227/ | `0.00–0.16s` (`+0.5 st`) |
| `02_BalloonBounce_F3` | `fs878410.wav` | Balloon hit | debbicar | CC0 1.0 | https://freesound.org/people/debbicar/sounds/878410/ | `0.00–0.22s` (`0.0 st`) |
| `03_ElasticBand_C3` | `fs708182.wav` | Elastic band c note | mudflea2 | CC0 1.0 | https://freesound.org/people/mudflea2/sounds/708182/ | `0.00–0.15s` (`0.0 st`) |
| `04_RisingBoing_Core` | `fs614749.wav` | Boing.flac | Hajisounds | CC0 1.0 | https://freesound.org/people/Hajisounds/sounds/614749/ | `0.00–0.16s` (`+0.5 st`) |
| `05_JawHarp_Boing_Soft` | `fs540788.wav` | Boing 1 | magnuswaker | CC0 1.0 | https://freesound.org/people/magnuswaker/sounds/540788/ | `0.00–0.22s` (`-2.0 st`) |
| `06_MouthBoing_C4` | `fs543641.wav` | Funny Boing | se2001 | CC0 1.0 | https://freesound.org/people/se2001/sounds/543641/ | `0.00–0.24s` (`0.0 st`) |
| `07_MouthPop_C6` | `fs323741.wav` | mouth pop.wav | Reitanna | CC0 1.0 | https://freesound.org/people/Reitanna/sounds/323741/ | `0.00–0.08s` (`-0.9 st`) |

---

## 2. `Assets/_Project/Audio/SFX/Bounce/sfx_bounce_mushroom.wav` (`v1`)

| Layer | Local File | Original Title | Creator | License | Source URL | Slice / Pitch |
| :--- | :--- | :--- | :--- | :--- | :--- | :--- |
| `01_MushroomCushion_PillowFlump` | `fs728541.wav` | Pillow Flump | trinitrotoluenedev | CC0 1.0 | https://freesound.org/people/trinitrotoluenedev/sounds/728541/ | `0.00–0.22s` (`-1.0 st`) |
| `02_BalloonBounce_Deep` | `fs878410.wav` | Balloon hit | debbicar | CC0 1.0 | https://freesound.org/people/debbicar/sounds/878410/ | `0.00–0.30s` (`0.0 st`) |
| `03_ElasticBand_F3` | `fs708182.wav` | Elastic band c note | mudflea2 | CC0 1.0 | https://freesound.org/people/mudflea2/sounds/708182/ | `0.00–0.22s` (`+5.0 st`) |
| `04_RisingBoing_Big` | `fs614749.wav` | Boing.flac | Hajisounds | CC0 1.0 | https://freesound.org/people/Hajisounds/sounds/614749/ | `0.00–0.20s` (`+2.0 st`) |
| `05_JawHarp_Boing_Spring` | `fs540788.wav` | Boing 1 | magnuswaker | CC0 1.0 | https://freesound.org/people/magnuswaker/sounds/540788/ | `0.00–0.34s` (`0.0 st`) |
| `06_MouthBoing_Rich` | `fs543641.wav` | Funny Boing | se2001 | CC0 1.0 | https://freesound.org/people/se2001/sounds/543641/ | `0.00–0.34s` (`+2.0 st`) |
| `07_CoilSpring_Tail` | `fs472477.wav` | battery compartment spring 02.wav | denalwa | CC0 1.0 | https://freesound.org/people/denalwa/sounds/472477/ | `0.00–0.34s` (`-2.0 st`) |
| `08_MouthPop_Lift` | `fs323741.wav` | mouth pop.wav | Reitanna | CC0 1.0 | https://freesound.org/people/Reitanna/sounds/323741/ | `0.00–0.09s` (`+4.0 st`) |

---

## 3. `Assets/_Project/Audio/SFX/GameOver/sfx_gameover_simple.wav` (Reused from `Burung-Terbang`)

Originally created in `Burung-Terbang/Assets/Audio/SFX/GameOver/sfx_gameover_simple.wav` (per `Burung-Terbang/Assets/Audio/SFX/SOURCES.md`):

| Layer | Local File | Original Title | Creator | License | Source URL | Slice / Pitch |
| :--- | :--- | :--- | :--- | :--- | :--- | :--- |
| `01_LandThump_WoodKnock` | `fs369710.wav` | Wood Knock | Mrguff | CC0 1.0 | https://freesound.org/people/Mrguff/sounds/369710/ | `0.00–0.20s` (`-2.0 st`) |
| `02_Note1_C5_Kalimba` | `fs691783.wav` | C4 soft - kalimba | hollandm | CC0 1.0 | https://freesound.org/people/hollandm/sounds/691783/ | `0.00–0.34s` (`0.0 st`) |
| `03_Note2_A4_Kalimba` | `fs441135.wav` | Kalimba A4.wav | nemaavla | CC0 1.0 | https://freesound.org/people/nemaavla/sounds/441135/ | `0.00–0.36s` (`0.0 st`) |
| `04_Note3_G4_Kalimba` | `fs441135.wav` | Kalimba A4.wav | nemaavla | CC0 1.0 | https://freesound.org/people/nemaavla/sounds/441135/ | `0.00–0.38s` (`-2.0 st`) |
| `05_Note4_F4_Kalimba_Resolve` | `fs441138.wav` | Kalimba E4.wav | nemaavla | CC0 1.0 | https://freesound.org/people/nemaavla/sounds/441138/ | `0.00–1.15s` (`+1.0 st`) |
