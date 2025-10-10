public class Client
{
    private string identification;
    protected string cellphone;
    public static List<Client> listclients = new List<Client>();
    public List<Pet> ListPets = new List<Pet>();
    public Guid ClientId { get; set; }
    public string NameClient { get; set; }
    public byte AgeClient { get; set; }
    public string Identification { get { return identification; } set { identification = value; } }
    public string Cellphone { get { return cellphone; } set { cellphone = value; } }
    public Client(
        Guid ClientId,
        string NameClient,
        byte AgeClient,
        string Cellphone,
        string Identification
        )
    {
        this.ClientId = ClientId;
        this.NameClient = NameClient;
        this.AgeClient = AgeClient;
        this.Cellphone = Cellphone;
        this.Identification = Identification;
    }

}