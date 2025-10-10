public interface IPetService
{
    void AddPet(List<Client> clients);
    void ReadPets();
    void FindPet();
    void UpdatePet();
    void DeletePet();
}