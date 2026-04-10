using System.Runtime.CompilerServices;

public interface ICondition
{
   bool IsMet(GameState state); 
}
public interface IEffect
{
    void Apply(GameState state);
}
public interface IInteracteble
{
    string Id
    {
        get
        {
            return health;

        }
        set
        {
            health = value;
        }
    }
    void Interact(GameState state);

}


class GameState
{
    private int health;
    private List<string> inventory;
    private Dictionary<string, bool> flags;
    private List<string> diary;
    private bool isWin;
    private bool isDead;
    private string currentLocationId;

    public int Health
    {
        get
        {
            return health;
        }
        set
        {
            health = value;
        }
    }
    public List<string> Inventory
    {
        get
        {
            return inventory;
        }
        set
        {
            inventory = value;
        }
    }
    public Dictionary<string, bool> Flags
    {
        get
        {
            return flags;
        }
        set
        {
            flags = value;
        }
    }
    public List<string> Diary
    {
        get
        {
            return diary;
        }
        set
        {
            diary = value;
        }
    }
    public bool IsWin
    {
        get
        {
            return isWin;

        }
        set
        {
            isWin = value;
        }
    }
    public bool IsDead
    {
        get
        {
            return isDead;

        }
        set
        {
            isDead = value;
        }
    }
    public string CurrentLocationId
    {
        get
        {
            return currentLocationId;

        }
        set
        {
            currentLocationId = value;
        }
    }
    public GameState()
    {
        health = 100;
        inventory = new List<string>();
        flags = new Dictionary<string, bool>();
        diary = new List<string>();
        currentLocationId = "Hall";
        isDead = false;
        isWin = false;
    }
}
class HasItemCondition : ICondition
{
    private string itemName;
    public string ItemName
    {
        get
        {
            return itemName;
        }
        set
        {
            itemName = value;
        }
    }
    public HasItemCondition(string itemName)
    {
        this.itemName = itemName;
    }
    public bool IsMet(GameState state)
    {
        return state.Inventory.Contains(itemName);
    }
}
class DamageEffect: IEffect
{
    private int amount;
    public int Amount
    {
        get
        {
            return amount;
        }
        set
        {
            amount = value;
        }
    }
    public DamageEffect(int amount)
    {
        this.amount = amount;
    }
    public void Apply(GameState state)
    {
        state.Health -= amount;
        state.Log.Add("Вы получили урон:" + amount);
    }
}
class Location
{
    private string name;
    private string description;
    private Dictionary<string, string> exits;
    private List<IInteracteble> objects;
    public string Objects
    {
        get
        {
            return objects;
        }
        set
        {
            objects = value;
        }
    }
    public string Exits
    {
        get
        {
            return exits;
        }
        set
        {
            exits = value;
        }
    }
    public string Description
    {
        get
        {
            return description;
        }
        set
        {
            description = value;
        }
    }
    public string Name
    {
        get
        {
            return name;
        }
        set
        {
            name = value;
        }
    }
    public Location(string nname, string desc)
    {
        name = nname;
        description = desc;
        exits = new Dictionary<string, string>();
        objects = new List<IInteracteble>();
    }
}
class Chest: IInteracteble
{
    private string id;
    private string itemInside;
    public string Id
    {
        get 
        { 
            return id; 
        }
        set 
        { 
            id = value; 
        }
    }

    public string ItemInside
    {
        get { return itemInside; }
        set { itemInside = value; }
    }
    public Chest()
    {
        id = "unknown";
        itemInside = "nothing";
    }
    public Chest(string id, string item)
    {
        this.id = id;
        this.itemInside = item;
    }
    public void Interact(GameState state)
    {
        if (!state.Inventory.Contains(itemInside))
        {
            state.Inventory.Add(itemInside);
            Console.WriteLine("Вы открыли " + id + " и достали: " + itemInside);
        }
        else
        {
            Console.WriteLine("Сундук " + id + " уже пуст.");
        }
    }
}
class Program
{
    static GameState state = new GameState();
    private static Dictionary<string, string> world;
    public static Dictionary<string, string> World
    {
        get
        {
            return world;
        }
        set
        {
            world = value;
        }
    }
    public Location()
    {
        this.Name = "Новая локация";
        this.Description = "Здесь пока ничего.";
        this.Exits = new Dictionary<string, string>();
    }
    public Location(string name, string desc)
    {
        this.Name = name;
        this.Description = desc;
        this.Exits = new Dictionary<string, string>();
    }
    static void Main(string[] args)
    {
        Location hall = new Location("Холл", "Вы находитесь в главном зале.");
        world.Add("Hall", hall);
        Console.WriteLine("Локация: " + world["Hall"].Name);
        Location storage = new Location("Склад", "Тут темно и пахнет пылью.");
        hall.Exits.Add("север", "Storage");
        storage.Exits.Add("юг", "Hall");
        storage.Objects.Add(new Chest("ящик", "Key"));
        world.Add("Hall", hall);
        world.Add("Storage", storage);
        Console.WriteLine("Игра началась!");
        while (!state.IsDead && !state.IsWin)
        {
            Location current = world[state.CurrentLocationId];
            Console.WriteLine("\nВы находитесь в: " + current.Name);
            Console.WriteLine(current.Description);

            Console.Write("Что делать? (go, inv, interact, help): ");
            string input = Console.ReadLine().ToLower();
            string[] words = input.Split(' ');
    }
}
}
