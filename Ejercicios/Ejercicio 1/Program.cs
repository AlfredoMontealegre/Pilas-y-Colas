// Ejercicio 1: Pilas

using System;
using System.Collections.Generic;

class Program
{
    static void Main()
    {
        // 1 Declarar la pila
        Stack<int> pila = new Stack<int>();

        Console.WriteLine("---- Simulación de una Pila de Números Enteros ----");

        // 2️ Permitir al usuario ingresar varios números para apilarlos
        Console.Write("¿Cuántos números deseas ingresar? ");
        int cantidad = int.Parse(Console.ReadLine());

        for (int i = 0; i < cantidad; i++)
        {
            Console.Write($"Ingresa el número #{i + 1}: ");
            int numero = int.Parse(Console.ReadLine());
            pila.Push(numero);  // Insertar en la pila
        }

        // 3️ Mostrar los elementos actuales de la pila
        Console.WriteLine("\nContenido actual de la pila:");
        MostrarPila(pila);

        // 4️ Eliminar el último elemento ingresado (pop)
        if (pila.Count > 0)
        {
            int eliminado = pila.Pop();
            Console.WriteLine($"\nElemento eliminado (POP): {eliminado}");
        }
        else
        {
            Console.WriteLine("\nLa pila está vacía, no se puede eliminar.");
        }

        // 5️ Mostrar nuevamente la pila después de la eliminación
        Console.WriteLine("\nPila después de eliminar un elemento:");
        MostrarPila(pila);

        // 6️ Comprobar si la pila está vacía
        if (pila.Count == 0)
        {
            Console.WriteLine("\nLa pila está vacía.");
        }
        else
        {
            Console.WriteLine($"\nLa pila contiene {pila.Count} elementos.");
        }

        Console.WriteLine("\n---- Fin del programa ----");
    }

  
    static void MostrarPila(Stack<int> pila)
    {
        if (pila.Count == 0)
        {
            Console.WriteLine("(La pila está vacía)");
            return;
        }

        foreach (int item in pila)
        {
            Console.WriteLine(item);
            Console.ReadKey();
        }
    }
}
