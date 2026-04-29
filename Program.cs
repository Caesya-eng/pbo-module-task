using System;
using System.Collections.Generic;

namespace ProjectTokoSederhana
{
    // a. Kelas Produk
    public class Produk
    {
        public string Nama { get; set; }
        public double Harga { get; set; }

        public Produk(string nama, double harga)
        {
            Nama = nama;
            Harga = harga;
        }

        public virtual void InfoProduk()
        {
            Console.WriteLine($"Produk : {Nama}");
            Console.WriteLine($"Harga  : Rp{Harga}");
        }

        public virtual void Kategori()
        {
            Console.WriteLine("Kategori : Umum");
        }
    }

    // b. Elektronik
    public class Elektronik : Produk
    {
        public int Garansi { get; set; }

        public Elektronik(string nama, double harga, int garansi)
            : base(nama, harga)
        {
            Garansi = garansi;
        }

        public void CekGaransi()
        {
            Console.WriteLine($"Garansi tersedia {Garansi} bulan");
        }

        public override void Kategori()
        {
            Console.WriteLine("Kategori : Elektronik");
        }
    }

    // c. Makanan
    public class Makanan : Produk
    {
        public DateTime TanggalKadaluarsa { get; set; }

        public Makanan(string nama, double harga, DateTime tgl)
            : base(nama, harga)
        {
            TanggalKadaluarsa = tgl;
        }

        public void CekKadaluarsa()
        {
            Console.WriteLine($"Kadaluarsa : {TanggalKadaluarsa.ToShortDateString()}");
        }

        public override void Kategori()
        {
            Console.WriteLine("Kategori : Makanan");
        }
    }

    // d. Laptop
    public class Laptop : Elektronik
    {
        public Laptop(string nama, double harga, int garansi)
            : base(nama, harga, garansi) { }

        public void InstallSoftware()
        {
            Console.WriteLine($"Install aplikasi pada {Nama} berhasil.");
        }

        public override void Kategori()
        {
            Console.WriteLine("Kategori : Elektronik - Laptop");
        }
    }

    // d. HP
    public class HP : Elektronik
    {
        public HP(string nama, double harga, int garansi)
            : base(nama, harga, garansi) { }

        public void Telepon()
        {
            Console.WriteLine($"Melakukan panggilan dari {Nama}...");
        }

        public override void Kategori()
        {
            Console.WriteLine("Kategori : Elektronik - HP");
        }
    }

    // e. Snack
    public class Snack : Makanan
    {
        public Snack(string nama, double harga, DateTime tgl)
            : base(nama, harga, tgl) { }

        public void Makan()
        {
            Console.WriteLine($"{Nama} sedang dimakan.");
        }

        public override void Kategori()
        {
            Console.WriteLine("Kategori : Makanan - Snack");
        }
    }

    // e. Minuman
    public class Minuman : Makanan
    {
        public Minuman(string nama, double harga, DateTime tgl)
            : base(nama, harga, tgl) { }

        public void Dinginkan()
        {
            Console.WriteLine($"{Nama} sedang didinginkan.");
        }

        public override void Kategori()
        {
            Console.WriteLine("Kategori : Makanan - Minuman");
        }
    }

    // f. Toko
    public class Toko
    {
        private List<Produk> daftar = new List<Produk>();

        public void TambahProduk(Produk produk)
        {
            daftar.Add(produk);
        }

        public void DaftarProduk()
        {
            Console.WriteLine("\n=== DATA PRODUK ===");
            foreach (var item in daftar)
            {
                item.InfoProduk();
                item.Kategori();
                Console.WriteLine("------------------");
            }
        }
    }

    class Program
    {
        static void Main(string[] args)
        {
            // a. objek toko
            Toko toko = new Toko();

            // b. buat produk
            Laptop l1 = new Laptop("Lenovo Legion", 18000000, 24);
            HP h1 = new HP("Samsung S23", 12000000, 12);
            Snack s1 = new Snack("Qtela", 8000, DateTime.Now.AddMonths(5));
            Minuman m1 = new Minuman("Sprite", 7000, DateTime.Now.AddMonths(3));

            // c. tambah ke toko
            toko.TambahProduk(l1);
            toko.TambahProduk(h1);
            toko.TambahProduk(s1);
            toko.TambahProduk(m1);

            // d. tampilkan
            toko.DaftarProduk();

            // e. polymorphism
            Console.WriteLine("\n=== POLYMORPHISM ===");
            Produk p = new HP("iPhone 13", 13000000, 12);
            p.Kategori();

            // f. method khusus
            Console.WriteLine("\n=== METHOD KHUSUS ===");
            l1.InstallSoftware();
            h1.Telepon();
            s1.Makan();
            m1.Dinginkan();

            Console.ReadLine();
        }
    }
}