public class PetService : IPetService
    {
        public void AddPet(List<Client> clients)
        {
            Console.WriteLine("\n----- Registrar Mascota -----");
            string ownerId = InputHelper.ReadNonEmptyLine("Identificación del dueño: ");

            var client = clients.Find(c => c.Identification == ownerId);
            if (client == null)
            {
                Console.WriteLine("❌ No se encontró un cliente con esa identificación.");
                return;
            }

            string name = InputHelper.ReadNonEmptyLine("Nombre de la mascota: ");
            byte age = InputHelper.ReadByte("Edad de la mascota: ");
            string breed = InputHelper.ReadNonEmptyLine("Raza: ");
            string specie = InputHelper.ReadNonEmptyLine("Especie: ");
            string symptoms = InputHelper.ReadNonEmptyLine("Síntomas: ");

            Guid id = Guid.NewGuid();
            var pet = new Pet(id, name, age, specie, breed, symptoms, client.NameClient);
            client.ListPets.Add(pet);

            Console.WriteLine($"✅ Mascota {name} registrada con éxito.");
        }

        public void ReadPets()
        {
            Console.WriteLine("\n----- Lista de Mascotas -----");

            foreach (var client in Client.listclients)
            {
                foreach (var pet in client.ListPets)
                {
                    UserService.PetInfo(pet);
                    Console.WriteLine("----------------------------------");
                }
            }
        }

        public void FindPet()
        {
            Console.WriteLine("\n----- Buscar Mascota -----");
            string owner = InputHelper.ReadNonEmptyLine("Nombre del dueño: ");
            string petName = InputHelper.ReadNonEmptyLine("Nombre de la mascota: ");

            var client = Client.listclients.Find(c => c.NameClient == owner);
            if (client == null)
            {
                Console.WriteLine("❌ Dueño no encontrado.");
                return;
            }

            var pet = client.ListPets.FirstOrDefault(p => p.Animalname == petName);
            if (pet != null)
                UserService.PetInfo(pet);
            else
                Console.WriteLine("Mascota no encontrada.");
        }

        public void UpdatePet()
        {
            Console.WriteLine("\n----- Actualizar Mascota -----");
            string owner = InputHelper.ReadNonEmptyLine("Nombre del dueño: ");
            string petName = InputHelper.ReadNonEmptyLine("Nombre de la mascota: ");

            var client = Client.listclients.Find(c => c.NameClient == owner);
            if (client == null)
            {
                Console.WriteLine("❌ Dueño no encontrado.");
                return;
            }

            var pet = client.ListPets.FirstOrDefault(p => p.Animalname == petName);
            if (pet == null)
            {
                Console.WriteLine("Mascota no encontrada.");
                return;
            }

            pet.Animalname = InputHelper.ReadNonEmptyLine("Nuevo nombre: ");
            pet.Animalage = InputHelper.ReadByte("Nueva edad: ");
            pet.Breed = InputHelper.ReadNonEmptyLine("Nueva raza: ");
            pet.Symptoms = InputHelper.ReadNonEmptyLine("Nuevos síntomas: ");

            Console.WriteLine("✅ Mascota actualizada con éxito.");
        }

        public void DeletePet()
        {
            Console.WriteLine("\n----- Eliminar Mascota -----");
            string owner = InputHelper.ReadNonEmptyLine("Nombre del dueño: ");
            string petName = InputHelper.ReadNonEmptyLine("Nombre de la mascota: ");

            var client = Client.listclients.Find(c => c.NameClient == owner);
            if (client == null)
            {
                Console.WriteLine("❌ Dueño no encontrado.");
                return;
            }

            var pet = client.ListPets.FirstOrDefault(p => p.Animalname == petName);
            if (pet == null)
            {
                Console.WriteLine("Mascota no encontrada.");
                return;
            }

            client.ListPets.Remove(pet);
            Console.WriteLine("🗑️ Mascota eliminada con éxito.");
        }
    }