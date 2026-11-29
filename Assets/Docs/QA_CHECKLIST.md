# Checklist QA (GDD 14.3)

- [ ] Fungsional: gerak, lari, merunduk, interaksi, tas, keputusan, skor, menang/kalah, simpan/muat
- [ ] Setiap level L1-L7 dapat diselesaikan dari Persiapan sampai Debrief
- [ ] Database: progres tersimpan setelah game ditutup dan dibuka lagi (`siaga_save.json` di persistentDataPath)
- [ ] Unlock: L2 terbuka setelah L1 >= 1 bintang; Chapter 2 setelah total 6 bintang; mode Realistis setelah semua level MVP
- [ ] UI: semua layar dapat dinavigasi, teks tidak terpotong, ukuran teks Kecil/Normal/Besar
- [ ] Aksesibilitas: getaran kamera dan efek layar dapat dimatikan; penanda memakai ikon + warna
- [ ] Performa: 60 FPS PC menengah, muat level < 10 dtk, NPC <= 15
- [ ] Air tampak benar (URP Depth/Opaque Texture aktif), senter bekerja di L7
- [ ] Konten edukasi diverifikasi terhadap BNPB/BMKG
- [ ] Build Windows berjalan di komputer tanpa Unity
- [ ] Console bersih dari error pada alur utama
- [ ] Revisi UI: Persiapan, HUD, dan Menu Utama sesuai grid 12 px; ikon seragam 64 px; teks Roboto 18 rata kiri tidak terpotong pada 1920x1080 dan 1280x720 (lihat `Docs/REVISI_UI_DAN_SOFA.md`)
- [ ] Revisi UI: label panjang (judul level 5-7, dilema, catatan edukasi Debrief) tidak keluar panel; skala teks Kecil/Normal/Besar tetap terbaca
- [ ] Revisi Level 1: pemain dapat berjalan dari ruang tamu menembus pintu depan tanpa tersangkut sofa; sofa tidak menembus lantai, meja kopi, tanaman, atau rak
