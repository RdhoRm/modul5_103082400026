using System;
using System.Collections.Generic;

namespace modul5_103082400026
{
    // Dari Branch terus implementasi-generic-method 
    public class Penjumlahan
    {
        public void JumlahTigaAngka<T>(T a, T b, T c)
        {
            dynamic angka1 = a;
            dynamic angka2 = b;
            dynamic angka3 = c;
            Console.WriteLine("Hasil Penjumlahan: " + (angka1 + angka2 + angka3));
        }
    }

    //  Dari Branch terus implementasi-generic-class
    public class SimpleDataBase<T>
    {
        private List<T> storedData;
        private List<DateTime> inputDates;

        public SimpleDataBase()
        {
            storedData = new List<T>();
            inputDates = new List<DateTime>();
        }

        public void AddNewData(T data)
        {
            storedData.Add(data);
            inputDates.Add(DateTime.Now); // Menyimpan waktu saat ini
        }

        public void PrintAllData()
        {
            for (int i = 0; i < storedData.Count; i++)
            {
                Console.WriteLine("Data " + (i + 1) + " berisi: " + storedData[i] +
                                  ", yang disimpan pada waktu UTC: " + inputDates[i]);
            }
        }
    }

    class Program
    {
        static void Main(string[] args)
        {
            // pemanggilan implementasi-generic-method
            Penjumlahan jumlah = new Penjumlahan();
            jumlah.JumlahTigaAngka<int>(10, 30, 82);

            Console.WriteLine(); // Jarak antar output

            // pemanggilan implementasi-generic-class
            SimpleDataBase<int> db = new SimpleDataBase<int>();
            db.AddNewData(10);
            db.AddNewData(30);
            db.AddNewData(82);
            db.PrintAllData();

            Console.WriteLine("\nTekan Enter untuk keluar...");
            Console.ReadLine();
        }
    }
}