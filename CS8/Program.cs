using System;
// Sesion 25: introduccion a la recursividad
namespace CS8
{
    class Program
    {
     static void Main(string[]args)
        {
            // Inicializacion
            int producto = 1;
            int i = 4;
            while (i >= 1)
            {
                producto *= i;
                i -= 1;
            }
            Console.Write($"Factorial: {producto}");
            /* Recursividad: Cualidad de recursivo
            Recursivo: [Algo] que se contiene a si mismo un numero indefinifido de veces.
            Funcion recursiva: Funcion unicamente que se continene a si misma.
            Sintaxis funcion recursiva: 
            tipo_dato_devuelto identificador_funcion (parametros)
            {
                caso base
                caso recursivo
            }
             ejemplo 1: Funcion recursiva
            */
            int Factorial(int n) // n = 4
            {
                if (n == 0) // caso base
                {
                    return 1;
                }
                else // caso recursivo
                {
                    return n *= Factorial(n-1);
                }
            }
            Console.WriteLine($"Factorial: {Factorial(5)}");
        }   
    }
}
