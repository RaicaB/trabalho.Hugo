using System;
using System.Collections.Generic;
using System.Text;

namespace ConsoleApp83
{
    class Filosofo1
    {
        private Mesa mesa;
        public Filosofo1(Mesa m) { mesa = m; }

        public void Comer()
        {
            if (mesa.Faca1 && mesa.Garfo1 && mesa.Prato1)
            {
                mesa.Faca1 = false;
                mesa.Garfo1 = false;
                mesa.Prato1 = false;
                Console.WriteLine("Filósofo 1 está comendo...");
                mesa.Faca1 = true;
                mesa.Garfo1 = true;
                mesa.Prato1 = true;
                Console.WriteLine("Filósofo 1 devolveu os talheres e prato.");
            }
            else
            {
                Console.WriteLine("Filósofo 1 não pode comer (recursos indisponíveis).");
            }
        }
    }
}
