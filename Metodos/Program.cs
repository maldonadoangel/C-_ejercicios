

using System.Diagnostics;

namespace Metodos

{ 
    class Program
    {
        static void Main(string[] args)
        {
            int opcion = 0;
            do
            {
                Console.WriteLine("Menú de opciones");
                Console.WriteLine("1. Suma");
                Console.WriteLine("2. Resta");
                Console.WriteLine("3. Multiplicación");
                Console.WriteLine("4. División");
                Console.WriteLine("5. Salir");
                opcion = Convert.ToInt16(Console.ReadLine());
                Console.Clear();

                switch(opcion)
                {
                    case 1:
                        Suma();
                        break;
                    case 2:
                        Resta();
                        break;
                    case 3:
                        Multiplicacion();
                        break;
                    case 4:
                        Division();
                        break;
                    case 5:
                        Console.WriteLine("Gracias por usar el programa, hasta pronto.");
                        Console.WriteLine("Presione cualquier tecla para salir.");
                        Console.ReadKey();
                        Console.Clear();
                        break;
                    default:
                        Console.WriteLine("Opción no válida");
                        Console.WriteLine("Presione cualquier tecla para salir.");
                        Console.ReadKey();
                        Console.Clear();
                        break;
                    }
                } while (opcion != 5);

        }

        static void Suma()
        {
            double num1, num2, resultado;

            Console.WriteLine("Ingrese el primer número");
            num1 = Convert.ToDouble(Console.ReadLine());
            Console.WriteLine("Ingrese el segundo número");
            num2 = Convert.ToDouble(Console.ReadLine());
            resultado = num1 + num2;
            Console.WriteLine("El resultado de la suma es: " + resultado);
            Console.WriteLine("Presione cualquier tecla para continuar");
            Console.ReadKey();
            Console.Clear();
        }

        static void Resta()
        {
            double num1, num2, resultado;
            Console.WriteLine("Ingrese el primer número");
            num1 = Convert.ToDouble(Console.ReadLine());
            Console.WriteLine("Ingrese el segundo número");
            num2 = Convert.ToDouble(Console.ReadLine());
            resultado = num1 - num2;
            Console.WriteLine("El resultado de la resta es: " + resultado);
            Console.WriteLine("Presione cualquier tecla para continuar");
            Console.ReadKey();
            Console.Clear();
        }
        static void Multiplicacion()
        {
            double num1, num2, resultado;
            Console.WriteLine("Ingrese el primer número");
            num1 = Convert.ToDouble(Console.ReadLine());
            Console.WriteLine("Ingrese el segundo número");
            num2 = Convert.ToDouble(Console.ReadLine());
            resultado = num1 * num2;
            Console.WriteLine("El resultado de la multiplicación es: " + resultado);
            Console.WriteLine("Presione cualquier tecla para continuar.");
            Console.ReadKey();
            Console.Clear();
        }
        static void Division()
        {
            double num1, num2, resultado;
            Console.WriteLine("Ingrese el numerador");
            num1 = Convert.ToDouble(Console.ReadLine());
            Console.WriteLine("Ingrese el denominador número");
            num2 = Convert.ToDouble(Console.ReadLine());
            if(num2 == 0)
            {
                Console.WriteLine("Error: No se puede dividir entre cero.");
                Console.WriteLine("Presione cualquier tecla para continuar.");
                Console.ReadKey();
                Console.Clear();
                return;
            }
            
                resultado = num1 / num2;
                Console.WriteLine("El resultado de la división es: " + resultado);
            Console.WriteLine("Presione cualquier tecla para continuar.");
            Console.ReadKey();
            Console.Clear();

        }
    }

}