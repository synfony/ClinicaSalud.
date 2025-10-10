public class ClientService : IClientService
    {
        public void RegisterClient()
        {
            Console.WriteLine("----- Registrar Nuevo Cliente -----");
            string name = InputHelper.ReadNonEmptyLine("Nombre del cliente: ");
            byte ageClient = InputHelper.ReadByte("Edad del cliente: ");
            string cellphone = InputHelper.ReadNonEmptyLine("Teléfono del cliente: ");
            string identification = InputHelper.ReadNonEmptyLine("Identificación del cliente: ");

            Guid clientId = Guid.NewGuid();
            var newClient = new Client(clientId, name, ageClient, cellphone, identification);
            Client.listclients.Add(newClient);

            Console.WriteLine($"✅ Cliente {name} registrado con éxito.");
        }

        public void ReadClients()
        {
            Console.WriteLine("\n----- Lista de Clientes -----");

            if (Client.listclients.Count == 0)
            {
                Console.WriteLine("No hay clientes registrados.");
                return;
            }

            foreach (var client in Client.listclients)
            {
                UserService.ClientInfo(client);
                Console.WriteLine("----------------------------------");
            }
        }

        public void FindClient()
        {
            Console.WriteLine("\n----- Buscar Cliente -----");
            string id = InputHelper.ReadNonEmptyLine("Identificación del cliente: ");
            var client = Client.listclients.Find(c => c.Identification == id);

            if (client != null)
                UserService.ClientInfo(client);
            else
                Console.WriteLine("Cliente no encontrado.");
        }

        public void UpdateClient()
        {
            Console.WriteLine("\n----- Actualizar Cliente -----");
            string id = InputHelper.ReadNonEmptyLine("Identificación del cliente: ");
            var client = Client.listclients.Find(c => c.Identification == id);

            if (client == null)
            {
                Console.WriteLine("Cliente no encontrado.");
                return;
            }

            client.NameClient = InputHelper.ReadNonEmptyLine("Nuevo nombre: ");
            client.AgeClient = InputHelper.ReadByte("Nueva edad: ");
            client.Cellphone = InputHelper.ReadNonEmptyLine("Nuevo teléfono: ");

            Console.WriteLine("✅ Cliente actualizado con éxito.");
        }

        public void DeleteClient()
        {
            Console.WriteLine("\n----- Eliminar Cliente -----");
            string id = InputHelper.ReadNonEmptyLine("Identificación del cliente: ");
            var client = Client.listclients.Find(c => c.Identification == id);

            if (client == null)
            {
                Console.WriteLine("Cliente no encontrado.");
                return;
            }

            Client.listclients.Remove(client);
            Console.WriteLine("🗑️ Cliente eliminado con éxito.");
        }
}
