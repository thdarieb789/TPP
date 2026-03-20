using System.Runtime.CompilerServices;

public interface ICondition
{
   bool IsMet(GameState state); 
}
public interface IEffect
{
    void Apply(GameState state);
}


class GameState
{
    private int health;
    private List<string> inventory;
    private Dictionary<string, bool> flags;
    private List<string> diary;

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
    public GameState()
    {
        health = 100;
        inventory = new List<string>();
        flags = new Dictionary<string, bool>();
        diary = new List<string>();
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

