bool salir = false;

while (!salir)
{
    Console.Clear();
    Console.WriteLine("===== Menú Principal =====");
    Console.WriteLine("1. Registrar paciente");
    Console.WriteLine("2. Listar pacientes");
    Console.WriteLine("3. Buscar paciente");
    Console.WriteLine("4. Actualizar paciente");
    Console.WriteLine("5. Borrar paciente");
    Console.WriteLine("6. Mostrar pacientes por especie");
    Console.WriteLine("7. Salir");
    Console.Write("Seleccione una opción: ");

    string opcion = Console.ReadLine();

    switch (opcion)
    {
        case "1":
            Paciente.AgregarPaciente();
            break;

        case "2":
            Paciente.MostrarPacientes();
            break;

        case "3":
            Paciente.BuscarPaciente();
            break;

        case "4":
            Paciente.ActualizarUsuario();
            break;

        case "5":
            Paciente.BorrarPaciente();
            break;

        case "6":
            Paciente.MostrarPacientesAgrupadosPorEspecie();
            break;

        case "7":
            salir = true;
            Console.WriteLine("Saliendo del programa...");
            break;

        default:
            Console.WriteLine("Opción no válida. Intente nuevamente.");
            break;
    }

    if (!salir)
    {
        Console.WriteLine("\nPresione cualquier tecla para continuar...");
        Console.ReadKey();
    }
}
