# README — Paket Bukti Visitasi Audio PBL (`JumpGame`)

Paket ini berisi bukti pengerjaan **SFX lompat 4 jenis awan berbeda tanpa foley eksternal, tanpa sintesis kode Python, dan tanpa AI audio**, sesuai workflow **`sfx-designer-web`**:

1. **`01_Raw_Bfxr2/`** — 8 file `.wav` mentah hasil ekspor manual dari **Bfxr 2 HTML5 (`https://www.bfxr.net/`)** (tab `Bfxr` & `Rustler`) + laporan pengukuran `raw_measured.json`.
2. **`02_Raw_ChipTone/`** — *(cadangan bila nanti ingin tambah layer chime ChipTone).*
3. **`03_Final_SFX/`** — 4 file `.wav` final Unity-ready (`44.1 kHz / 16-bit PCM`, masing-masing **8/8 PASS** QA otomatis):
   - `sfx_cloud_normal.wav` — awan normal lembut (rounded boing + cloth puff)
   - `sfx_cloud_mushroom.wav` — awan jamur merah ekstra kenyal (elastic boing + powerup sparkle)
   - `sfx_cloud_moving.wav` — awan hijau bergerak (triangle chirp lincah + cloth slide)
   - `sfx_cloud_vanishing.wav` — awan ungu memudar (dreamy sine + airy coin shimmer)
4. **`04_Bukti_Screenshot_UI/`** — 8 screenshot parameter slider **Bfxr 2** & **Rustler** untuk tiap aset mentah + 1 overview.
5. **`05_SoundCraft_Session/`** — Sesi multi-track **self-contained** (`JumpGame_Clouds_WebSFX.scraft` + `Audio Files/` + `JumpGame_Clouds_WebSFX_showcase.wav`). Bisa langsung dibuka di SoundCraft untuk mendemonstrasikan **Solo/Mute per layer, warna track, marker timeline, EQ HPF, dan `room_reverb`**.
6. **`SOURCES_AUDIO.md`** — Ledger lengkap parameter tiap file mentah, rantai proses, dan hasil pengukuran akustik.

> **Catatan:** SFX Game Over di `JumpGame` (`Assets/_Project/Audio/SFX/GameOver/sfx_gameover_simple.wav`) tetap memakai file asli dari game `Burung-Terbang` tanpa dibuat ulang.
