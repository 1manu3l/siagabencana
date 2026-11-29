# Celah GDD, keputusan, dan deviasi

Nomor merujuk komentar di kode.

| # | Celah / deviasi | Keputusan |
|---|---|---|
| 1 | Skor maksimum tidak didefinisikan | Max = 100 HP x2 + total poin NPC + jumlah keputusan x50 + bonus waktu maks + skor tas optimal (knapsack kapasitas 10) + bonus utilitas |
| 2 | Slow-motion "30%" ambigu | `timeScale = 0,3` selama 8 detik waktu nyata (config `decision`) |
| 3 | Panik tidak tersimpan di DB | Kolom tambahan `peak_panic` di `play_sessions` untuk badge Tenang Dalam Tekanan (puncak panik < 30%) |
| 4 | Tidak ada tabel pengaturan | `settings.json` terpisah, jumlah tabel tetap 17 |
| 5 | Kategori item bergantung konteks | `level_items.is_recommended` per level; kategori global dipakai untuk skor/evaluasi |
| 6 | `unlock_requirement` satu angka | Dipakai sebagai total bintang minimum; aturan "level sebelumnya >= 1 bintang" dari urutan `level_no` |
| 7 | Seeder "pertama kali" | Konten dibaca ulang dari JSON setiap peluncuran (idempoten); data pemain tidak tersentuh |
| 8 | Kursi roda di gedung bertingkat | NPC kursi roda hanya di L3 dan L4; di L4 diselesaikan lewat keputusan "tunggu di area aman dan lapor petugas" (`assistedRescues`). Perlu verifikasi pedoman BNPB |
| 9 | Waktu vs prinsip "keputusan, bukan refleks" | Bonus waktu kecil (maks 60) dan penuh bila sisa waktu >= 50% |
| 10 | Rumus beban tas | kecepatan x (1 - 0,04 x bobot), minimal 35% |
| 11 | L1 padat | Jeda pengantar 14 dtk, timer melambat selama keputusan |
| 12 | Asmdef | Core <- Data <- Gameplay <- UI; AudioManager di Core; bootstrap scene di UI |
| 13 | DOTween | Diganti `UiTween` buatan sendiri (tanpa dependensi pihak ketiga) |
| 14 | Glassmorphism blur / volumetric fog | Panel semi-transparan + tepi cahaya (tanpa blur sungguhan); kabut eksponensial URP sebagai pengganti volumetrik |
| 15 | Profil pemain | Satu profil lokal default, `password_hash` NULL |
| 16 | Aturan buka ensiklopedia | k level selesai pada satu bencana membuka k entri pertama; chapter tuntas membuka semuanya |
| 17 | `score_effect`, bonus utilitas, `timeBonusFullFraction` | Ditambahkan sebagai suku tambahan skor, semuanya di config |
| 18 | **SQLite** | Penyimpanan fisik memakai `siaga_save.json` (sqlite-net/native sqlite3 tidak dapat dibundel). Skema 17 tabel + Repository dipertahankan; ganti hanya `DatabaseManager` |
| 19 | **Cinemachine** | `CameraRig` buatan sendiri (follow, impulse shake, zoom keputusan), tanpa dependensi paket |
| 20 | **Audio Mixer snapshot** | Musik 3 lapisan adaptif dan SFX spasial dibuat prosedural; volume diatur lewat AudioManager |
| 21 | Aset 3D/audio | Seluruh model dibuat prosedural (kotak ber-bevel, karakter dari primitif) dan audio disintesis; ganti dengan aset nyata (lihat ASSET_LICENSES) untuk hasil lebih premium |
| 22 | Struktur folder | `Scripts/Gameplay/` membungkus modul gameplay agar satu asmdef |
| 23 | SSAO / volumetric / blur | Tidak diaktifkan otomatis. Opsional: tambah Renderer Feature SSAO di URP Renderer |
| 24 | Konten edukasi | Semua dilema dan ensiklopedia bertanda "perlu diverifikasi ulang" terhadap BNPB/BMKG/PVMBG |
