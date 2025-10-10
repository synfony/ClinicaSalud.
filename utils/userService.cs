public class UserService
{
    public static void ClientInfo(Client client)
    {
        Console.WriteLine("----- Información del cliente-----");
        Console.WriteLine($"ID: {client.ClientId}");
        Console.WriteLine($"Nombre Del dueño: {client.NameClient}");
        Console.WriteLine($"Edad Del dueño: {client.AgeClient}");
        Console.WriteLine($"Teléfono Del dueño: {client.Cellphone}");
        Console.WriteLine($"Identificación Del dueño: {client.Identification}");
        Console.WriteLine("----- Mascotas del cliente-----");
        foreach (var pet in client.ListPets)
        {
            PetInfo(pet);
            Console.WriteLine("----------------------------------");
        }

    }
    public static void PetInfo(Pet pet)
    {
        Console.WriteLine("----- Información de la mascota -----");
        Console.WriteLine($"ID: {pet.Animalid}");
        Console.WriteLine($"Nombre de la mascota: {pet.Animalname}");
        Console.WriteLine($"Edad de la mascota: {pet.Animalage}");
        Console.WriteLine($"Raza de la mascota: {pet.Breed}");
        Console.WriteLine($"Especie de la mascota: {pet.Animalspecie}");
        Console.WriteLine($"Síntomas de la mascota: {pet.Symptoms}");
        Console.WriteLine($"Dueño de la mascota: {pet.Owner}");
    }
}
