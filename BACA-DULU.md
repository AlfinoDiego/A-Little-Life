# A LITTLE LIFE
### Living Your Own Story  ·  Prototipe 0.1  ·  Bahasa Indonesia

Ini proyek sumber Unity 6 URP. Ekstrak seluruh ZIP sebelum membuka folder **A-Little-Life** di Unity Hub. Gambar pratinjau menggunakan model yang sama di Blender. Pencahayaan, sudut kamera, pantulan, dan posisi figuran di dalam Unity akan berbeda.

## Memulai

1. Pasang **Unity 6000.0.40f1** melalui Unity Hub. Versi patch lebih baru dari seri 6000.0 LTS juga bisa dicoba pada salinan proyek. Untuk Android, tambahkan Android Build Support, Android SDK & NDK Tools, dan OpenJDK. Untuk iOS, tambahkan iOS Build Support.
2. Di Unity Hub pilih **Projects → Add → Add project from disk** dan pilih folder yang berisi Assets, Packages, dan ProjectSettings. Izinkan Unity mengunduh paket URP 17.0.3 dan dependensinya. Impor pertama juga mengonversi berkas musik WAV. Sisakan beberapa GB untuk Editor dan cache.
3. Setelah kompilasi selesai, periksa **Console**. Menu **A Little Life → 1 Siapkan proyek** membuat aset pipeline dan renderer serta menetapkan scene awal. Ini dijalankan otomatis pada impor pertama. Jalankan lagi dari menu jika konfigurasi belum terbentuk.
4. Buka **Assets/Scenes/Sudirman.unity**, pilih **Game** dengan rasio 16∶9 mendatar, lalu tekan **Play**. Sebelum Play, scene hanya berisi objek A Little Life. Kelas CityGame membangun dunia saat permainan dimulai. Pilih **Cerita baru**, atur karakter, lalu pilih **Mulai di Sudirman**.
5. Jika masukan tidak terbaca setelah migrasi pengaturan, cek **Edit → Project Settings → Player → Active Input Handling**. Pilih Input Manager (Old) atau Both lalu mulai ulang Editor bila diminta.

## Lima menit pertama

| Tujuan | Langkah |
|---|---|
| Berjalan | Geser ibu jari di kiri bawah. Usap kanan untuk kamera. Gunakan tombol Lari. Di komputer gunakan WASD, Shift, panah kiri dan kanan atau seret tombol kanan mouse. |
| Mencari kafe | Ikuti panah kiri atas ke Kopi Riviera. Tombol kanan bawah berubah mengikuti lokasi. Tekan tombol itu atau E. Buka Peta dengan M. |
| Pesanan pertama | Di kafe pilih Kerja, Barista, lalu Lamar & ganti kontrak. Ambil shift aktif, ikuti urutan pesanan dan perhatikan batas waktu. Lewat Ponsel atau P, coba proyek lepas dari lokasi lain. |
| Berkenalan | Buka Ponsel → Pesan. Sapa warga, pilih arah ke lokasi mereka atau undang teman di kafe setelah kedekatan mencapai 10. Hadiah dan kencan memerlukan pertemuan langsung. |
| Pulang | Pilih Kondisi → Arah pulang. Dekati Kos Sari, pilih Masuk ke rumah dan buka tombol Di rumah untuk tidur, mandi, memasak atau menata perabot. |
| Mengelola uang | 1k berarti Rp 1.000. Sewa kos, listrik dan internet awal 75k tiap tiga hari. Biaya dibayar dari tunai. Gunakan Bank untuk menyimpan atau menarik uang. Kerja harian tetap tersedia saat gagal kerja. |
| Menutup cerita | Setiap tujuh hari terjadi pergantian musim. Kunjungi festival dan temukan empat kartu pos. Mulai hari ke-15 pilih Kalender untuk membaca epilog. Kamu bisa melanjutkan permainan sesudahnya. |

Jam berjalan satu menit per detik saat menjelajah. Menu menjeda jam, aktivitas tertentu menambah waktu, dan batas waktu mini-game berjalan sendiri. Tidak ada progres saat aplikasi ditutup. Simpan lokal dilakukan setelah aksi, tiap 20 detik saat berjalan dan saat aplikasi dijeda. Berkas sudirman.json dan salinan .bak berada di Application.persistentDataPath. Foto tersimpan di folder data aplikasi. Foto tidak otomatis masuk galeri.

## Membuat aplikasi

- **Android** — Di File → Build Profiles tambahkan profil Android dan pilih Switch Platform. Setelah impor ulang, pilih **A Little Life → 2 Build Android APK**. Target awal ARM64, IL2CPP, minimum Android 8.0. Hasil uji lokal berada di Builds/A-Little-Life.apk. Untuk distribusi gunakan identitas paket dan kunci penandatanganan milik sendiri.
- **iOS** — Aktifkan profil iOS dan pilih **A Little Life → 3 Ekspor iOS**. Buka proyek Builds/iOS pada Mac dengan Xcode. Gunakan tim dan sertifikat Apple sendiri untuk memasang pada perangkat.
- Arsip berisi master musik stereo tanpa kompresi. Saat impor, skrip Editor mengatur lagu menjadi streaming Vorbis. Ukuran APK, IPA, dan folder Library akan berbeda dari ZIP.

## Cakupan prototipe

| Sistem | Yang tersedia |
|---|---|
| Kota | Satu koridor metropolitan, 19 tujuan, taman, tepi air, gang, atap, lalu lintas nonpemain, pejalan kaki, jam, hujan, kabut, salju dan pohon empat musim. |
| Karakter | Presentasi, warna kulit, gaya dan warna rambut, mata, tinggi, jaket, sepatu, aksesori, detail warna pakaian. Enam indikator memengaruhi kegiatan. |
| Karier | Barista, pembuat roti, desainer grafis, programmer, fotografer, kreator konten dan editor video. Shift atau proyek, tugas berbasis urutan, aritmetika atau ketepatan saat memotret, simulasi peluang, latihan, alat kerja, reputasi, peringatan, PHK, usaha dan pemasukan harian. |
| Hunian | Kos, rumah, apartemen dan vila memakai satu tata ruang dasar dengan variasi lebar dan warna. Ada 17 perabot, 12 posisi penempatan, penjualan dan adopsi tiga hewan. |
| Warga | 12 profil dengan jadwal, pekerjaan, tabungan simulasi, suasana hati, pertemanan, perubahan hubungan, kepindahan, ingatan interaksi terakhir, dan janji antar paket. |
| Ponsel | Karier, pesan, bank, belanja, kalender, kabar kota, jejaring lokal, hewan, peta, radio dan pengaturan grafis. Tujuh epilog memakai riwayat permainan. |

**Batas versi ini** — Visual berupa 3D low-poly. Refleksi jalan memakai pola shader. Banyak tujuan memakai menu aktivitas di luar toko. Ruang dalam yang bisa dijelajahi terbatas pada hunian. Pergerakan dan batas area memakai aturan posisi sederhana. Kendaraan serta beberapa properti dapat ditembus. NPC memakai jadwal dan aturan sederhana, dialog tertulis, serta animasi prosedural. Lima profesi berbagi mekanik urutan dengan materi tugas berbeda. VIP lokal dapat dibuka gratis. Tidak ada iklan, transaksi, layanan daring, akun, transportasi penumpang atau DLC aktif. Pengujian perangkat, penyeimbangan jangka panjang, kelengkapan aset produksi, dan validasi untuk toko aplikasi masih diperlukan.

## Berkas sumber dan pengujian

- **SourceArt/Sudirman.blend** berisi koleksi model Blender 4.3. **models.py** dan **streets.py** membentuk mesh serta menulis format biner warna per sisi ke Assets/Resources/Models. Pengeditan manual pada .blend tidak otomatis mengubah .bytes. Untuk regenerasi jalankan `blender -b -P SourceArt/models.py` dari akar proyek. Cadangkan perubahan Blender dahulu karena generator menulis ulang koleksi.
- **SourceArt/score.py** menyintesis delapan lagu dan efek bunyi dengan Python, NumPy dan SciPy. Tidak diperlukan untuk bermain. Font DejaVu Sans didistribusikan dengan lisensi di Font-LICENSE.txt.
- **Tests/Simulation.csproj** menguji simulasi murni dengan `dotnet run --project Tests/Simulation.csproj` pada .NET 8. **Tests/assets.py** memeriksa integritas model dan WAV menggunakan `python Tests/assets.py`.
- **VERIFIKASI.md** menjelaskan batas pengujian, referensi, dan daftar pemeriksaan setelah impor.
