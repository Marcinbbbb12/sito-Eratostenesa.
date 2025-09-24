using System;
using System.Collections.Generic;

namespace SitoEratostenesaApp
{
    internal class Program
    {
        static void Main(string[] args)
        {
            Console.Write("Podaj górną granicę przedziału: ");
            int n = int.Parse(Console.ReadLine());

            var primes = SitoEratostenesa(n);

            Console.WriteLine($"Liczby pierwsze z przedziału 0–{n}:");
            Console.WriteLine(string.Join(", ", primes));

            Console.WriteLine("\nNaciśnij dowolny klawisz, aby zakończyć...");
            Console.ReadKey();
        }

        static List<int> SitoEratostenesa(int n)
        {
            if (n < 2) return new List<int>();

            bool[] isPrime = new bool[n + 1];
            for (int i = 2; i <= n; i++)
            {
                isPrime[i] = true;
            }

            for (int i = 2; i * i <= n; i++)
            {
                if (isPrime[i])
                {
                    for (int j = i * i; j <= n; j += i)
                    {
                        isPrime[j] = false;
                    }
                }
            }

            List<int> primes = new List<int>();
            for (int i = 2; i <= n; i++)
            {
                if (isPrime[i])
                {
                    primes.Add(i);
                }
            }

            return primes;
        }
    }
}
