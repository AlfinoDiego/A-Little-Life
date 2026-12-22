# A Little Life · Riviera 0.4.0

Sumber permainan 3D untuk Unity 6000.0.40f1, Universal Render Pipeline 17.0.3. Prototipe ini belum dijalankan di Unity Editor atau di HP. APK 0.4.0 yang tersedia memakai port Android WebGL dengan format simpan tersendiri. Lihat VERIFIKASI-0.4.md untuk perbedaan dan hasil pengujian. Petunjuk berikut berlaku untuk sumber Unity.

## Membuka sumber

- **Folder proyek lengkap** — Buka A-Little-Life dari Unity Hub. Tunggu pemulihan paket dan impor audio.
- **Berkas .unitypackage** — Buat proyek kosong dengan template Universal 3D pada Unity 6. Gunakan Assets → Import Package → Custom Package. Impor semuanya. Gunakan proyek kosong supaya nama aset, penetapan scene, dan pengaturan URP milik proyek lain tidak terganti. Di Edit → Project Settings → Player → Active Input Handling pilih Both atau Input Manager (Old). Mulai ulang bila diminta. Paket memuat berkas Assets. Skrip Blender, pengujian luar Editor dan ProjectSettings ada di folder proyek lengkap.
- Pastikan Console bersih. A Little Life → 1 Siapkan proyek menyiapkan pipeline, renderer dan scene jika belum tersedia. Buka Assets/Scenes/Sudirman.unity. Dunia dibuat oleh CityGame saat Play. Gunakan orientasi lanskap.

## Android

Pasang Android Build Support, SDK & NDK Tools dan OpenJDK untuk versi Editor yang sama. Di Build Profiles, pilih Android lalu Switch Platform. Sesudah impor, jalankan A Little Life → 2 Build Android APK. Hasil ada di Builds/A-Little-Life.apk. Sasaran ARM64 IL2CPP, API minimum 26. Kunci rilis tidak termasuk. Periksa package ID dan gunakan keystore yang cocok saat hendak memperbarui aplikasi dengan identitas yang sama. Jangan menghapus pemasangan lama tanpa mencadangkan progres.

Perintah batch dari akar proyek lengkap untuk Editor berlisensi pada Linux:

```sh
"$UNITY_EDITOR" -batchmode -quit -nographics -projectPath "$PWD" -buildTarget Android -executeMethod Senja.Studio.Android -logFile "$PWD/AndroidBuild.log"
```

Set UNITY_EDITOR ke lokasi executable Unity. Build melaporkan ukuran akhir. Audio master diputar dengan streaming PCM. Ukuran paket impor berbeda dari APK.

## Uji main

1. Mulai di depan Maison Roti. Pakai joystick kiri dan seret sisi kanan untuk kamera, atau WASD dan tombol panah di komputer. Tombol aksi atau E berubah menurut jarak. Ketuk minimap kanan atas atau tekan M untuk memilih tujuan. P membuka ponsel. Ada kamera orang pertama dan ketiga serta sensitivitas di Pengaturan.
2. Masuk ke toko roti, jalan ke tengah meja kasir, pilih produk dan jumlah, lalu bayar. Lihat struk, buka tas dan pilih makanan. Dekati kursi kosong, duduk, lalu bergerak untuk berdiri.
3. Ikuti peta ke Gang Melati di antara Cinema Luma dan Buku Sore. Jalan terus sampai jalan belakang. Uji putaran kamera di gang dan di ruang sempit. Amati lalu lintas di bundaran sampai kendaraan masuk terowongan.
4. Dari Ponsel, pilih Bank. Sisakan 85k tunai untuk bepergian. Risiko pencurian terkait keramaian, lokasi, waktu dan tunai. Laporan bisa dibuat hingga hari berikutnya. Tabungan terlindungi dari pencurian fisik. Kunci rumah sebelum keluar.
5. Satu hari berjalan dalam 12 menit tanpa menu. Batas satu shift untuk semua kontrak dan kerja harian berlaku Senin–Jumat. Mulai 06.00–16.00, durasi 8 jam. Proyek lepas 2 jam, tanpa batas jumlah harian, biaya energi dan waktu tetap berlaku. Tagihan 30 hari sekali dipotong dari tunai lalu bank.
6. Untuk dekorasi, buka Di rumah → Dekorasi, pilih perabot dan posisi awal, lalu buka kembali perabot milikmu dan pilih Atur posisi dan putar. Seret, putar dan simpan. Lantai 3–12 tersedia lewat lift di City Apartment dan Seaside Apartment.
7. Progres memakai sudirman.json dan cadangan .bak di Application.persistentDataPath. Menu menjeda waktu. Foto tersimpan secara lokal.

## Batas prototipe

- Arah seni orisinal dengan model bergaya dan tekstur prosedural. Cahaya malam dan permukaan basah memakai shader khusus. Gambar berawalan Riviera- adalah render inspeksi Blender, dengan kamera, pencahayaan dan figuran tersendiri. Tampilan URP serta FPS di perangkat belum diukur.
- Interior memiliki denah dasar yang diskalakan menurut ukuran bangunan dan penataan per jenis tempat. Beberapa fungsi ruang masih lewat menu. Perjalanan bus dilakukan dengan perpindahan waktu. Bioskop dan opera memakai aksi berwaktu. Warga memakai jadwal, penghindaran lokal dan peta rute diskret. VIP adalah opsi lokal tanpa pembayaran.
- Progres APK WebGL tidak dapat dipindahkan ke Unity secara otomatis. Cuaca, penerangan, lalu lintas, kamera, tata letak, aktor dan UI memerlukan uji Play Mode dan perangkat termasuk saat ramai. Tinjau VERIFIKASI.md untuk cakupan pengujian.
