using System;
using System.Collections.Generic;

namespace modul5_103082400026
{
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
            inputDates.Add(DateTime.Now);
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
            SimpleDataBase<int> db = new SimpleDataBase<int>();

            // Menambahkan 3 data dari 2 angka NIM 103082400026
            db.AddNewData(10);
            db.AddNewData(30);
            db.AddNewData(82);

            // untuk mencetak semua data
            db.PrintAllData();

            Console.WriteLine("\nTekan Enter untuk keluar...");
            Console.ReadLine();
        }
    }
}