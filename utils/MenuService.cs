public class MenuService
{
    public static void PrincipalMenu()
    {

        bool salir = false;

        while (!salir)
        {
            IClientService clientService = new ClientService();
            IPetService petService = new PetService();
            Console.Clear();
            Console.WriteLine("===== Menú Principal =====");
            Console.WriteLine("1. Gestionar clientes");
            Console.WriteLine("2. Gestionar mascotas");
            Console.WriteLine("3. Gestionar veterinarios");
            Console.WriteLine("4. Salir Del sistema");
            Console.Write("Seleccione una opción: ");
            string opcion = InputHelper.ReadNonEmptyLine("Seleccione una opción: ");

            switch (opcion)
            {
                case "1":
                    ClientMenu(clientService);
                    break;
                case "2":
                    PetMenu(petService);
                    break;
                case "3":

                    break;
                case "4":
                    Console.WriteLine("\nDesea salir del programa? [S/N]...");
                    ConsoleKeyInfo tecla = Console.ReadKey();
                    switch (tecla.Key)
                    {
                        case ConsoleKey.S:
                            salir = true;
                            Console.WriteLine("Saliendo del programa...");
                            break;

                        case ConsoleKey.N:
                            Console.WriteLine("\nContinuando...");
                            break;
                        default:
                            Console.WriteLine("Opción no válida. Intente nuevamente.");
                            break;
                    }
                    break;
            }

            if (!salir)
            {
                Console.WriteLine("\nPresione cualquier tecla para continuar...");
                Console.ReadKey();
            }
        }
    }

    static void ClientMenu(IClientService clientService)
    {
        bool salir = false;

        while (!salir)
        {
            Console.WriteLine("\n--- MENÚ DE CLIENTES ---");
            Console.WriteLine("1. Registrar cliente");
            Console.WriteLine("2. Ver lista de clientes");
            Console.WriteLine("3. Buscar cliente");
            Console.WriteLine("4. Actualizar cliente");
            Console.WriteLine("5. Eliminar cliente");
            Console.WriteLine("6. Volver al menú principal");
            Console.Write("Seleccione una opción: ");
            string? option = Console.ReadLine();

            switch (option)
            {
                case "1": clientService.RegisterClient(); 
                    break;
                case "2": clientService.ReadClients(); 
                    break;
                case "3": clientService.FindClient(); 
                    break;
                case "4": clientService.UpdateClient(); 
                    break;
                case "5": clientService.DeleteClient(); 
                    break;
                case "6":
                    salir = true;
                    Console.WriteLine("Saliendo del Menu...");
                    break;
                default:
                    Console.WriteLine("Opción no válida. Intente nuevamente.");
                    break;
            }
        }
    }

    static void PetMenu(IPetService petService)
    {
        bool salir = false;

        while (!salir)
        {
            Console.WriteLine("\n--- MENÚ DE MASCOTAS ---");
            Console.WriteLine("1. Registrar mascota");
            Console.WriteLine("2. Ver lista de mascotas");
            Console.WriteLine("3. Buscar mascota");
            Console.WriteLine("4. Actualizar mascota");
            Console.WriteLine("5. Eliminar mascota");
            Console.WriteLine("6. Volver al menú principal");
            Console.Write("Seleccione una opción: ");
            string? option = Console.ReadLine();

            switch (option)
            {
                case "1": petService.AddPet(Client.listclients); 
                    break;
                case "2": petService.ReadPets(); 
                    break;
                case "3": petService.FindPet(); 
                    break;
                case "4": petService.UpdatePet(); 
                    break;
                case "5": petService.DeletePet(); 
                    break;
                case "6": 
                    salir = true;
                    Console.WriteLine("Saliendo del Menu...");
                    break;
                default:
                    Console.WriteLine("Opción no válida. Intente nuevamente.");
                    break;                
                
                
}
        }
    }

}