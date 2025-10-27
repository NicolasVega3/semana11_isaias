using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace semana11_ejer1
{
    internal class Program
    {
        static void Main(string[] args)
        {
            //string[] ArregloString=new string[5]{"Juan","Maria","Nicolas","Elena","Belen"};

            int[] ArregloInt =new int[5];

            for (int i = 0; i < ArregloInt.Length; i++) //(ArregloInt.Length) es para ponerle el limite que ya tiene el arreglo en la parte de arriba[5]
            {
                Console.Write("Ingrese el número {0}: ", i + 1);
                ArregloInt[i] = Convert.ToInt32(Console.ReadLine());
            }


            //Usaremos la Estructura Repetitiva "For" para extraer los datos
            for (int i = 0; i < ArregloInt.Length; i++) 
            {
                Console.WriteLine("EL numero {0} es: {1}", (i + 1), ArregloInt[i]);
            }
        }
    }
}
