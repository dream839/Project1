using System;

class DungeonGame
{
    static int health = 100;
    static int maxHealth = 100;
    static int gold = 50;
    static int potions = 3;

    static (string name, int damageBonus, double critChance) weapon = ("Ржавый меч", 0, 0.05);
    static (string name, int damageReduction) armor = ("Тряпичная одежда", 0);

    static Random rnd = new();
    static bool inDungeon = true;

    static void Main()
    {
        Console.Title = " Подземелье: Возрождение";
        Console.WriteLine("Ты — искатель приключений. Золото, слава и смерть ждут вглубине...");
        Console.WriteLine("У тебя 50 золотых и базовое снаряжение. Выживи!\n");

        while (inDungeon && health > 0)
        {
            ShowStats();
            Console.WriteLine("Выбери действие:");
            Console.WriteLine("  1 — Идти вглубь подземелья");
            Console.WriteLine("  2 — Выпить зелье (+40 )");
            Console.WriteLine("  3 — Посетить лагерь (магазин/отдых)");
            Console.WriteLine("  4 — Сдаться и выйти");

            int choice = ReadInt();
            switch (choice)
            {
                case 1: Explore(); break;
                case 2: UsePotion(); break;
                case 3: VisitCamp(); break;
                case 4: inDungeon = false; break;
                default: Console.WriteLine("❓ Введи цифру от 1 до 4."); break;
            }
        }

        Console.WriteLine(health <= 0
            ? $"\n Ты пал в бою. Золото при себе: {gold}."
            : $"\n Ты выбрался — живым, но измученным. Заработано: {gold} золотых.");
    }

    static void ShowStats()
    {
        Console.WriteLine($"\n {health}/{maxHealth} |  {potions} |  {gold}");
        Console.WriteLine($" {weapon.name} |  {armor.name}");
    }

    static int ReadInt()
    {
        while (true)
        {
            string input = Console.ReadLine();
            if (string.IsNullOrWhiteSpace(input))
            {
                Console.Write("→ Введи число: ");
                continue;
            }
            if (int.TryParse(input, out int result))
                return result;
            Console.Write("→ Это не число. Попробуй снова: ");
        }
    }

    static void Explore()
    {
        Console.WriteLine("\n→ Ты углубляешься в тьму...");
        int roll = rnd.Next(1, 101);

        if (roll <= 20) EncounterEnemy("Летучая мышь", 5, 2, 1);
        else if (roll <= 40) EncounterEnemy("Гоблин", 15, 5, 3);
        else if (roll <= 55) EncounterEnemy("Скелет", 25, 10, 6);
        else if (roll <= 65) EncounterEnemy("Орк", 35, 12, 10);
        else if (roll <= 72) EncounterEnemy("Тролль", 50, 20, 20);
        else if (roll <= 75) EncounterEnemy("Драконёнок", 70, 30, 35);
        else if (roll <= 85) FindChest();
        else if (roll <= 90) Trap();
        else if (roll <= 95) Altar();
        else MerchantEvent();

        if (health < 0) health = 0; // защита от отрицательного HP
    }

    static void EncounterEnemy(string name, int baseDmg, int minGold, int maxGold)
    {
        Console.WriteLine($"\n Появился {name}!");
        int rawDmg = Math.Max(1, rnd.Next(Math.Max(1, baseDmg - 2), baseDmg + 3)); // безопасный Next
        int reduced = Math.Max(1, rawDmg - armor.damageReduction);
        health -= reduced;
        Console.WriteLine($" {name} наносит {reduced} урона! (урон до брони: {rawDmg})");

        int loot = rnd.Next(minGold, maxGold + 1);
        bool isCrit = rnd.NextDouble() < weapon.critChance;
        if (isCrit) loot = (int)(loot * 1.8);
        gold += loot;
        Console.WriteLine($" Победа! Получено {loot} золота{(isCrit ? " — КРИТ! " : "")}.");
    }

    static void UsePotion()
    {
        if (potions > 0)
        {
            potions--;
            health = Math.Min(maxHealth, health + 40);
            Console.WriteLine(" Выпито зелье! +40 ");
        }
        else Console.WriteLine(" Нет зелий!");
    }

    static void VisitCamp()
    {
        while (true)
        {
            Console.WriteLine("\n Лагерь. Что дальше?");
            Console.WriteLine("  1 — Магазин");
            Console.WriteLine("  2 — Отдохнуть (+20 )");
            Console.WriteLine("  0 — Вернуться в подземелье");

            switch (ReadInt())
            {
                case 1: Shop(); break;
                case 2: health = Math.Min(maxHealth, health + 20); Console.WriteLine(" +20 ❤️"); break;
                case 0: return;
                default: Console.WriteLine(" Только 0, 1 или 2."); break;
            }
        }
    }

    static void Shop()
    {
        while (true)
        {
            Console.WriteLine($"\n Торговец (у тебя: {gold} )");
            Console.WriteLine("1.  Меч новичка (+2, крит 10%) — 40 ");
            Console.WriteLine("2.  Стальной клинок (+5, крит 15%) — 80 ");
            Console.WriteLine("3.  Кожаная броня (−5 урона) — 30 ");
            Console.WriteLine("4.  Стальные латы (−12 урона) — 100 ");
            Console.WriteLine("5.  Зелье — 15 ");
            Console.WriteLine("0. Назад");

            int choice = ReadInt();
            if (choice == 0) return;

            bool bought = false;
            switch (choice)
            {
                case 1: bought = TryBuy(40, () => weapon = ("Меч новичка", 2, 0.10)); break;
                case 2: bought = TryBuy(80, () => weapon = ("Стальной клинок", 5, 0.15)); break;
                case 3: bought = TryBuy(30, () => armor = ("Кожаная броня", 5)); break;
                case 4: bought = TryBuy(100, () => armor = ("Стальные латы", 12)); break;
                case 5: bought = TryBuy(15, () => potions++); break;
                default: Console.WriteLine(" Нет такого товара."); continue;
            }
            if (bought) Console.WriteLine(" Успешно куплено!");
        }
    }

    static bool TryBuy(int price, Action onBuy)
    {
        if (gold >= price)
        {
            gold -= price;
            onBuy();
            return true;
        }
        Console.WriteLine(" Не хватает золота!");
        return false;
    }

    static void FindChest()
    {
        int g = rnd.Next(10, 31);
        int p = rnd.Next(1, 3);
        gold += g; potions += p;
        Console.WriteLine($" Сундук! +{g} , +{p} ");
    }

    static void Trap()
    {
        int dmg = rnd.Next(8, 18);
        health -= dmg;
        Console.WriteLine($" Ловушка! −{dmg} ");
    }

    static void Altar()
    {
        Console.WriteLine(" Древний алтарь светится...");
        if (rnd.Next(2) == 0)
        {
            health = Math.Min(maxHealth, health + 25);
            Console.WriteLine(" Благословение! +25 ");
        }
        else
        {
            int loss = gold / 2;
            gold -= loss;
            Console.WriteLine($" Проклятие! Потеряно {loss} ");
        }
    }

    static void MerchantEvent()
    {
        int bonus = rnd.Next(20, 41);
        gold += bonus;
        Console.WriteLine($" Торговец дарит {bonus} !");
    }
}