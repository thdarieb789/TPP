using System;

interface IDamageable
{
    void TakeDamage(int damage);
}

abstract class Character : IDamageable
{
    private string _name;
    private int _health;

    protected Character(string name, int health)
    {
        _name = name;
        _health = health;
    }
    public string Name => _name;
    public int Health => _health;

    public abstract void Attack();

    public void Move()
    {
        Console.WriteLine("Движение");
    }


    class Warrior : Character
    {
        public Warrior(string name, int health) : base(name, health) { }

        public override void Attack()
        {
            Console.WriteLine("1-е что-то");
        }
    }

    class Mage : Character
    {
        public Mage(string name, int health) : base(name, health) { }

        public override void Attack()
        {
            Console.WriteLine("2-е что-то");
        }
    }

    class Archer : Character
    {
        public Archer(string name, int health) : base(name, health) { }

        public override void Attack()
        {
            Console.WriteLine("3-е что-то");
        }
    }

    class Program
    {
        static void Main()
        {
            Character[] characters = new Character[3];
            characters[0] = new Warrior("Aa", 10);
            characters[1] = new Mage("Bb", 15);
            characters[2] = new Archer("Cc", 12);

            foreach (Character c in characters)
            {
                c.Attack();
            }
        }
    }
}

/*

1. Класс должен быть абстрактным, потому что просто "персонажа" не существует — 
это общая концепция. Мы не знаем, как атакует абстрактный персонаж, пока не уточним его роль. 

2. Разные методы вызываются благодаря разному связыванию. Программа в момент выполнения смотрит на реальный тип объекта в памяти, а не на тип переменной.
*/