using System;

namespace MAT14__HORNEROVO_SCHEMA
{
    class Program
    {
        static void Main(string[] args)
        {
            Console.ForegroundColor = ConsoleColor.Cyan;
            Console.WriteLine("Algoritmy: Hornerovo schéma pro výpočet polynomu");
            Console.WriteLine("--------------------------------------------------\n");
            Console.ResetColor();

            // Příklad polynomu: P(x) = 2x^4 - 3x^3 + 5x^2 - 1x + 7
            // Koeficienty zapisujeme od nejvyšší mocniny po nejnižší (absolutní člen)
            double[] koeficienty = { 2, -3, 5, -1, 7 };

            Console.WriteLine("Náš polynom: P(x) = 2x^4 - 3x^3 + 5x^2 - 1x + 7");

            // Uživatelský vstup pro X
            Console.Write("\nZadejte hodnotu x, pro kterou chcete polynom spočítat: ");
            if (!double.TryParse(Console.ReadLine(), out double x))
            {
                x = 2; // Výchozí hodnota, pokud uživatel zadá nesmysl
                Console.WriteLine("Neplatný vstup. Používám x = 2.");
            }

            Console.WriteLine($"\nPočítám hodnotu P({x})...\n");

            // 1. Výpočet pomocí Hornerova schématu
            double vysledekHorner = HornerovoSchema(koeficienty, x);

            // 2. Výpočet klasickým způsobem (pro kontrolu a ukázku)
            double vysledekKlasicky = KlasickyVypocet(koeficienty, x);

            // Výpis výsledků
            Console.ForegroundColor = ConsoleColor.Green;
            Console.WriteLine($"Výsledek (Hornerovo schéma): {vysledekHorner}");
            Console.ForegroundColor = ConsoleColor.Yellow;
            Console.WriteLine($"Výsledek (Klasický výpočet): {vysledekKlasicky}");
            Console.ResetColor();

            Console.ReadLine();
        }

        // ==========================================
        // H L A V N Í   A L G O R I T M U S
        // ==========================================
        static double HornerovoSchema(double[] koeficienty, double x)
        {
            // Na začátku je výsledek roven prvnímu koeficientu (s nejvyšší mocninou)
            double vysledek = koeficienty[0];

            // Cyklus projde zbytek koeficientů
            for (int i = 1; i < koeficienty.Length; i++)
            {
                // To nejdůležitější! Pouze jedno násobení a jedno sčítání v každém kroku.
                vysledek = vysledek * x + koeficienty[i];
            }

            return vysledek;
        }

        // ==========================================
        // K L A S I C K Ý   Z P Ů S O B (pro srovnání)
        // ==========================================
        static double KlasickyVypocet(double[] koeficienty, double x)
        {
            double vysledek = 0;
            int nejvyssiMocnina = koeficienty.Length - 1;

            for (int i = 0; i < koeficienty.Length; i++)
            {
                int aktualniMocnina = nejvyssiMocnina - i;

                // Zbytečně složité a pomalé operace Math.Pow (umocňování)
                vysledek += koeficienty[i] * Math.Pow(x, aktualniMocnina);
            }

            return vysledek;
        }
    }
}