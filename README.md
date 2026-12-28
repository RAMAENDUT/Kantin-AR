# Kantin AR

Kantin AR adalah aplikasi augmented reality untuk melihat model 3D kantin dua lantai dan mencari informasi warung serta menu.

## Fitur

- Menampilkan model kantin lantai 1 dan 2.
- Mencari warung berdasarkan nama, makanan, atau minuman.
- Memfilter daftar berdasarkan lantai dan menyorot warung yang dipilih.
- Memutar, menggeser, dan mengubah ukuran model dalam mode bebas.

## Persyaratan

- Unity Editor **6000.0.85f1** (Unity 6).
- Git untuk mengambil source code.
- Vuforia Engine **11.4.4**.
- Untuk menjalankan AR di perangkat: ponsel Android yang didukung Vuforia, izin kamera, dan Android Build Support (SDK, NDK, dan OpenJDK) dari Unity Hub.

## Menyiapkan dan menjalankan

1. Clone repository:

   ```powershell
   git clone https://github.com/RAMAENDUT/Kantin-AR.git
   cd Kantin-AR
   ```

2. **Pasang Vuforia Engine 11.4.4.** Proyek merujuk paket lokal bernama `Packages/com.ptc.vuforia.engine-11.4.4.tgz`. Paket tersebut tidak disimpan di repository; dapatkan melalui kanal resmi Vuforia dan letakkan di path tersebut. Pastikan penggunaan dan distribusinya mengikuti lisensi Vuforia.
3. Buka folder hasil clone melalui Unity Hub menggunakan Unity Editor **6000.0.85f1**. Tunggu Unity menyelesaikan import asset dan resolusi package.
4. Masukkan license key Vuforia milik Anda melalui konfigurasi Vuforia di Unity. File konfigurasi lokal yang memuat key tidak disertakan dalam repository.
5. Buka scene `Assets/Scenes/Scene_MainMenu.unity`, lalu tekan **Play** untuk mencoba di Editor. Pengujian AR sesungguhnya memerlukan perangkat dan kamera yang didukung Vuforia.

## Build Android

1. Di Unity Hub, pastikan modul **Android Build Support**, **Android SDK & NDK Tools**, dan **OpenJDK** terpasang.
2. Di Unity, pilih **File > Build Profiles**, pilih Android, lalu aktifkan platform jika diminta.
3. Pastikan `Assets/Scenes/Scene_MainMenu.unity` menjadi scene pertama yang aktif di daftar scene build.
4. Atur Android application identifier/package name milik aplikasi di Player Settings, lalu build dan pasang APK pada perangkat yang didukung.

## Kredit

- Model dan asset 3D kantin: **[Rifaldi Abyansyah](https://github.com/Sifalrei)**

## Mengunggah perubahan

Repository GitHub ini masih kosong. Repository lokal pada folder project ini sudah diinisialisasi dengan branch `main` dan remote `origin` mengarah ke URL GitHub di atas. Dari PowerShell, jalankan perintah berikut di folder project. Periksa daftar file sebelum commit untuk memastikan file lokal dan konfigurasi rahasia tidak ikut terunggah.

```powershell
git remote -v
git status --short
git check-ignore -v Assets/Resources/VuforiaConfiguration.asset Packages/com.ptc.vuforia.engine-11.4.4.tgz
git add .
git status --short
git commit -m "Add Kantin AR Unity project"
git push -u origin main
```

`git status --short` menampilkan perubahan yang akan di-commit; pastikan daftar tersebut tidak memuat file key atau file hasil generate Unity. `git check-ignore` memastikan konfigurasi Vuforia dan paket lokal dikecualikan. Untuk menyiapkan salinan project lain yang belum memiliki Git, jalankan `git init -b main` dan tambahkan remote `origin` sebelum langkah di atas.
