# Season 1 · 0.4.0

## Android

Pilih satu APK. Versi utama berukuran 201.246.536 byte dengan sebagian besar audio WAV. Versi ringan berukuran 13.547.336 byte dan menggunakan musik OGG. Permainan dan model sama. Target Android 8 atau lebih baru, OpenGL ES 3.0 dan Android System WebView yang mendukung WebGL. Jalankan mendatar. Jika memperbarui versi 0.2, pasang langsung di atasnya agar penyimpanan lokal tetap ada. Hindari menghapus aplikasi atau datanya.

Paket id.studiosenja.alittlelife memiliki kode versi 4. Kedua APK lolos apksigner v2 dan v3, zipalign dan uji CRC. Sidik jari sertifikat sama dengan rilis 0.2. Pengujian halaman unduh lokal di Chromium menghasilkan berkas dengan SHA-256 yang cocok dengan keluaran build.

| APK | SHA-256 |
|---|---|
| Utama | e58f353d9b169d20c3342107c9b58924e59952b4dff16b8206d8c0d9de38d3e9 |
| Ringan | f92de2bbf1925a6873cd26a16c378c43b61cf11abef0aa12856c4b5a2766fc4f |

## Cakupan pemeriksaan

- Pengujian aset yang diekstrak dari APK memakai Chromium dengan SwiftShader. Uji versi utama memeriksa tampilan kota, peta, gang, apartemen dan toko. Pada versi ringan, pengujian mencakup joystick sentuh serta transaksi di toko roti, kursi, shift, freelance, gang, batas kota, dan dermaga. Belum ada pengujian pemasangan, migrasi progres, kinerja atau kestabilan pada HP fisik.
- Simulasi JavaScript selama 150 detik dengan karakter diam di lokasi awal menghasilkan delapan perlintasan bus melewati ujung rute. Jarak minimum antara pusat dua pejalan kaki 0,77 m. Hasil ini berlaku untuk satu skenario.
- Pemeriksaan geometri meliputi 529 pasangan titik termasuk asal sama dengan tujuan, 17 interior, 73 posisi duduk, serta kedua jalur kendaraan. Sebagian kursi dipakai pengunjung. Bentuk pantai, gang, arah jalan dan lokasi bangunan ditafsirkan dari sudut gambar, tanpa pengukuran persentase kemiripan.
- Proyek Unity lulus 6.586 asersi simulasi .NET dan kompilasi pembanding untuk logika permainan. Kompilasi ini mengecualikan Atmosphere.cs, shader dan kode Editor. Arsip .unitypackage memuat 122 entri yang diperiksa berdasarkan GUID dan hash berkas. Belum ada pengujian impor atau build Unity. Unity CLI memperkirakan unduhan 6.577.566.966 byte untuk Editor dan modul Android, melebihi kapasitas kosong mesin ini.

## Perbedaan antarrilis

APK menjalankan port WebGL lokal dalam Android WebView. Proyek Unity 6 URP dan port Android memakai geometri serta data navigasi Season 1 yang sama. Di APK, sewa dipotong dari tunai setiap tiga hari, dekorasi memakai 12 slot yang bisa diputar, dan apartemen memiliki lima pilihan lantai. Unity mempunyai sistem tagihan, dekorasi serta lantai tersendiri. Modul Android Build Support milik Unity tidak disertakan dalam berkas .unitypackage.

## Regenerasi data

Jalankan SourceArt/season.py dari proyek yang sudah menyertakan District.json dan model Blender. Setelah mengekspor ulang dengan Riviera.py, jalankan district.py untuk mengisi data interior sebelum menjalankan season.py. Skrip terakhir menyusun jalan, pantai, atap gedung pertunjukan, kapal, batas bangunan dan arah navigasi. Skrip juga menulis android/assets/models.js jika direktori port tersedia. Jalankan Tests/Riviera.py, Tests/transit.py dan Tests/assets.py untuk memeriksa hasilnya.
