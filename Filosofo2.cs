using System;
using System.Collections.Generic;
using System.Text;

namespace ConsoleApp83
{
    class Filosofo2
    {
        private Mesa mesa;
        public Filosofo2(Mesa m) { mesa = m; }

        public void Comer()
        {
            if (mesa.Faca2 && mesa.Garfo2 && mesa.Prato2)
            {
                mesa.Faca2 = false;
                mesa.Garfo2 = false;
                mesa.Prato2 = false;
                Console.WriteLine("Filósofo 2 está comendo...");
                mesa.Faca2 = true;
                mesa.Garfo2 = true;
                mesa.Prato2 = true;
                Console.WriteLine("Filósofo 2 devolveu os talheres e prato.");
            }
            else
            {
                Console.WriteLine("Filósofo 2 não pode comer (recursos indisponíveis).");
            }
        }
    }
}



