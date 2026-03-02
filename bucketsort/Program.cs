using System;
using System.Collections.Generic;
using System.Linq;

namespace bucketsort
{
    internal class Program
    {
        static void Main(string[] args)
        {
            var losowy = new Random();
            int n = 20;
            int[] tablica = new int[n];
            for (int i = 0; i < n; i++)
                tablica[i] = losowy.Next(-50, 101); 

            Console.WriteLine("Tablica przed sortowaniem:");
            WypiszTablice(tablica);

            int[] posortowana = SortowanieKubelkowe(tablica);

            Console.WriteLine("Tablica po sortowaniu:");
            WypiszTablice(posortowana);
        }

        static void WypiszTablice(int[] arr)
        {
            Console.WriteLine(string.Join(", ", arr));
        }

        static int[] SortowanieKubelkowe(int[] tablica)
        {
            if (tablica == null || tablica.Length <= 1)
                return tablica == null ? Array.Empty<int>() : (int[])tablica.Clone();

            int najmniejszy = tablica.Min();
            int najwiekszy = tablica.Max();

            if (najmniejszy == najwiekszy)
                return (int[])tablica.Clone();

            int liczbaKubełków = Math.Max(1, tablica.Length);
            var kubełki = new List<int>[liczbaKubełków];
            for (int i = 0; i < liczbaKubełków; i++)
                kubełki[i] = new List<int>();

            foreach (var v in tablica)
            {
                int idx = (int)((long)(v - najmniejszy) * (liczbaKubełków - 1) / (najwiekszy - najmniejszy));
                kubełki[idx].Add(v);
            }

            int[] wynik = new int[tablica.Length];
            int pozycja = 0;
            foreach (var kubełek in kubełki)
            {
                if (kubełek.Count > 1)
                    kubełek.Sort();
                foreach (var v in kubełek)
                    wynik[pozycja++] = v;
            }

            return wynik;
        }
    }
}
