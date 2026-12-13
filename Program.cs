var tareas = new List<string>();
bool salir = false;

while (!salir)
{
    Console.WriteLine("\n=== GESTOR DE TAREAS ===");
    Console.WriteLine("1. Agregar tarea");
    Console.WriteLine("2. Listar tareas");
    Console.WriteLine("3. Marcar como hecha");
    Console.WriteLine("4. Eliminar tarea");
    Console.WriteLine("5. Salir");
    Console.Write("Opción: ");

    switch (Console.ReadLine())
    {
        case "5": salir = true; break;
        default: Console.WriteLine("Pendiente de implementar."); break;
    }
}

Console.WriteLine("Hasta luego.");
