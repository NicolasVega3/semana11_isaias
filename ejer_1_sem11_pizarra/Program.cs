using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ejer_1_sem11_pizarra
{
    internal class Program
    {
        static void Main(string[] args)
        {
            string[] Vocales = new string[5];

            for (int i = 0; i < Vocales.Length; i++)
            {
                Console.WriteLine("Ingrese una vocal: ", i + 1);
                Vocales[i] = Console.ReadLine();

                if (Vocales.Length != 1 || "aeiou".Contains(Vocales[5])) 
                {
                    Console.WriteLine("No puede repetir vocales o colocar números");
                    i--;
                    continue;
                }
            }


            Console.Clear();

            for (int i = 0; i < Vocales.Length; i++) 
            {
                Console.WriteLine("La vocal {0} es: {1}", (i + 1), Vocales[i]);
            }
        }
    }
}
