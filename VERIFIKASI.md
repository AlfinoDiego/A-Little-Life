# Catatan verifikasi 0.1

## Hasil yang tersedia

- Uji .NET 8 terhadap Life.cs lulus 6.551 asersi. Cakupan meliputi perubahan kondisi, peluang kerja, kenaikan tingkat, kehilangan kontrak, janji, tagihan, konsistensi hubungan NPC selama 500 hari, rotasi musim, data rusak serta pemilihan tujuh epilog dari keadaan uji. Ini menguji fungsi logika dengan keadaan yang dikendalikan. Belum ada uji bermain penuh untuk setiap jalur.
- Kompilasi pembanding memakai kompiler .NET 8 dengan C# 9 dan pustaka referensi UnityEngine.Modules 2021.3.33. Life, World, CityGame, Activities dan Work lulus tanpa galat. Pengujian tersebut mengecualikan Atmosphere.cs dan Editor/Studio.cs karena memerlukan URP 17 dan Unity Editor. Referensi lama tidak menjamin kompatibilitas Unity 6.
- Pemeriksaan biner menemukan 53 model dengan total 113.592 verteks sebelum instansiasi dan 13 berkas WAV stereo 44,1 kHz. Musik berdurasi sekitar 20 menit 22 detik. Blender 4.3.2 membuka koleksi dan merender ilustrasi terpisah.
- Unity Editor, Play Mode, pengujian shader dan build seluler belum dijalankan. Tidak ada nilai visual atau angka FPS terukur di Unity. Belum ada pengujian termal, baterai, RAM, latensi sentuh, pemulihan simpan pada perangkat atau penandatanganan aplikasi. Tidak ada login, lisensi yang diaktifkan, atau publikasi ke layanan luar.

## Pemeriksaan setelah impor

1. Pastikan Console bersih dari galat kompilasi. Periksa Graphics Settings menggunakan SenjaURP dan SenjaRenderer dengan data post-processing URP. Jika ada masalah, jalankan menu persiapan kembali.
2. Dalam Play Mode, periksa tampilan judul, pergantian pilihan karakter, keterbacaan teks dan pencahayaan. Uji orientasi lanskap 16∶9 dan 20∶9 serta area aman pada ponsel bertakik.
3. Coba bergerak dan memutar kamera secara bersamaan. Dekati kafe dan selesaikan shift. Uji kekurangan energi, pekerjaan lepas, kerja harian dan pembayaran. Periksa ingatan warga setelah memilih tindakan sosial.
4. Pulang, beli perabot, pilih posisi kosong, adopsi hewan, tidur, lalu hentikan permainan dan buka kembali. Pastikan hari, uang, avatar dan isi kamar dipulihkan.
5. Pada perangkat fisik, uji malam hujan di dekat kafe dengan semua tingkat grafis. Bandingkan frame time, memori, panas dan daya selama minimal 15 menit. Sasaran awal 30 FPS untuk Rendah dan Sedang, 60 FPS untuk Tinggi jika perangkat mampu.
6. Periksa perubahan musim, rute festival, foto di folder data aplikasi, dan ketersediaan epilog. Uji jeda dan pemulihan aplikasi saat mini-game berlangsung.

## Rujukan teknis

Desain mengikuti dokumen A_LITTLE_LIFE_Game_Concept_Handoff.pdf, terutama halaman 2–8. Proyek sumber dibuat di luar Unity Editor sesuai pilihan pengguna.

Panduan Unity yang ditinjau meliputi using-unity, new-unity-project, unity-cli, unity-package-management, craft-game-floors, create-ui, urp-postprocessing dan optimize-audio. Referensi pendamping mencakup visual-baseline, checklist, common-mistakes, art-direction, scene-lighting, toon-shading, camera-rigs, placeholder-assets, character-motion, playable-loop, game-feel, vfx, game-audio, game-shell dan visual-scorecard.

Pemeriksaan API memakai kode sumber publik [UnityCsReference 6000.0](https://github.com/Unity-Technologies/UnityCsReference/tree/6000.0) untuk PanelSettings.cs, GraphicsManagers.bindings.cs dan BuildPipeline.bindings.cs. Untuk URP, acuan [Graphics 6000.0/staging](https://github.com/Unity-Technologies/Graphics/tree/6000.0/staging/Packages/com.unity.render-pipelines.universal) meliputi UniversalRenderPipelineAsset.cs, UniversalRendererData.cs, PostProcessData.cs, UniversalAdditionalCameraData.cs, Bloom.cs dan Tonemapping.cs. Versi staging dapat berbeda dari revisi paket yang diimpor.
