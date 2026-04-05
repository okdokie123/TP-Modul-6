using System;
using System.Diagnostics;

namespace TP_MODUL6_103022400007
{
    public class SayaMusicTrack
    {
        private int id;
        private int playCount;
        private string title;

        public SayaMusicTrack(string title)
        {
            Debug.Assert(title != null, "Judul track tidak boleh null.");
            Debug.Assert(title.Length <= 100, "Judul track maksimal 100 karakter.");

            this.title = title;
            this.playCount = 0;

            Random rnd = new Random();
            this.id = rnd.Next(10000, 100000);
        }

        public void IncreasePlayCount(int count)
        {
            Debug.Assert(count <= 10000000, "Input maksimal 10.000.000.");

            try
            {
                checked
                {
                    this.playCount += count;
                }
            }
            catch (OverflowException)
            {
                Console.WriteLine($"\n[ERROR] Penambahan gagal: Melebihi batas maksimum integer (Overflow) pada lagu '{this.title}'.");
            }
        }

        public void PrintTrackDetails()
        {
            Console.WriteLine($"ID: {this.id} | Title: {this.title} | Play Count: {this.playCount}");
        }
    }
    class Program
    {
        static void Main(string[] args)
        {
            Console.WriteLine("=== PENGUJIAN NORMAL ===");
            SayaMusicTrack track1 = new SayaMusicTrack("Lagu Santai");
            track1.IncreasePlayCount(500000);
            track1.PrintTrackDetails();

            Console.WriteLine("\n=== PENGUJIAN EXCEPTION OVERFLOW ===");
            SayaMusicTrack track2 = new SayaMusicTrack("Lagu Overflow");

            for (int i = 0; i < 220; i++)
            {
                track2.IncreasePlayCount(10000000);
            }
            track2.PrintTrackDetails();

            Console.ReadLine();
        }
    }
}