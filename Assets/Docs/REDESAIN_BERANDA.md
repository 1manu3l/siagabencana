# Redesain Beranda (Main Menu)

## Lokasi file (semua di `Assets/_Project/Scripts/`)
| Yang ingin diubah | File |
|---|---|
| Susunan UI: judul, tagline, tombol, progres, bubble, footer, warna tombol | `UI/MainMenuView.cs` |
| Latar kota 3D, awan, mobil, kamera, pencahayaan, posisi maskot | `UI/Bootstrap/MenuDiorama.cs` |
| Bentuk tombol (bayangan, kilau, lencana ikon) | `UI/UiKit.cs` (`MenuButton`) |
| Model 3D Kak Siaga (helm, rompi, wajah, tas) | `Gameplay/Visual/CharacterFactory.cs` (`BuildKakSiaga`) |
| Ikon (Shield, Star, Medal, dll.) dan sprite | `UI/UiTheme.cs` |
| Pintu masuk scene | `UI/Bootstrap/ServiceBootstrap.cs` (`MainMenuBootstrap`) |

## Konstanta yang bisa disetel (`MenuDiorama.cs`, bagian atas)
- `MascotViewportX` (0,73): posisi horizontal maskot di layar (0 = kiri, 1 = kanan).
- `CamDistance` (6): makin kecil, maskot makin besar.
- `CamHeight`, `Fov`: tinggi dan lebar pandang kamera.

## Teks sapaan Kak Siaga
`UI/MainMenuView.cs`, array `Lines` di kelas `MenuBubble`.

## Catatan jujur
- Seluruh model 3D (kota dan Kak Siaga) dibuat prosedural dari bentuk dasar, bukan hasil modeling Blender. Hasilnya stylized dan berdepth, tetapi belum setara aset seniman. Untuk kualitas tertinggi, ganti `BuildKakSiaga()` dengan model FBX dari Blender (cukup ganti isi fungsi itu agar mengembalikan `CharacterRig`).
- Maskot 2D kecil di HUD (tips) dan Debrief masih versi lama (`KakSiagaView.cs`).
- Belum diuji di Unity; angka framing adalah perkiraan awal.
