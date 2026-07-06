# Aplikasi Inventory Sederhana (VB.NET & MySQL)

Proyek ini adalah aplikasi manajemen inventaris barang berbasis desktop yang dibangun menggunakan **Visual Basic .NET** dan database **MySQL**. Aplikasi ini dirancang dengan arsitektur minimalis satu form (*multi-panel*) untuk memenuhi kebutuhan tugas/laporan praktikum.

## 🚀 Fitur Utama
* **Autentikasi Admin**: Sistem login cepat menggunakan kredensial *hardcoded* (Keamanan dasar tanpa database user).
* **Manajemen Master Barang**: Fitur CRUD (*Create, Read, Update, Delete*) terintegrasi untuk mendata kode, nama, kategori, dan stok barang.
* **Transaksi Barang Masuk**: Pencatatan pasokan masuk yang secara otomatis menambahkan jumlah stok pada master barang menggunakan database *Transaction* (ACID).
* **Transaksi Barang Keluar**: Pencatatan barang keluar dengan validasi proteksi agar pengeluaran tidak melebihi sisa stok yang tersedia di gudang.
* **Dashboard Real-Time**: Tampilan utama yang menyajikan 3 tabel informatif (*Live Data Grid*) untuk memantau stok terkini serta riwayat transaksi masuk/keluar sekaligus.

## 🛠️ Spesifikasi Teknologi
* **Bahasa Pemrograman**: Visual Basic .NET (VB.NET)
* **Framework**: .NET Framework (Windows Forms)
* **Database**: MySQL (XAMPP / phpMyAdmin)
* **Library Konektor**: `MySql.Data` via NuGet Package Manager

## 📦 Struktur Database (`db_inventory`)
Aplikasi ini bekerja menggunakan 3 tabel relasional dengan mesin penyimpanan **InnoDB** untuk mendukung hubungan *Foreign Key* (FK):
1. `tbl_barang` - Menyimpan data master komoditas/barang (Parent).
2. `tbl_barang_masuk` - Mencatat log pasokan masuk (Child - FK ke `tbl_barang`).
3. `tbl_barang_keluar` - Mencatat log pengeluaran barang (Child - FK ke `tbl_barang`).

## 🔧 Cara Menjalankan Proyek
1. **Persiapan Database**:
   * Aktifkan modul **Apache** dan **MySQL** pada XAMPP Control Panel.
   * Buka `localhost/phpmyadmin` di peramban Anda.
   * Buat database baru bernama `db_inventory`.
   * Impor atau eksekusi query pembuatan tabel yang berada di berkas dokumentasi SQL Anda.
2. **Menjalankan Aplikasi**:
   * Buka berkas solusi proyek (`.sln`) menggunakan **Visual Studio**.
   * Pastikan NuGet package `MySql.Data` sudah terpasang dan terestorasi dengan benar.
   * Tekan tombol **Start** (`F5`) untuk mengompilasi dan menjalankan program.
3. **Kredensial Login Akses**:
   * **Username**: `admin`
   * **Password**: `123`