# Student Management System

**Antonius Andy Martono** · **5025241191** · **PBKK-C** · **Pertemuan 5**

Aplikasi desktop Windows untuk mengelola data mahasiswa. Formulir mengelola NIM, nama, jurusan, jenis kelamin, dan email. DataGrid menampilkan data dari SQL Server LocalDB, dengan pencarian berdasarkan NIM, nama, atau jurusan. Panel statistik menampilkan total mahasiswa serta jumlah per jurusan dan jenis kelamin.

## Teknologi dan arsitektur

| Komponen | Implementasi |
| --- | --- |
| View | [MainWindow.xaml](MainWindow.xaml) mendefinisikan formulir, DataGrid, pencarian, dan statistik menggunakan WPF pada .NET 8. |
| ViewModel | [StudentViewModel.cs](ViewModels/StudentViewModel.cs) mengelola formulir, baris terpilih, hasil pencarian, dan statistik. [RelayCommand.cs](ViewModels/RelayCommand.cs) menghubungkan tombol dengan aksi. |
| Model | [Student.cs](Models/Student.cs) merepresentasikan satu data mahasiswa. |
| Akses data | [StudentRepository.cs](Data/StudentRepository.cs) menjalankan kueri berparameter melalui ADO.NET dan `Microsoft.Data.SqlClient`. |
| Database | SQL Server LocalDB menyimpan data pada tabel `dbo.Students` di database `StudentDB`. Kolom `Id` adalah primary key yang dipakai saat update dan hapus. |

WPF data binding meneruskan input dari View ke ViewModel. Saat pengguna menjalankan sebuah aksi, ViewModel memanggil repository dan memperbarui koleksi yang ditampilkan di DataGrid.

## Cara menjalankan

1. Siapkan Windows, Visual Studio dengan workload **.NET desktop development**, .NET 8 SDK, dan SQL Server Express LocalDB.
2. Di Visual Studio, buka **View → SQL Server Object Explorer**. Hubungkan ke `(localdb)\MSSQLLocalDB` dengan **Windows Authentication**.
3. Klik kanan koneksi, pilih **New Query**, lalu jalankan seluruh isi [database.sql](database.sql). Skrip membuat `StudentDB` jika diperlukan. Saat tabel `dbo.Students` baru dibuat, skrip juga memasukkan empat data contoh. Menjalankan ulang skrip pada tabel yang sudah ada tidak menambah data contoh.
4. Buka [StudentManager.csproj](StudentManager.csproj), pulihkan paket NuGet jika diminta, lalu tekan **F5**. Setelah database siap, jalankan ulang aplikasi atau kosongkan pencarian dan klik **Cari** untuk memuat seluruh data.

## Demo aplikasi

### 1. Read

DataGrid menampilkan delapan baris dari database yang sudah berisi data saat demo. Panel **Total Mahasiswa** menunjukkan angka 8.

![DataGrid menampilkan delapan data mahasiswa](img/read.png)

### 2. Create

Isi formulir lalu klik **Simpan**. Pada tangkapan layar demo, baris yang disorot adalah **ANDI**, NIM **2310**, jurusan **Sistem Informasi**, dan jenis kelamin **Laki-laki**.

![Baris ANDI dengan NIM 2310 dan jurusan Sistem Informasi](img/create.png)

### 3. Update

Pilih baris untuk mengisi formulir, ubah kolom yang diperlukan, lalu klik **Update**. Pada demo, jurusan ANDI dengan NIM **2310** berubah menjadi **Informatika**.

![Jurusan ANDI setelah diperbarui menjadi Informatika](img/updated.png)

### 4. Search

Masukkan kata kunci lalu klik **Cari** atau tekan **Enter**. Kata kunci `andi` menghasilkan tiga baris di DataGrid, sementara total mahasiswa tetap **8**. Kosongkan kolom pencarian dan klik **Cari** untuk menampilkan seluruh data.

![Pencarian andi menampilkan tiga hasil dengan total keseluruhan delapan](img/search.png)

### 5. Delete

Pilih baris **ANDI** dengan NIM **2310**, lalu klik **Hapus**. Dengan pencarian `andi` masih aktif, hasil berkurang dari tiga menjadi dua baris dan **Total Mahasiswa** turun dari **8** menjadi **7**.

![Baris ANDI telah dihapus dan total mahasiswa turun menjadi tujuh](img/delete.png)

### Reset dan statistik

**Reset** mengosongkan NIM, nama, dan email, mengembalikan pilihan jurusan serta jenis kelamin ke nilai awal, dan mengaktifkan kembali mode **Simpan**. Statistik dihitung dari seluruh data mahasiswa dan diperbarui setelah perubahan tersimpan.

## Referensi

- Materi PBKK Pertemuan 5, *Studi Kasus WPF Student Management System*.
- [Student Manager — Salwa Nadia Maharani](https://salwanm.blogspot.com/2026/10/student-manager.html) dan [kode referensi](https://github.com/awokowkw/PBKK-C/tree/main/StudentManager).
