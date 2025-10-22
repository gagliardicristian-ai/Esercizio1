using System;

namespace esercizio1
{
    internal class Program
    {

        static bool Speciale(int numero)
        {

            if (numero % 2 == 0)
            {
                return true;
            }
            return false;
        }


        static int CalcolaSomma()
        {
            int somma = 0;

            for (int i = 1; i <= 50; i++)
            {
                if (Speciale(i))
                {
                    somma += i;
                }
            }

            return somma;
        }

        static void Main(string[] args)
        {
            int risultato = CalcolaSomma();
            Console.WriteLine("La somma dei numeri speciali E: " + risultato);
        }
    }
}
