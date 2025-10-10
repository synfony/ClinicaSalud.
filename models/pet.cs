public class Pet : Animal
{
    public string Breed { get; set; }
    public string Symptoms { get; set; }
    public string Owner { get; set; }
    public Pet(
        Guid animalid,
        string animalname,
        byte animalage,
        string breed,
        string animalspecie,
        string symptoms,
        string owner) 
        : base(animalid, animalname, animalage, animalspecie)
    {
        this.Breed = breed;
        this.Symptoms = symptoms;
        this.Owner = owner;
    }

}
