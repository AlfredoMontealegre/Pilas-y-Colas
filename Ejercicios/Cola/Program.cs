using System;
using System.Collections.Generic;

class Program
{
    static void Main()
    {
        // 1️ Declarar una cola de tipo string
        Queue<string> colaClientes = new Queue<string>();

        Console.WriteLine("---- Simulación de Cola de Atención en Banco ----");

        // 2️ Registrar clientes
        Console.Write("¿Cuántos clientes desea registrar? ");
        int cantidad = int.Parse(Console.ReadLine());

        for (int i = 0; i < cantidad; i++)
        {
            Console.Write($"Ingrese el nombre del cliente #{i + 1}: ");
            string nombre = Console.ReadLine();
            colaClientes.Enqueue(nombre);
        }

        // 3️ Mostrar el estado actual de la cola
        Console.WriteLine("\nClientes en espera:");
        MostrarCola(colaClientes);

        // 4️ Atender (Dequeue) al primer cliente
        if (colaClientes.Count > 0)
        {
            string atendido = colaClientes.Dequeue();
            Console.WriteLine($"\nCliente atendido: {atendido}");
        }
        else
        {
            Console.WriteLine("\nNo hay clientes para atender.");
        }

        // 5️ Mostrar la cola después de atender al cliente
        Console.WriteLine("\nClientes restantes en la cola:");
        MostrarCola(colaClientes);

        // 6️ Indicar si la cola está vacía
        if (colaClientes.Count == 0)
        {
            Console.WriteLine("\nNo hay más clientes en la cola. 🏦");
        }
        else
        {
            Console.WriteLine($"\nQuedan {colaClientes.Count} clientes en espera.");
        }

        Console.WriteLine("\n---- Fin de la simulación ----");
    }

   
    static void MostrarCola(Queue<string> cola)
    {
        if (cola.Count == 0)
        {
            Console.WriteLine("(La cola está vacía)");
            return;
        }

        foreach (string cliente in cola)
        {
            Console.WriteLine(cliente);
        }
        Console.ReadKey();
    }

}
