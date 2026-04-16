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
    string Id { get; set; }
    void Interact(GameState state);
}


public class GameState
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
        get{return health;}
        set{health = value;}
    }
    public List<string> Inventory
    {
        get{return inventory;}
        set{inventory = value;}
    }
    public Dictionary<string, bool> Flags
    {
        get{return flags;}
        set{flags = value;}
    }
    public List<string> Diary
    {
        get
        {return diary;}
        set{diary = value;}
    }
    public bool IsWin
    {
        get{return isWin;}
        set{isWin = value;}
    }
    public bool IsDead
    {
        get
        {return isDead;}
        set{isDead = value;}
    }
    public string CurrentLocationId
    {
        get{return currentLocationId;}
        set{currentLocationId = value;}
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
        {return itemName;}
        set
        {itemName = value;}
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
class DamageEffect : IEffect
{
    private int amount;
    public int Amount
    {
        get { return amount; }
        set { amount = value; }
    }
    public DamageEffect(int amount)
    {
        this.amount = amount;
    }
    public void Apply(GameState state)
    {
        state.Health -= amount;
        state.Diary.Add("Вы получили урон: " + amount);
        if (state.Health <= 0) state.IsDead = true;
    }
}
class Location
{
    private string name;
    private string description;
    private Dictionary<string, string> exits;
    private List<IInteracteble> objects;

    public List<IInteracteble> Objects
    {
        get { return objects; }
        set { objects = value; }
    }
    public Dictionary<string, string> Exits
    {
        get { return exits; }
        set { exits = value; }
    }
    public string Description
    {
        get { return description; }
        set { description = value; }
    }
    public string Name
    {
        get { return name; }
        set { name = value; }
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
        {return id;}
        set 
        {id = value;}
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
    private static Dictionary<string, Location> world = new Dictionary<string, Location>();

    public static Dictionary<string, Location> World
    {
        get { return world; }
        set { world = value; }
    }

    static void Main(string[] args)
{
    Location hall = new Location("Холл", "Вы в главном зале. На севере — склад, на востоке — коридор, на юге — большая дверь.");
    Location storage = new Location("Склад", "Тут горы ящиков и пыльные полки. На юге — холл.");
    Location darkCorridor = new Location("Коридор", "Тут очень темно и жутко. На западе — холл, на востоке — генераторная.");
    Location generatorRoom = new Location("Генераторная", "Гул машин заполняет комнату. На западе — коридор.");
    Location exit = new Location("Выход", "Свежий воздух! Вы открыли дверь ключом и спаслись.");

    hall.Exits.Add("север", "Storage");
    hall.Exits.Add("восток", "DarkCorridor");

    storage.Exits.Add("юг", "Hall");

    darkCorridor.Exits.Add("запад", "Hall");
    darkCorridor.Exits.Add("восток", "GeneratorRoom");

    generatorRoom.Exits.Add("запад", "DarkCorridor");

    storage.Objects.Add(new Chest("ящик", "Torch")); // Фонарик для коридора 
    generatorRoom.Objects.Add(new Chest("рычаг", "Key")); // Ключ для победы 

    world.Add("Hall", hall);
    world.Add("Storage", storage);
    world.Add("DarkCorridor", darkCorridor);
    world.Add("GeneratorRoom", generatorRoom);
    world.Add("Exit", exit);

    Console.WriteLine("=== МИНИ-КВЕСТ ЗАПУЩЕН ===");
    Console.WriteLine("Цель: Найти ключ и выбраться через южную дверь Холла.");

    while (!state.IsDead && !state.IsWin)
    {
        Location current = world[state.CurrentLocationId];

        
        if (state.CurrentLocationId == "DarkCorridor" && !state.Inventory.Contains("Torch"))
        {
            DamageEffect trap = new DamageEffect(20);
            trap.Apply(state);
        }

        if (state.IsDead) break;

        Console.WriteLine("\n--- " + current.Name + " ---");
        Console.WriteLine(current.Description);
        Console.WriteLine("HP: " + state.Health + " | Инвентарь: " + string.Join(", ", state.Inventory));

        Console.Write("\nВведите команду: ");
        string input = Console.ReadLine().ToLower();
        string[] words = input.Split(' ');

        switch (words[0])
        {
            case "go":
                if (words.Length > 1)
                {
                    string direction = words[1];

                    // Специальная проверка для запертой двери на Юг в Холле 
                    if (state.CurrentLocationId == "Hall" && direction == "юг")
                    {
                        if (state.Inventory.Contains("Key"))
                        {
                            state.CurrentLocationId = "Exit";
                            state.IsWin = true; // Условие победы 
                        }
                        else
                        {
                            Console.WriteLine("Дверь заперта. Похоже, нужен ключ.");
                        }
                    }
                    else if (current.Exits.ContainsKey(direction))
                    {
                        state.CurrentLocationId = current.Exits[direction];
                    }
                    else
                    {
                        Console.WriteLine("Туда нет прохода.");
                    }
                }
                break;
            case "look":
                    Console.WriteLine("\n" + current.Description);
                    Console.Write("Выходы: " + string.Join(", ", current.Exits.Keys));
                    
                    List<string> objIds = new List<string>();
                    foreach (var o in current.Objects) objIds.Add(o.Id);
                    Console.WriteLine("\nОбъекты: " + (objIds.Count > 0 ? string.Join(", ", objIds) : "ничего особенного."));
                    break;

            case "interact":
                if (words.Length > 1)
                {
                    IInteracteble obj = current.Objects.Find(x => x.Id == words[1]);
                    if (obj != null)
                    {
                        obj.Interact(state);
                    }
                    else
                    {
                        Console.WriteLine("Я не вижу здесь объекта '" + words[1] + "'.");
                    }
                }
                break;

            case "inv":
                Console.WriteLine("Ваши вещи: " + string.Join(", ", state.Inventory));
                break;

            case "help":
                Console.WriteLine("Команды: look, go [направление], interact [id], inv, help");
                break;

            default:
                Console.WriteLine("Неизвестная команда.");
                break;
        }
    }

// Финал игры 
    if (state.IsWin)
    {
        Console.WriteLine("\n" + world["Exit"].Description);
        Console.WriteLine("ПОЗДРАВЛЯЕМ! ВЫ ВЫИГРАЛИ!");
    }
    else if (state.IsDead)
    {
        Console.WriteLine("\n[ИГРА ОКОНЧЕНА] Ваши силы иссякли...");
    }
}
}