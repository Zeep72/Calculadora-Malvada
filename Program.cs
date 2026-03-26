using System;

namespace CalculadoraMalvada
{
    class Program
    {
        static void Main(string[] args) //funcion que ejecuta el programa por primera vez
        {

            Console.WriteLine("Calculadora malvada");
            bool ProgramaActivo = true;

            while (true)
            {
                Console.WriteLine("Elige una opcion");
                Console.WriteLine("1 | sumar dos numeros ");
                Console.WriteLine("2 | multiplicar dos numeros ");
                Console.WriteLine("3 | salir ");

                int opcion = int.Parse(Console.ReadLine()); //convertir texto a numero
                Console.Clear();

                switch (opcion) //codigo para comparar una variable y hacer algo si es igual a X cosa, ejemplo un numero
                {
                    case 1:

                        Console.WriteLine("");
                        Console.WriteLine("Sumar numeros");
                        Console.WriteLine("-------------------");
                        Console.WriteLine("");

                        Console.WriteLine("Inserta el numero 1");
                        int num1 = int.Parse(Console.ReadLine());
                        Console.WriteLine("Inserta el numero 2");
                        int num2 = int.Parse(Console.ReadLine());

                        // se agrega $ antes de una "cadena" para meter variables al texto usando {}
                        Console.WriteLine($"El resultado es {sumar(num1, num2)}");

                        break; //termina aqui todo el case 1




                    case 2:
                        Console.WriteLine("");
                        Console.WriteLine("Multiplicar numeros");
                        Console.WriteLine("-------------------");
                        Console.WriteLine("");

                        Console.WriteLine("Inserta el numero 1");
                        int num3 = int.Parse(Console.ReadLine());
                        Console.WriteLine("Inserta el numero 2");
                        int num4 = int.Parse(Console.ReadLine());

                        // se agrega $ antes de una "cadena" para meter variables al texto usando {}
                        Console.WriteLine($"El resultado es {num3 * num4}");

                        break;
                    default:
                        ProgramaActivo = false;



                        break;
                }

                Console.WriteLine("Fin");

            }


        }
        //funciones declaracion
        static int sumar(int a, int b) //se usa static al inicio de una funcion para que pueda ser usada fuera de un programa
        {
            return a + b;
        }


    }
}
