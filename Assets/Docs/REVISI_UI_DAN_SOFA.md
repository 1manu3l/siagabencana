# Revisi UI dan sofa Level 1

Dokumen ini merangkum dua revisi pada proyek: **desain ulang UI** dan **perbaikan sofa yang menghalangi pintu**.
Mock-up ada di `Docs/Mockup/` (PNG 3840 x 2160, setara 1920 x 1080 @2x).

## 1. Desain ulang UI

### Spesifikasi dan penerapannya

| Spesifikasi | Penerapan |
|---|---|
| Grid rapi, margin konsisten 12 px | `UiTheme.Margin = Grid = 12`. Semua panel, jarak, dan padding pada layar Persiapan, HUD, dan Menu Utama adalah kelipatan 12 (kecuali ukuran teks dan lebar kolom isi). Resolusi referensi tetap 1920 x 1080 (CanvasScaler) |
| Menu utama di tengah atas | Menu Utama: 6 ubin (Mulai/Lanjutkan, Pilih Level, Ensiklopedia, Badge, Pengaturan, Keluar) di baris tengah atas. Persiapan: bar judul level + tombol MULAI. HUD: bar timer + fase |
| HUD gameplay di kiri bawah | Panel Nyawa, Stamina, Panik (`HudScreen`) di kiri bawah; tips Kak Siaga tepat di sebelah kanannya |
| Panel status di sisi kanan | HUD: Beban tas dan NPC selamat. Persiapan: beban tas dan denah. Menu Utama: bintang dan badge |
| Ikon seragam 64 x 64 px | `UiTheme.IconPx = 64`. `UiKit.IconImg` mengabaikan parameter ukuran selama `UiTheme.UniformIcons = true`. Tombol berikon minimal 88 px (64 + 2 x 12). Tekstur ikon prosedural dinaikkan ke 128 px agar tajam |
| Palet pastel (biru muda, abu lembut) + bayangan halus | Token baru di `UiTheme` (Bg, Panel, Accent, Blue, Slate, Lavender, dst.). Bayangan: `UiKit.SoftShadow` (3 lapis translusen) untuk panel, komponen `Shadow` untuk tombol |
| Satu font sans-serif: Roboto 18, rata kiri | `Resources/Fonts/Roboto-Regular.ttf` dan `Roboto-Bold.ttf` (Apache 2.0). `UiTheme.FontRegular/FontBold` membuat TMP Dynamic Font Asset saat runtime. `UiKit.Label` memaksa ukuran `UiTheme.FontPt = 18` (x skala aksesibilitas) dan `horizontalAlignment = Left`. Hierarki dibangun lewat bobot (bold), warna, dan posisi |
| Logo asli dipindah ke kiri atas | `UiKit.Brand` (ikon perisai + wordmark SIAGA BENCANA) dipasang di kiri atas pada Menu Utama, Persiapan, HUD, Pilih Level, dan Debrief. Splash Boot tetap besar di tengah (wordmark dikecualikan dari ukuran seragam) |

### Berkas yang diubah

- `UI/UiTheme.cs` (token, palet, font), `UI/UiKit.cs` (Label, IconImg, GlassPanel, SoftShadow, MakeButton, MenuButton, StatBar, GridScroll, Brand, PanelAt, TextIn)
- Ditulis ulang: `UI/HudScreen.cs`, `UI/PreparationScreen.cs`, `UI/MainMenuView.cs` (bagian `MainMenuView`; `MenuBubble` tetap)
- Disesuaikan agar konsisten (palet, font, ikon 64, teks rata kiri): `UI/Panels.cs`, `UI/MenuScreens.cs`, `UI/InGameOverlays.cs`, `UI/DebriefScreen.cs`, `UI/Bootstrap/ServiceBootstrap.cs`, `Gameplay/Level/MinimapCamera.cs` (warna latar denah)
- Aset baru: `Resources/Fonts/*` dan `Docs/Mockup/*`

### Tombol pengatur (jika ingin mengubah)

`UiTheme.UniformFont = false` mengembalikan ukuran teks per elemen dan perataan lama. `UiTheme.UniformIcons = false` mengembalikan ukuran ikon per elemen. `UiTheme.FontPt` dan `IconPx` adalah satu-satunya angka yang perlu diubah untuk skala global.

### Catatan desain yang perlu diketahui

- **Semua teks 18 pt** (termasuk timer dan skor) sesuai spesifikasi. Timer dan skor dibedakan dengan bold, warna, dan ikon 64 px. Jika terasa kecil, naikkan `FontPt` atau pakai pengaturan Ukuran Teks (Besar).
- Warna cerah tema lama (Accent, Warn, Gold, dst.) yang dipakai sebagai warna teks otomatis dipetakan ke varian gelap oleh `UiTheme.ForText` agar kontras di atas panel pastel. Putih dipetakan ke teks gelap.
- Layar yang tidak ada di screenshot (Pilih Level, Ensiklopedia, Badge, Pengaturan, Keputusan, Jeda, Tas, Debrief) mendapat sistem desain yang sama dan penyesuaian posisi seperlunya, tetapi susunan dasarnya tidak diubah total.
- Latar mock-up HUD berasal dari screenshot asli (HUD lama dihapus dengan inpainting), sehingga sofa pada latar itu masih posisi lama.

## 2. Sofa Level 1

Pada `LevelLayouts.House()` sofa (2,6 x 0,9 m) berada di (10, 9), tepat di depan satu-satunya pintu keluar (x 8,85 sampai 10,15 pada dinding z = 10). Celah antara sofa dan dinding hanya 0,45 m, sedangkan pemain butuh sekitar 0,68 m (radius 0,3 m + skinWidth 0,04 m per sisi), sehingga level tidak dapat diselesaikan.

| Spesifikasi | Penerapan |
|---|---|
| Geser 0,8 m ke kanan | `SofaShiftRight = 0.8f` pada sumbu +X (kamera tanpa rotasi: +X = kanan layar) |
| Putar 15° searah jarum jam pada sumbu vertikal | `SofaYawDeg = 15f` (`Quaternion.Euler(0, +15, 0)`, searah jarum jam dari atas), pivot di titik tengah sofa |
| Kedalaman -10%, lebar dan tinggi tetap | `SofaDepthScale = 0.9f` (0,9 menjadi 0,81 m). Lebar 2,6 m dan tinggi tidak berubah. Tebal sandaran ikut proporsional (0,3 menjadi 0,27 m) |
| Tekstur, warna, material tetap | Warna `Palette.Terracotta` dan bevel tidak diubah |
| Alas tetap menapak lantai | Rotasi hanya pada sumbu Y dan titik acuan alas tetap di lantai |

`LevelBuilder.Sofa` kini menerima `yawDeg` dan membangun sofa sebagai satu objek induk `Sofa` (kolider ikut berputar).

**Hasil pemeriksaan geometri** (peta pembebasan 1 cm, termasuk dinding, meja kopi, rak, dan tanaman): celah bebas ke pintu naik dari **0,46 m** menjadi **0,80 m** (jamb pintu ke sudut sofa), cukup untuk pemain (0,68 m). Sofa tidak menyentuh tanaman (jarak sekitar 0,86 m) maupun rak (sekitar 0,94 m). Lihat `Docs/Mockup/Sofa_Level1_Sebelum_Sesudah.png`.

Catatan: sofa pada proyek ini dibangun dari kotak prosedural (dudukan dan sandaran), tanpa kaki kayu; tidak ada kaki yang perlu diperiksa. Game memakai kamera isometrik dari atas, bukan sudut pandang orang pertama, sehingga arah "kanan" mengikuti layar.

## 3. Status verifikasi

- Sintaks seluruh berkas `.cs` diperiksa dengan parser C# (tanpa error). Referensi simbol yang diubah ditelusuri manual.
- **Belum dikompilasi dan belum dimainkan di Unity** (proyek asli juga belum, lihat README). Hal yang perlu dicek pertama kali: Console bersih, font Roboto termuat (jika tidak, ada peringatan di Console dan UI memakai font TMP bawaan), tata letak pada 1920 x 1080 dan 1280 x 720, serta pemain dapat keluar lewat pintu depan di Level 1.
- `TMP_FontAsset.CreateFontAsset(Font)` dipakai untuk membuat font dinamis saat runtime. Jika versi paket TMP/UGUI-mu berbeda, alternatifnya membuat Font Asset lewat Window > TextMeshPro > Font Asset Creator dan menaruhnya di `Resources`.
