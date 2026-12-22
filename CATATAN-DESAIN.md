# A LITTLE LIFE — Living Your Own Story

Catatan untuk melanjutkan desain setelah prototipe Android 0.2.0. Arahan ini belum semuanya diterapkan. Rujukan utama adalah PDF A_LITTLE_LIFE_Game_Concept_Handoff dan gambar “City Map – Season 1” yang dikirim pemain dalam percakapan.

## Arah proyek

Simulasi kehidupan 3D di kota pesisir yang padat dan nyaman dijelajahi dengan berjalan kaki. Pemain bisa sukses, hidup sederhana, atau membangun relasi. Keputusan punya konsekuensi. Kota tetap terasa hidup saat pemain berdiri diam.

- Gunakan Blender untuk aset, rig, dan animasi, serta Unity 6 dengan URP untuk game. APK 0.2.0 sebelumnya memakai WebGL dalam WebView. Jangan mengganti engine lagi tanpa persetujuan.
- Prioritaskan Android offline, kontrol sentuh, APK langsung, dan gambar gameplay aktual. Target awal sekitar 200 MB. Ukuran lebih besar masih usulan. Uji performa pada perangkat nyata, dengan sasaran 30 FPS stabil dan opsi 60 FPS.
- Static Shift Racing menjadi referensi suasana, detail jalan, cahaya dan keluwesan gerak. Pertahankan identitas visual orisinal, bentuk bangunan yang beragam, dan gaya semi-realistis. Pemain tetap pejalan kaki dan bisa naik bus sebagai penumpang.

## Prioritas perbaikan dari pemain

1. Ikuti susunan gambar peta. Bundaran air mancur di tengah, bakery dan cinema di kiri, minimarket di kiri bawah, bookstore dan flower shop di kanan tengah. Residential dan gang kos di belakang. City Apartment di kanan atas. Café Street, Seaside Apartment, Opera House, dermaga dan jalur tepi laut mengikuti garis pantai.
2. Gang kecil benar-benar bisa dimasuki dan dilalui. Tambahkan tempat sampah, pipa, kabel, tangga darurat, genangan, kucing dan cahaya redup. Jaga keterbacaan jalur dan sediakan ruang untuk kamera.
3. Bus dan kendaraan terus melaju ke jalan penghubung yang tidak bisa dimasuki pemain. Hilangkan kendaraan setelah keluar dari pandangan. Hindari putar balik aneh dan kendaraan menembus pagar pantai.
4. NPC menghindari satu sama lain, pemain, kendaraan dan rintangan. Sediakan antrean, penyeberangan, jadwal, serta kursi yang bisa terisi.
5. Kamera bebas 360° di luar dan di dalam. Gerakan maju mengikuti arah pandang horizontal seperti kontrol Minecraft. Hindari kamera menembus tembok. Uji rotasi, gerak diagonal, dan ruang sempit. Sediakan pengaturan sensitivitas.
6. Minimap di kanan atas, joystick kiri, aksi sesuai konteks di kanan. HUD ringkas dan bisa memudar. Interaksi toko dilakukan langsung di kasir, mulai dari pilihan barang dan jumlah sampai pembayaran, struk, dan isi tas.

## Interior dan suasana

Setiap tempat punya denah, ukuran, fungsi, perabot, dinding, pintu dan plafon lengkap. Jendela menunjukkan dunia luar yang konsisten dengan posisi, arah, dan lantai bangunan. Dari sisi laut terlihat kapal dan dermaga, dari sisi jalan terlihat lalu lintas dan pejalan kaki. Waktu, hujan, cahaya dan suara dari luar tetap sinkron. Suara meredup di dalam ruangan.

- Café Street punya area teras, sofa, meja dan kursi tepi jendela. Pilih kursi kosong untuk duduk, makan, minum, membaca atau membuka HP. Bakery punya etalase, oven, dapur dan kasir. Buat toko buku, minimarket, bioskop dan opera dengan aktivitas khas masing-masing.
- Kos, rumah, City Apartment, Seaside Apartment, apartemen VIP dan mansion punya perbedaan ruang dan fasilitas. Survei unit, pilih lantai dan pemandangan. Dekorasi bebas dengan geser, putar, simpan, jual, serta ganti lampu, lantai dan warna dinding.
- Haluskan transisi jalan, lari, belok dan duduk. Tambahkan gestur, pijakan kaki yang sesuai permukaan, animasi memegang benda, efek angin dan payung. Hidupkan siklus harian lewat arus pekerja, jam buka toko, cuaca, lampu, pantulan jalan basah, audio spasial dan musik lo-fi.

## Waktu, pekerjaan dan ekonomi

Hari singkat, progres ekonomi bertahap. Batasi pekerjaan tetap per hari, termasuk jika berganti profesi. Freelance boleh berulang dengan upah kecil, biaya waktu dan energi, serta risiko gagal. Pekerjaan punya persyaratan, keterampilan, target, promosi, peringatan dan kemungkinan PHK. Seimbangkan sewa, tagihan, makanan, transportasi, kesehatan dan harga properti. VIP tetap memerlukan usaha.

Angka awal untuk diuji adalah 12 menit nyata per hari, 30 hari per bulan, satu shift 8 jam per hari kerja, dua hari libur per minggu, Rp150–450 ribu per shift dan Rp10–50 ribu per proyek lepas. Percepat waktu saat tidur dan bekerja otomatis. Hentikan waktu saat game ditutup. Angka ini masih bisa disesuaikan setelah uji permainan.

Uang tunai berisiko dicopet di keramaian, dijambret atau dirampok di lokasi rawan. Simpanan bank terlindung dari pencurian fisik. Kemalingan rumah terkait keamanan pintu. Beri peringatan, cara menghindar, kesempatan melapor dan pemulihan yang adil.

## Ide pengembangan lanjutan

- NPC punya ingatan, sifat, pekerjaan, rutinitas dan hubungan yang berkembang. Kondisi fisik, stres, reputasi dan keputusan sosial memengaruhi peluang.
- Smartphone untuk peta, bank, pekerjaan, properti, chat, media sosial, kamera, musik, cuaca, berita, kalender, pasar barang bekas dan layanan darurat.
- Kegiatan santai, hewan, festival, perubahan bisnis, pembangunan dan kejadian kota. Jaga keseimbangan antara tantangan ekonomi dan waktu untuk menikmati kota.
- Fitur Memories menyimpan momen penting seperti gaji pertama, pindah ke apartemen, hubungan dan usaha. Tampilkan album serta rangkuman perjalanan hidup di akhir tahun.

## Adegan untuk menguji pengalaman bermain

Pulang kerja saat gerimis, turun dari bus, beli roti di kasir, lewat gang kecil, naik lift ke Seaside Apartment, buka balkon dan nikmati pemandangan laut sambil mendengarkan musik. Uji kesinambungan kamera, aktivitas NPC, transaksi, suasana jalan, arah pemandangan, dan penyimpanan progres sepanjang perjalanan.
