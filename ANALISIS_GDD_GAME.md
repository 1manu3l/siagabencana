# Analisis Game Design Document (GDD) — Siaga Bencana

> **Status dokumen:** analisis berbasis repository pada branch `main`, commit `e185c4508115f6678757c89ed07ccc44c7971b8a`. Dokumen ini merupakan bahan analisis, bukan pengganti validasi desain dan pengujian build. Penanda **[PERLU DILENGKAPI]** menunjukkan informasi yang belum dapat dipastikan dari implementasi. Pernyataan berlabel **Temuan** merujuk langsung ke bukti repository; **Interpretasi** adalah pengelompokan desain dari bukti tersebut.
>
> **Cakupan pemeriksaan:** struktur Unity, kode C#, scene dan konfigurasi, data JSON, dokumentasi internal, pengaturan build, visual/audio dan sistem UI. Repository tidak berisi berkas prefab `.prefab` atau aset audio/visual impor untuk game; scene gameplay dan banyak konten dibuat melalui kode saat runtime. Scene `Assets/Scenes/SampleScene.unity` tampak sebagai scene template, sedangkan scene game berada di `Assets/_Project/Scenes/`.

## 1. PRODUCT SPECIFICATIONS

### 1.1 Judul Game

**Siaga Bencana** — nama produk pada `ProjectSettings/ProjectSettings.asset` (`productName: Siaga Bencana`) dan identitas UI pada `Assets/_Project/Scripts/UI/MainMenuView.cs` (logo “SIAGA BENCANA”). Nama folder/proyek Unity juga muncul sebagai `SiagaBencana2`; ini nama proyek teknis, bukan judul yang ditampilkan.

### 1.2 Latar Belakang Pembuatan Game

**Temuan:** tagline menu utama menyebut “Latih keputusanmu saat gempa dan banjir.” dan karakter Kak Siaga mengajak pemain belajar cara menghadapi bencana (`Assets/_Project/Scripts/UI/MainMenuView.cs`). Panduan pemain menetapkan tujuan mencapai titik aman, mengambil keputusan tepat, serta membantu orang di sekitar (`Assets/Docs/PANDUAN_PEMAIN.md`). Data konten menyiapkan gempa bumi dan banjir sebagai dua bencana yang dapat dimainkan (`Assets/StreamingAssets/Seed/disasters.json`, `level_extras.json`).

**Interpretasi:** game dirancang sebagai media simulasi/edukasi interaktif untuk melatih kesiapsiagaan menghadapi gempa dan banjir melalui latihan persiapan, pemilihan barang, keputusan situasional, evakuasi, pertolongan NPC, dan evaluasi.

**[PERLU DILENGKAPI]** Alasan awal pengembangan, kebutuhan pengguna/masyarakat yang menjadi dasar, tujuan pembelajaran terukur, metodologi pengembangan, serta sumber otoritatif yang menyetujui materi tidak tercatat secara memadai. `Assets/Docs/GDD_CELAH.md` secara eksplisit menandai konten edukasi untuk diverifikasi ulang terhadap BNPB/BMKG/PVMBG; validasi keselamatan materi perlu diselesaikan sebelum GDD final/publikasi.

## 2. GAME OVERVIEW

### 2.1 Genre Game

**Temuan:** pemain mengendalikan karakter secara langsung, bergerak di lingkungan 3D, menghindari bahaya, menyelesaikan keputusan, mengumpulkan barang, dan mengevakuasi NPC; terdapat skor/bintang, tujuan level dan beberapa tingkat kesulitan.

**Interpretasi genre:** simulasi edukasi kesiapsiagaan bencana dengan eksplorasi/evakuasi aksi ringan dan pengambilan keputusan. Ini klasifikasi berdasarkan mekanik yang diimplementasikan; repository tidak memberikan label genre resmi.

### 2.2 Target Pemain

**Temuan:** naskah Kak Siaga menggunakan sapaan “Sahabat Siaga”; level mencakup rumah, sekolah, pusat perbelanjaan, gedung dan lingkungan kota/kampung; pengaturan menyediakan ukuran teks dan pilihan bahasa Indonesia (English bertanda “segera”). Tidak ditemukan definisi umur atau kelompok pengguna resmi.

**Interpretasi:** audiens umum yang ingin belajar kesiapsiagaan, berpotensi mencakup pelajar/keluarga.

**[PERLU DILENGKAPI]** Rentang usia, profil pengguna, kebutuhan aksesibilitas, konteks penggunaan (kelas atau mandiri), dan platform prioritas perlu ditentukan; jangan menetapkan sasaran usia hanya dari gaya maskot/UI.

### 2.3 Deskripsi Game

Pemain memilih level dan mode, kemudian membaca briefing sebelum bencana. Pada layar persiapan pemain memilih isi tas siaga dengan kapasitas berbobot. Ketika fase bencana dimulai, pemain bergerak di area 3D, mengelola HP, stamina, dan panik, berlindung atau menjauhi bahaya, merespons dilema yang muncul, serta berinteraksi dengan NPC dan objek lingkungan. Tujuan umumnya adalah mencapai titik aman dan menyelamatkan NPC. Debrief memberikan skor, bintang, evaluasi tas, umpan balik keputusan, badge, dan entri ensiklopedia yang terbuka.

Dua kelompok konten yang benar-benar tersedia adalah empat level gempa (Bab 1) dan tiga level banjir (Bab 2). Erupsi tercantum sebagai konten “stretch, belum tersedia”, tsunami “di luar lingkup MVP” (`Assets/StreamingAssets/Seed/disasters.json`); Bab 3 pada pilih level juga bertanda “Segera hadir” (`Assets/_Project/Scripts/UI/MenuScreens.cs`).

**[PERLU DILENGKAPI]** Sinopsis naratif berkelanjutan/identitas protagonis, durasi rata-rata sesi, dan capaian pembelajaran formal tidak ditemukan. Briefing individual level adalah konteks situasional, bukan bukti adanya kampanye naratif terperinci.

### 2.4 UI Map (Navigation Menu)

Menu dan dialog dibangun secara programatik oleh script UI, bukan asset scene UI terpisah. Hubungan navigasi yang tampak dalam implementasi:

```mermaid
flowchart TD
  B[Boot] --> M[Menu Utama]
  M -->|Mulai Bermain / Lanjutkan| P[Persiapan level terpilih]
  M -->|Pilih Level| L[Pilih Level]
  M -->|Ensiklopedia| E[Modal Ensiklopedia]
  M -->|Badge| A[Modal Badge]
  M -->|Pengaturan| S[Modal Pengaturan]
  M -->|Keluar| X[Keluar aplikasi]
  L -->|Level terbuka| P
  L -->|Kembali| M
  P -->|Mulai| G[Gameplay: Bencana]
  G -->|Esc| J[Jeda]
  J -->|Lanjutkan| G
  J -->|Pengaturan| S
  J -->|Ulangi Level| P
  J -->|Menu Utama| M
  G -->|Tab| T[Tas dalam game]
  T -->|Tab tutup| G
  G -->|Selesai / gagal / waktu habis| D[Debrief]
  D -->|Level berikutnya jika terbuka| P
  D -->|Ulangi| P
  D -->|Pilih Level| L
  D -->|Menu Utama jika tersedia| M
```

**Dasar bukti:** tombol menu di `Assets/_Project/Scripts/UI/MainMenuView.cs`; kartu level/mode di `Assets/_Project/Scripts/UI/MenuScreens.cs`; tahap persiapan di `PreparationScreen.cs`; dialog keputusan/jeda/tas di `InGameOverlays.cs`; navigasi hasil di `DebriefScreen.cs`; scene names di `Assets/_Project/Scripts/Core/SceneNames.cs`.

Catatan: pilihan level Bab 3 ada sebagai kartu terkunci/“Segera hadir”, bukan level yang dapat dimainkan. Modal ensiklopedia, badge dan pengaturan memiliki tombol tutup. Pada debrief, tombol Menu Utama ditampilkan apabila tidak ada level berikutnya yang terbuka; bukan selalu tersedia.

## 3. TECHNICAL SPECS

### 3.1 Technical Form

**3D.** `LevelSetup.Run` merakit geometri lingkungan, karakter, collider, air, NPC, kamera, dan efek runtime (`Assets/_Project/Scripts/Gameplay/Level/LevelSetup.cs`). Scene level memakai sudut kamera top-down, bukan game 2D. UI adalah 2D overlay.

### 3.2 View

Kamera perspektif top-down/isometrik miring yang mengikuti pemain dengan smoothing, field of view, getaran, serta zoom saat keputusan. Dasarnya `CameraRig` (`Assets/_Project/Scripts/Gameplay/Visual/CameraRig.cs`) dan konfigurasi `camera` pada `Assets/StreamingAssets/Seed/config.json` (pitch 58°, jarak 15, FOV 36; FOV keputusan 30). HUD juga menggunakan kamera untuk menampilkan penanda titik aman (`Assets/_Project/Scripts/UI/HudScreen.cs`).

### 3.3 Platform

**Temuan konfigurasi:** proyek Unity menyediakan pengaturan Android dan iOS, Android minimum SDK 26, serta pengaturan tampilan dan resolusi mobile/desktop pada `ProjectSettings/ProjectSettings.asset`. Paket build mencantumkan scene Boot, MainMenu, LevelSelect, dan 7 scene level (`ProjectSettings/EditorBuildSettings.asset`).

**Batas klaim:** konfigurasi platform tidak membuktikan build terbit atau telah diuji. Input gameplay yang teridentifikasi berfokus pada keyboard (WASD/arah, Shift, C, E, Tab, Esc, F, 1–3) dan tidak ditemukan implementasi kontrol sentuh/virtual joystick dalam pemeriksaan. Karena itu platform target final **[PERLU DILENGKAPI]**; dukungan Android/iOS tercantum sebagai target konfigurasi, tetapi kesiapan kontrol layar sentuh belum terbukti. Windows/Standalone juga perlu diuji; QA menyebut build Windows sebagai checklist, bukan hasil tes.

### 3.4 Language

- **Bahasa pemrograman:** C# untuk manajemen game, gameplay, UI, data, audio, serta pembangkitan level dan visual prosedural. Komposisi repository yang disertakan juga mencantumkan ShaderLab, HLSL dan Wolfram Language; jangan menyamakan statistik bahasa dengan fitur runtime tanpa penelusuran file.
- **Teknologi:** Unity `6000.5.10f1` (`ProjectSettings/ProjectVersion.txt`), Universal Render Pipeline 17.5.0, Unity Input System 1.20.0, Unity AI Navigation 2.0.14, UGUI, TextMesh Pro dan JSON seed (`Packages/manifest.json`).
- **Penyimpanan:** `DatabaseManager` menggunakan berkas `siaga_save.json` menurut `Assets/Docs/GDD_CELAH.md`; settings terpisah dalam `settings.json` (`Assets/_Project/Scripts/Core/SettingsService.cs`). Konten dimuat dari `StreamingAssets/Seed` oleh `Seeder.cs`. Dokumen celah menyatakan skema/repository bergaya 17 tabel dipertahankan, tetapi SQLite fisik tidak digunakan.
- **Pembuatan visual/audio:** karakter, bentuk lingkungan dan beberapa material dibuat prosedural; audio disintesis saat runtime. URP, shader khusus dan efek pascapemrosesan digunakan.

## 4. GAMEPLAY AND MECHANIC

### 4.1 Game Play Outline

- **Opening game:** Unity memulai scene `Boot`; kemudian alur bootstrap mengarahkan ke MainMenu. Scene yang masuk build ada di `ProjectSettings/EditorBuildSettings.asset`; state game didefinisikan di `Assets/_Project/Scripts/Core/GameState.cs`. Splash Unity bukan cutscene naratif.
- **Game options:** pilih level, pilih mode Mudah/Normal/Realistis, lihat ensiklopedia/badge, pengaturan audio, efek kamera/layar, skala teks, kualitas, bahasa, dan hapus progres. Realistis terkunci sampai progres semua level MVP terpenuhi (`MenuScreens.cs`, `config.json`).
- **Story synopsis:** bencana mengancam lingkungan yang ditentukan level. Pemain menyiapkan tas, menerapkan tindakan keselamatan, mengambil keputusan, menolong warga, dan menuju titik kumpul. Narasi yang tersedia berupa situasi, lokasi dan tujuan tiap level di `Assets/StreamingAssets/Seed/level_extras.json`.
- **Modes:** satu pemain; tidak ditemukan multiplayer/campaign mode terpisah. Tiga tingkat kesulitan: Mudah (waktu 1,25x, damage 0,6x, panik/aftershock 0,7x, panah panduan dan penanda aman), Normal (baseline, penanda aman), Realistis (waktu 0,85x, damage 1,5x, panik/aftershock 1,4x, tanpa panah/penanda). Rujuk `config.json`.
- **Game elements:** pemain, NPC (dewasa, anak, lansia, ibu hamil, kursi roda), titik aman, zona bahaya, hazard jatuh/kaca, air/arus/listrik, barang tas, saklar/katup, titik keputusan, timer, skor/bintang, badge dan ensiklopedia. Implementasi modul ada di `Assets/_Project/Scripts/Gameplay/` dan data di `Assets/StreamingAssets/Seed/`.
- **Game levels:** 7 level playable, 2 bab; perincian di Bagian 8. Tiap level memiliki batas waktu dan kesulitan data.
- **Player controls:** WASD/panah = gerak; Shift = lari; C tahan = merunduk/berlindung; E = interaksi; Tab = tas; Esc = jeda; F = senter jika item tersedia; 1–3 = pilihan keputusan. Tombol keputusan juga dapat diklik. Referensi `InputReader.cs`, `PlayerController.cs`, `InGameOverlays.cs`, `PreparationScreen.cs`.
- **Winning:** masuk area titik aman dan selamat sampai akhir; level diselesaikan lebih cepat jika seluruh NPC aman, atau sesudah masa tenggang keselamatan (8 detik) bila ada NPC belum diselamatkan. Hasil “selamat” diperlukan untuk memperoleh bintang (`LevelManager.cs`, `ScoreCalculator.cs`).
- **Losing/end:** gagal bila HP pemain habis atau waktu habis. Debrief menampilkan “LEVEL GAGAL” atau “WAKTU HABIS”; hasil selamat menampilkan “BERHASIL SELAMAT!”. `LevelManager.Finish` menyimpan hasil/progres dan beralih ke Debrief.
- **Aspek kesenangan (interpretasi):** tantangan keputusan berbatas waktu, pilihan persiapan tas, variasi bencana dan lokasi, penyelamatan NPC, skor/bintang, badge, dan umpan balik belajar membentuk loop replay. Tidak ada survei playtest atau bukti penerimaan pemain dalam repository; penilaian fun factor ini hipotesis desain.

### 4.2 Mechanics

**Loop utama:** pilih mode/level → briefing dan penyusunan tas → bencana aktif setelah jeda pengantar → keputusan dan interaksi → evakuasi ke titik aman → evaluasi dan progres.

**Aturan dan sistem interaksi:**

1. Tas berkapasitas berbobot 10 (`config.json`). Barang penting memberi skor dan efek sesuai data; membawa beban mengurangi kecepatan dengan rumus yang didokumentasikan di `GDD_CELAH.md` (0,04 per bobot, batas minimum 35%). Barang bisa disusun pada persiapan, ditinjau saat bermain; konsumabel heal/stamina bisa digunakan dari overlay tas.
2. Pemain berjalan, berlari, merunduk, dan berlindung. Lari menguras stamina; panik memengaruhi gerak/ketepatan interaksi. Berenang/arus/kedalaman memengaruhi laju dan HP. HP mencapai nol berarti gagal. Konfigurasi angka berada di `Assets/StreamingAssets/Seed/config.json`; perhitungan per frame pada `PlayerController.cs` dan `PlayerStats.cs`.
3. Saat gempa, intensitas memiliki tingkatan, memicu benda jatuh/kaca pecah, kerusakan, aftershock, dan perpindahan ke pasca-bencana. Berlindung di volume cover menurunkan risiko; kendali C untuk berlindung ditunjukkan dalam panduan. `EarthquakeController.cs`, `DisasterBase.cs`, `FallingHazard.cs`, `HazardZone.cs`.
4. Saat banjir, permukaan air naik bertahap; kedalaman memengaruhi gerak dan bahaya arus/listrik. Mematikan saklar listrik menonaktifkan zona listrik. `FloodController.cs`, `WaterMath.cs`, `Interactables.cs`.
5. Titik keputusan dipicu berdasarkan waktu, lokasi atau kejadian; saat tampil, game berjalan pada skala 0,3 selama 8 detik nyata. Pilihan atau tidak memilih menghasilkan efek HP/waktu/panik, umpan balik dan catatan debrief. `DecisionManager.cs`, `InGameOverlays.cs`, `config.json`.
6. NPC punya state Idle, Panik, Mengikuti, Evakuasi, Cedera, Aman. E digunakan untuk menenangkan, mengajak/menyuruh menunggu, atau membantu NPC cedera. NPC yang masuk area aman dihitung selamat; NPC dewasa tertentu dapat mengevakuasi diri menurut kondisi panik. `NpcController.cs`.
7. Obyek interaktif meliputi saklar listrik/katup gas, barang pengecoh, lift berbahaya saat gempa, dan volume perlindungan. Jangkauan interaksi 2,2 satuan menurut konfigurasi; pemilihan dilakukan terhadap interactable terdekat (`Interactables.cs`, `PlayerController.cs`).
8. Skor dihitung dari HP×2, poin NPC terselamatkan, jawaban benar +50, jawaban salah −30, bonus waktu maksimum 60, skor tas, bonus utilitas, dan efek skor opsi. Bintang: 1 mulai 50%, 2 mulai 75%, 3 mulai 90% dari maksimum; hanya hasil selamat mendapat bintang. `ScoreCalculator.cs`, `config.json`.
9. Unlock: syarat level memakai total bintang minimum dan urutan level sebelumnya menurut catatan `Assets/Docs/GDD_CELAH.md`; level Bab 2 mensyaratkan total enam bintang (`config.json`). Lihat level select untuk aturan tepat yang dijalankan.
10. Jeda menghentikan waktu; menu jeda menyediakan lanjut, pengaturan, ulang level dan menu utama. Tab membuka tas saat fase permainan bila tidak sedang ada dialog keputusan.

**Kondisi menang dan kalah:** kemenangan tidak identik dengan menyelamatkan semua NPC; bila pemain tiba di zona aman, sistem menyelesaikan setelah semua NPC terselamatkan atau grace period habis. Kalah karena pemain meninggal atau timer habis, sesuai urutan evaluasi `LevelManager.Update`.

## 5. STORY BOARD

Storyboard berikut mengikuti fase dan konten runtime, bukan adegan sinematik yang diasumsikan. Level-level dibuat/dirakit oleh `LevelSetup.Run`; scene Unity level menjadi entry point, sedangkan lingkungan dan karakter dibangun secara prosedural.

| Urutan | Scene/tampilan | Interaksi/peristiwa | Perubahan kondisi dan bukti |
|---|---|---|---|
| 1 | `Boot.unity` | Bootstrap layanan dan scene | State awal `Boot`; daftar scene build pada `ProjectSettings/EditorBuildSettings.asset`; state/scene routing di `GameState.cs`, `SceneNames.cs`. Detail tampilan boot **[PERLU DILENGKAPI]**. |
| 2 | `MainMenu.unity` | Pemain melihat menu, progres bintang/badge, maskot Kak Siaga; memilih lanjut/mulai, level, ensiklopedia, badge, pengaturan, keluar | UI dibangun `MainMenuView.cs`; service/state dipelihara `GameManager.cs`. |
| 3 | `LevelSelect.unity` | Pemain memilih mode dan level yang terbuka | Kartu 4 level Bab 1, 3 level Bab 2; Bab 3 belum tersedia. Level lock/total bintang/mode pada `MenuScreens.cs`. |
| 4 | Scene level, mis. `Ch1_L1_Rumah.unity` | Briefing menampilkan situasi, lokasi, tujuan; pemain memilih item tas dan menekan MULAI | `PreparationScreen.cs`; `level_extras.json`; `BagInventory.cs`; state `Preparation`. Adegan instruksional/tampilan denah dan tips ikut ditampilkan. |
| 5 | Area permainan 3D | Setelah jeda intro, gempa mulai atau air masuk; hazard aktif, NPC panik/cedera, HUD menunjukkan HP, stamina, panik, waktu, NPC selamat, tas | `EarthquakeController.cs`/`FloodController.cs`; `NpcController.cs`; `HudScreen.cs`; musik dan VFX berganti fase. |
| 6 | Dialog keputusan / lingkungan | Pemain memilih opsi dengan klik/angka 1–3 atau default tidak bertindak; bergerak, merunduk, berlindung, berinteraksi, menolong dan mengarahkan NPC; mematikan listrik/menjauhi bahaya | `DecisionManager.cs`, `DecisionDialog` dalam `InGameOverlays.cs`, `PlayerController.cs`, `Interactables.cs`. Pilihan mengubah HP/waktu/panik/score effect dan memberi tip. |
| 7 | Pasca-bencana / evakuasi | Pemain bergerak ke titik aman; membawa NPC yang mengikuti; air bisa terus naik atau gempa utama berhenti dan aftershock menyusul | `LevelManager.EnterPostDisaster`; kondisi bencana di `EarthquakeController.cs`/`FloodController.cs`; NPC ke state Aman saat mencapai SafeArea. HUD mengganti label fase. |
| 8 | Hasil level (`Debrief`) | Sistem menetapkan selamat/gagal/waktu habis; menunjukkan skor, bintang, breakdown, keputusan, evaluasi tas, badge dan ensiklopedia | `LevelManager.Finish`, `ScoreCalculator.cs`, `DebriefScreen.cs`; hasil dan progres disimpan. |
| 9 | Navigasi setelah hasil | Pemain lanjut ke level berikutnya bila terbuka, mengulangi, membuka pilih level, atau kembali ke menu utama sesuai kondisi | Tombol dan syarat pada `DebriefScreen.cs`, perpindahan melalui `GameManager.cs`. Siklus dapat diulang. |

## 6. GAME FLOWCHART

Diagram ini membedakan alur fase yang ada pada implementasi dari kondisi hasil. Keputusan dapat muncul di fase permainan; bukan layar menu/level mandiri.

```mermaid
flowchart TD
  A[Boot] --> B[Menu Utama]
  B --> C{Pilih aksi}
  C -->|Pilih level| D[Pilih Level + mode]
  C -->|Mulai/Lanjutkan| E[Briefing + persiapan tas]
  D -->|Level terbuka| E
  D -->|Terkunci| D
  E -->|Mulai| F[Gameplay: fase bencana]
  F --> G[Kontrol pemain: gerak, lari, merunduk, interaksi]
  G --> H{Keputusan muncul?}
  H -->|Ya: klik/1-3| I[Evaluasi pilihan, efek & feedback]
  H -->|Tidak| J[Hazard dan objektif berlanjut]
  I --> J
  J --> K{Gempa berhenti / banjir naik?}
  K -->|Belum| G
  K -->|Fase pascabencana| L[Evakuasi ke titik aman; bantu NPC]
  L --> M{Pemain mencapai zona aman?}
  M -->|Belum| L
  M -->|Ya| N{Semua NPC aman atau grace 8 detik?}
  N -->|Belum| L
  N -->|Ya| O[Menang: hasil selamat]
  F --> P{HP habis?}
  P -->|Ya| Q[Kalah: gagal]
  P -->|Tidak| R{Waktu habis?}
  R -->|Ya| S[Kalah: waktu habis]
  R -->|Tidak| G
  O --> T[Debrief: skor, bintang, pembelajaran, progres]
  Q --> T
  S --> T
  T --> U{Aksi berikutnya}
  U -->|Level berikutnya terbuka| E
  U -->|Ulangi| E
  U -->|Pilih Level| D
  U -->|Menu Utama| B
  G -. Esc .-> V[Jeda]
  V -->|Lanjut| G
  V -->|Ulangi/Menu| E
```

Catatan implementasi: urutan di `LevelManager.Update` memeriksa zona aman terlebih dahulu, lalu kematian dan timer. Karena itu bila zona aman sudah dicapai, timer tidak lagi mengakhiri permainan selama grace timer berjalan. Konfigurasi dan urutan ini sebaiknya diuji dalam QA pada build.

## 7. PLAYER DEFINITION

### Karakter/pemain

Pemain adalah avatar generik 3D yang dibuat melalui `CharacterFactory.Build(CharacterKind.Player, ...)` dan dikendalikan melalui `PlayerController`; tidak ditemukan nama, dialog, latar biografi, atau pengembangan karakter naratif. Visual memakai pakaian biru pada konstruksi karakter. **[PERLU DILENGKAPI]** identitas/nama/avatar dan latar cerita jika dibutuhkan dalam GDD final.

### Properti dan kemampuan

- **HP/nyawa:** maksimum 100; damage dapat berasal dari bahaya gempa, benda jatuh, kaca, banjir/arus/listrik, lift, dan pilihan keputusan. HP nol mengakhiri level dengan hasil gagal. `PlayerStats.cs`, `config.json`.
- **Stamina:** maksimum 100, berkurang saat berlari dan pulih ketika tidak berlari; saat lelah gerakan diperlambat.
- **Panik:** nilai 0–100; dapat naik dari gempa, bahaya, waktu kritis, keputusan salah, cedera NPC, dan air; dapat berkurang saat berlindung/diam, keputusan benar, atau menenangkan NPC. Panik memengaruhi arah gerak/interaksi dan tercatat sebagai puncak untuk evaluasi/badge.
- **Gerak:** berjalan, berlari, merunduk; kecepatan dipengaruhi stamina, berat tas, air, gempa dan mode. Berlindung ditentukan dengan merunduk dalam volume cover.
- **Senter:** tersedia bila item senter dibawa dan efeknya dimiliki; tombol F mengaktifkan/mematikan. Penting khusus level malam menurut briefing level 7.
- **Inventaris:** tas berkapasitas bobot 10; dapat menampung air, senter, P3K, peluit, radio, dan item lain di dataset. Item penyembuh/pemulih stamina dapat dipakai dari UI tas.

### Aksi dan interaksi

Gerak WASD/panah; Shift lari; tahan C merunduk/berlindung; E berinteraksi; Tab inventaris; Esc jeda; F senter; 1–3 jawaban. Objek mencakup NPC, titik aman, saklar listrik/katup gas, pickup, lift, cover, dan zona hazard. Tidak ditemukan sistem senjata atau serangan.

### Reward dan progres

Reward yang ditemukan ialah skor, 0–3 bintang per level, badge, pembukaan ensiklopedia, progres level/bab, dan akses mode Realistis setelah syarat progres. Skor mendukung evaluasi perilaku, bukan hadiah ekonomi. Sistem mata uang/upgrade tidak ditemukan.

## 8. LEVEL

### Struktur dan jumlah

Terdapat **7 level playable** dalam **2 bab**. Scene level terdaftar di `ProjectSettings/EditorBuildSettings.asset`, dipetakan `Assets/_Project/Scripts/Core/SceneNames.cs`, dan isi/difficulty/waktu berada di `Assets/StreamingAssets/Seed/levels.json`.

| Bab/level | Scene | Bencana dan lokasi/konteks | Batas waktu dasar | Kesulitan seed | Tujuan/karakteristik dari briefing |
|---|---|---|---:|---:|---|
| Bab 1 — 1: Rumah Sendiri | `Ch1_L1_Rumah` | Gempa; rumah di Manado | 120 dtk | 1 | Berlindung, mematikan listrik/gas, mengajak adik, menuju lapangan terbuka. |
| Bab 1 — 2: Ruang Kelas | `Ch1_L2_Kelas` | Gempa; sekolah | 150 dtk | 2 | Berlindung di bawah meja, evakuasi tertib, membantu teman. |
| Bab 1 — 3: Pusat Perbelanjaan | `Ch1_L3_Mall` | Gempa; pusat perbelanjaan | 180 dtk | 3 | Hindari kaca/rak, memilih jalur aman, membantu kelompok rentan. |
| Bab 1 — 4: Gedung Bertingkat | `Ch1_L4_Gedung` | Gempa; lantai dua gedung perkantoran | 210 dtk | 3 | Tidak menggunakan lift, turun via tangga darurat, menuju titik kumpul. |
| Bab 2 — 5: Perkampungan Tepi Sungai | `Ch2_L5_Kampung` | Banjir; kampung tepi sungai Sulawesi Utara | 180 dtk | 2 | Mematikan listrik, menuju tempat tinggi, hindari arus, bantu tetangga. |
| Bab 2 — 6: Jalan Kota Saat Hujan Deras | `Ch2_L6_JalanKota` | Banjir; jalan kota | 210 dtk | 3 | Hindari kabel/arus, tinggalkan kendaraan terendam, menuju tempat tinggi. |
| Bab 2 — 7: Evakuasi Malam Hari | `Ch2_L7_Malam` | Banjir malam; listrik padam, hujan dan air naik | 240 dtk | 4 | Gunakan senter, beri tanda dengan peluit/radio, hindari arus. |

Semua tujuan, waktu, dan label di tabel bersumber pada `levels.json` dan `Assets/StreamingAssets/Seed/level_extras.json`. Batas waktu aktual dikalikan time multiplier mode.

### Tantangan, kesulitan, perpindahan

Bab 1 memakai gempa, guncangan, benda jatuh/kaca/aftershock; Bab 2 memakai hujan/air naik, kedalaman, arus dan zona listrik. Konten tiap lokasi berbeda sesuai level layout/runtime generator `Assets/_Project/Scripts/Gameplay/Level/LevelLayouts.cs` dan `LevelBuilder.cs`. Mode kesulitan tambahan mengubah waktu, damage, panik, aftershock serta bantuan penanda/panah (`config.json`).

Level 2 dan seterusnya mengikuti syarat total bintang/urutan level menurut `GDD_CELAH.md`; Bab 2 disyaratkan enam bintang; mode Realistis terbuka setelah semua level MVP selesai. Tombol “Level Berikutnya” ditampilkan bila syarat progres terpenuhi. Bab 3 erupsi memiliki placeholder UI/data, tetapi tidak ada scene playable terkait; Bab 3 **bukan** bagian dari 7 level yang tersedia.

## 9. ARTIFICIAL INTELLIGENCE (AI)

**AI ditemukan, terbatas pada perilaku NPC dan navigasi lokal.** `Assets/_Project/Scripts/Gameplay/NPC/NpcController.cs` menggunakan `NavMeshAgent` dan state machine: Idle, Panik, Mengikuti, Evakuasi, Cedera, Aman. NPC panik bergerak/berkeliaran atau menuju target kerumunan; NPC mengikuti pemain, evakuasi menuju titik aman, dapat mengalami cedera oleh hazard, dan masuk state aman saat mencapai SafeArea. Orang dewasa dapat mulai evakuasi sendiri ketika panik menurun di bawah ambang konfigurasi. Kecepatan dan perilaku dipengaruhi tipe NPC, air, panik dan kondisi cedera.

`LevelSetup.cs` membuat/bake NavMesh saat runtime dan memberi posisi spawn/target aman. Pencarian rute karena itu memakai NavMesh Unity melalui paket AI Navigation; tidak ada bukti model machine learning atau AI generatif mengendalikan NPC. Paket `com.unity.ai.inference`/AI Assistant pada `Packages/manifest.json` bukan bukti bahwa runtime memakai AI tersebut.

**Batas yang ditemukan:** perilaku NPC didesain state/aturan deterministik dengan variasi acak pada panik/gerak/hazard; bukan taktik enemy. Tidak ditemukan musuh, sistem combat, atau AI lawan. Jumlah dan ragam NPC per level disediakan oleh `level_npcs.json`/`npcs.json`.

## 10. ART

### Gaya dan aset visual

- **3D runtime:** geometri lingkungan, model karakter berbasis primitif, objek, karakter/NPC, marker, air dan banyak material dibuat oleh kode (`LevelBuilder.cs`, `CharacterFactory.cs`, `MarkerFactory.cs`, shader di `Assets/_Project/Resources/Shaders/`). Repository menyatakan seluruh model 3D, ikon, sprite UI dan audio dibuat prosedural (`Assets/Docs/ASSET_LICENSES.md`). Tidak ditemukan koleksi aset impor pihak ketiga atau prefab `.prefab` game; scene gameplay dirakit saat runtime.
- **Gaya UI:** palet krem, navy/tinta, biru dan oranye; kartu seperti stiker, outline, bayangan tegas, animasi fade/slide/pop, font Roboto dan ikon yang digambar/dirakit melalui `UiTheme`/`UiKit`. Referensi `MainMenuView.cs`, `MenuScreens.cs`, `Panels.cs`, `HudScreen.cs`, `PreparationScreen.cs`, `DebriefScreen.cs`.
- **Environment dan pencahayaan:** lingkungan level dibangun dari layout; sinar directional, warna ambient, fog eksponensial, pencahayaan malam/hujan dikonfigurasi `LevelSetup.cs`. Air menggunakan shader/material dan grid procedural (`FloodController.cs`, `SiagaWater.shader`). Shader khusus lain termasuk `SiagaToonLit.shader` dan `SiagaParticle.shader`.
- **Animasi/VFX:** gerak karakter dan maskot menggunakan animator prosedural (`ProceduralAnimator.cs`, `MenuDiorama.cs`); partikel/efek seperti hujan, debu, percikan, kilat dan feedback layar dikelola oleh `VfxHub.cs`/`PostFxController.cs`. Kamera follow, shake, dan zoom adalah prosedural (`CameraRig.cs`). Kualitas tampilan final memerlukan verifikasi langsung di Unity/build; repository QA juga mencantumkan beberapa item visual untuk diuji.
- **Aset referensi:** `Assets/Docs/Mockup/` memuat mockup PNG Persiapan, HUD, Menu Utama serta sofa Level 1 sebelum/sesudah. Ini mockup/referensi, tidak otomatis berarti menjadi tekstur runtime.
- **Font:** Roboto Regular/Bold di `Assets/_Project/Resources/Fonts/`, lisensi Apache 2.0 menurut `Assets/Docs/ASSET_LICENSES.md`; TextMesh Pro juga menyertakan Liberation Sans sebagai aset paket.

### Audio

Tidak ditemukan berkas audio impor untuk game. `Assets/_Project/Scripts/Core/Audio/ProcAudio.cs` mensintesis SFX dan musik saat runtime; `AudioManager.cs` menyiapkan efek 2D/3D, audio loop dan tiga lapisan musik adaptif: persiapan (tenang), bencana (tegang), debrief (lega). Efek yang terdefinisi mencakup klik/hover, langkah, pickup, kaca pecah, impact, tick, star, success/fail, whistle, zap, splash, heartbeat, decision; loop rumble, alarm, air dan hujan. Volume dikelola `SettingsService`/`AudioManager`. Lisensi dan keterbatasan aset dijelaskan di `Assets/Docs/ASSET_LICENSES.md` dan `Assets/Docs/GDD_CELAH.md`.

### Kelengkapan visual/audio untuk GDD final

**[PERLU DILENGKAPI]** Lampiran inventaris lengkap tiap prefab/objek scene (karena prefabs tidak ada sebagai berkas dan mayoritas runtime-generated), screenshot semua level/build, spesifikasi resolusi akhir, daftar animasi per karakter, pengujian keterbacaan/kontras, daftar musik/SFX dengan deskripsi pengalaman, serta validasi lisensi/font/aset. Pastikan isi edukasi dan tampilan bahaya tidak menyesatkan serta ditinjau ahli kebencanaan.

---

## Daftar bukti repository utama

- Scene/build: `ProjectSettings/EditorBuildSettings.asset`, `Assets/_Project/Scenes/`, `Assets/_Project/Scripts/Core/SceneNames.cs`.
- State dan orchestration: `Assets/_Project/Scripts/Core/GameState.cs`, `GameManager.cs`, `Assets/_Project/Scripts/Gameplay/Level/LevelManager.cs`, `LevelSetup.cs`.
- Konten/data: `Assets/StreamingAssets/Seed/levels.json`, `level_extras.json`, `disasters.json`, `config.json`, `items.json`, `npcs.json`, `decision_points.json`, `decision_options.json`, `level_items.json`, `level_npcs.json`, `badges.json`, `encyclopedia_entries.json`, `tips.json` dan `Assets/_Project/Scripts/Data/Seeder.cs`.
- Input/player/NPC/decisions: `Assets/_Project/Scripts/Gameplay/Player/`, `NPC/NpcController.cs`, `Decision/DecisionManager.cs`, `Disaster/`, `Interactables.cs`, `Scoring/ScoreCalculator.cs`.
- UI: `Assets/_Project/Scripts/UI/MainMenuView.cs`, `MenuScreens.cs`, `PreparationScreen.cs`, `HudScreen.cs`, `InGameOverlays.cs`, `DebriefScreen.cs`, `Panels.cs`.
- Visual/audio/docs: `Assets/_Project/Scripts/Gameplay/Visual/`, `Assets/_Project/Scripts/Core/Audio/`, `Assets/_Project/Resources/Shaders/`, `Assets/Docs/`.

## Pemeriksaan kelengkapan 10 bagian

1. Product Specifications — **lengkap;** latar pembuatan ditandai perlu dilengkapi pada alasan awal/validasi.
2. Game Overview — **lengkap;** audiens formal belum ditentukan.
3. Technical Specs — **lengkap;** target platform final dan kesiapan kontrol sentuh perlu konfirmasi.
4. Gameplay and Mechanic — **lengkap berdasarkan implementasi**; uraian dikaitkan dengan kode/data.
5. Story Board — **lengkap**, dibatasi pada tahapan yang terbukti ada.
6. Game Flowchart — **tercantum** dalam Mermaid.
7. Player Definition — **lengkap** untuk properti/aksi yang ditemukan; tidak mengarang senjata/identitas.
8. Level — **lengkap** untuk 7 level playable, syarat dan level placeholder dibedakan.
9. Artificial Intelligence (AI) — **lengkap**; NPC NavMesh/state machine ada, AI generatif/enemy tidak ditemukan.
10. Art — **lengkap** untuk alur aset prosedural, UI, shader, font, audio dan referensi; inventaris visual final/build perlu dilengkapi.
