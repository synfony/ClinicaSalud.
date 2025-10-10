public class Animal
{
    private Guid animalid;
    public Guid Animalid { get { return animalid; } set { animalid = value; } }
    private string animalname;
    public string Animalname { get { return animalname; } set { animalname = value; } }
    private byte animalage;
    public byte Animalage { get { return animalage; } set { animalage = value; } }
    private string animalspecie;
    public string Animalspecie { get { return animalspecie; } set { animalspecie = value; } }

    public Animal(
        Guid animalid,
        string animalname,
        byte animalage,
        string animalspecie
        )
    {
        this.Animalid = animalid;
        this.Animalname = animalname;
        this.Animalage = animalage;
        this.Animalspecie = animalspecie;
    }
}