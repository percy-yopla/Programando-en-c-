using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Programando_en_c_
{
    internal class Program
    {
        static void Main(string[] args)
        {
            //Mostrar un mensaje
            Console.WriteLine("Bienvenido a c#");
            //--definir variables--
            int a, b, suma;


            //--Entrada de Datos--
            //solicitando datos
            Console.WriteLine("Ingrese el primer numero");
            //Guardar datos
            a = Convert.ToInt32(Console.ReadLine());
            //Guardar datos
            b= Convert.ToInt32(Console.ReadLine());

            //--Proceso--
            suma = a + b;

            //--Salida de datos--
            Console.WriteLine("La suma es: " + suma);
            Console.WriteLine($"La suma de {a} + {b} = {suma}");

            //Pausar para mostrar resultados
            Console.ReadKey();

        }
    }
}
