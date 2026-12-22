# Verifikasi Riviera 0.3.0

Proyek sumber ditargetkan ke Unity 6000.0.40f1, Universal RP 17.0.3 dan Android ARM64. APK 0.2.0 dari port offline merupakan rilis sebelumnya. Tidak ada APK Unity baru dari mesin ini.

## Hasil

- Blender 4.3.2 mengekspor model tambahan ke Assets/Resources/Models dan menyimpan SourceArt/Riviera.blend. Total koleksi 79 mesh termasuk aset lama. Model baru meliputi fasad, atap, air mancur, tempat duduk, tangga darurat, kendaraan, lengan atas dan lengan bawah. Kamera dan lampu pratinjau Blender disiapkan secara terpisah dari URP.
- SourceArt/district.py membentuk 7.037 sel jalan kaki, 112 bidang batas dan jalur ke 23 tempat. Tests/Riviera.py memeriksa 529 pasangan lokasi termasuk titik awal sama dengan akhir, lintasan lurus dari ujung ke ujung gang, 17 bangunan dengan akses keluar dan area tengah, dan jarak ke 73 posisi kursi. Ini uji statis. Karakter yang bergerak dan tata perabot setelah diubah memerlukan uji terpisah.
- Tests/Check.cs pada .NET 8 menghasilkan 6.586 asersi lulus. Cakupan termasuk 500 hari simulasi, promosi dan PHK, batas shift termasuk 16.00–00.00, kerja lepas, transaksi, kebutuhan, penyimpanan nilai uang, tunggakan, laporan polisi serta tujuh epilog.
- Kompilasi pembanding C# 9 dengan referensi UnityEngine.Modules 2021.3.33 menghasilkan nol galat dan peringatan. Pemeriksaan ini tidak mencakup Atmosphere.cs, skrip Editor, HLSL dan API URP. Impor paket, gameplay, frame rate, suhu perangkat, serta APK belum diverifikasi menggunakan Editor atau perangkat.
- Unity CLI 1.4.0 menyatakan tidak ada Editor terpasang. Rencana pemasangan 6000.0.40f1 dan Android dengan modul turunan memerlukan unduhan 6.577.566.966 byte. Ruang kosong saat pemeriksaan sekitar 3,3 GiB. Tidak ada lisensi aktif terverifikasi. Panduan yang digunakan adalah using-unity/SKILL.md, unity-cli.md, common-workflows.md dan editors-install.md.
- Tests/Package.py memeriksa nama aset, metadata GUID, dan kecocokan SHA-256 setiap aset setelah pengemasan. Pemeriksaan arsip tidak menggantikan uji impor di Editor.

## Uji penerimaan berikutnya di Editor

1. Periksa Console dan render material Pesisir, Contact, Gerimis, Papan dan Sudirman di perangkat Android. Periksa visibilitas sisi model, permukaan dan penanda toko.
2. Periksa bergerak maju sambil melakukan putaran penuh kamera, di Gang Melati, di belakang furnitur, dan dekat pintu. Uji perubahan sudut kamera di dinding, sprint, perpindahan kamera orang pertama serta dua sentuhan bersamaan.
3. Ikuti seluruh jadwal lalu lintas dari pukul 06.00 hingga jam sibuk. Periksa antrean saat NPC berpapasan, gerakan bus di sekitar air mancur, dan hilangnya kendaraan di balik portal.
4. Periksa transaksi gagal, struk, kursi terisi dan berdiri dari kursi. Atur ulang furnitur, coba simpan saat bertabrakan, pindah lantai, lihat arah jendela dan buka ulang penyimpanan. Periksa kamera dalam mode dekorasi.
5. Jalankan uji Play Mode, build Android dan instal pada perangkat. Verifikasi ukuran hasil, jeda, audio, sentuhan, performa, konsumsi RAM dan pemulihan data.
