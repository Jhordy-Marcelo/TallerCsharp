using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace TallerCsharp
{
    internal class Program
    {
        static void Main(string[] args)
        {
            //Escribir Mensaje
            Console.WriteLine("Bienvenido a c#");

            //-- Definir Variables --
            int a, b, producto;

            //Entrada de Datos
            Console.WriteLine("Ingrese Primer Numero:");
            //Guardar un valor de la consola
            a = int.Parse(Console.ReadLine());
            //a = int.TryParse(Console.Readline()); //Boolean True o False

            Console.WriteLine("Ingrese Segundo Numero:");
            //Guardar un valor de la consola
            b = Convert.ToInt32(Console.ReadLine());
            //b = int.TryParse(Console.Readline()); //Boolean True o False

            //-- Proceso --
            producto = a * b;

            //--Salida de Datos --
            Console.WriteLine("El producto es: " + producto);
            Console.WriteLine($"El producto de {a} * {b} = {producto}");

            //Detener pantalla para mostrar el resultado
            Console.ReadKey();
        }
    }
}
