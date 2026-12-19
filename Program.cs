string heroName = "Ada";
int health = 70;
int maxHealth = 100;
int amount = 10;
int gold = 15;
int strength = 6;
int weaponDamage = 3;
int damage;
int potionPrice = 10;
bool isRunning = true;

List<string> inventory = new List<string> { "miecz", "mikstura", "łuk" };

List<string> longNames = inventory.FindAll(item => item.Length > 5);
bool hasPotion = inventory.Exists(item => item == "mikstura");


while (isRunning)
{

    ShowStatus(heroName, health, maxHealth, gold);
    ShowMenu();

    string command = ReadCommand();

    if (command == "1")
    {
        damage = CalculateDamage(strength, weaponDamage);

        Console.WriteLine($"Zadajesz {damage} obrażeń manekinowi.");
    }
    else if (command == "2")
    {
        health = Heal(health, amount, maxHealth);

        Console.WriteLine($"Odpoczywasz. Masz teraz {health} HP.");
    }
    else if (command == "3")
    {
        isRunning = false;
    }
    else if (command == "4")
    {
        if (CanAfford(gold, potionPrice))
        {
            gold = BuyItem(gold, potionPrice);
            inventory.Add("mikstura");
            Console.WriteLine($"Kupiono miksturę. Zostało {gold} złota.");
        }
        else
        {
            Console.WriteLine("Za mało złota.");
        }
    }

    isRunning = IsGameOver(health);
}

void ShowPanelTitle(string title, ConsoleColor backgroundColor)
{
    Console.BackgroundColor = backgroundColor;
    Console.ForegroundColor = ConsoleColor.White;
    Console.WriteLine($"  {title.ToUpper()}  ");
    Console.ResetColor();
}

void ShowStatus(string name, int health, int maxHealth, int gold)
{
    ShowPanelTitle("Status bohatera", ConsoleColor.DarkBlue);

    Console.ForegroundColor = ConsoleColor.Cyan;
    Console.Write("Bohater:  ");
    Console.ResetColor();
    Console.WriteLine(name);

    Console.ForegroundColor = ConsoleColor.Green;
    Console.Write("Zdrowie: ");
    Console.ResetColor();
    Console.WriteLine($"{health}/{maxHealth} HP");

    Console.ForegroundColor = ConsoleColor.Yellow;
    Console.Write("Złoto:    ");
    Console.ResetColor();
    Console.WriteLine(gold);

    ShowInventory(inventory);
}

void ShowMenu()
{
    ShowPanelTitle("Menu", ConsoleColor.DarkCyan);
    Console.WriteLine("[1] Atak treningowy");
    Console.WriteLine("[2] Odpoczynek");
    Console.WriteLine("[3] Koniec gry");
    Console.WriteLine("[4] Kup miksturę (10 złota)");
}

int CalculateDamage(int strengthLocal, int weaponDamageLocal) => strengthLocal + weaponDamageLocal;

int Heal(int healthLocal, int amountLocal, int maxHealthLocal)
{
    healthLocal += amountLocal;

    if(healthLocal > maxHealthLocal)
    {
        healthLocal = maxHealthLocal;
    }

    return healthLocal;
}
bool IsGameOver(int healthLocal)
{
    if(healthLocal <= 0)
    {
        Console.WriteLine("Game Over");
        return false;
    }
    else
    {
        return true;
    }
}

string ReadCommand()
{
    while (true)
    {
        Console.Write("Wybór: ");
        string? command = Console.ReadLine();

        switch(command)
        {
            case "1":
            case "2":
            case "3":
            case "4":
                return command;

            default:
                Console.WriteLine("Nieznana komenda. Wpisz 1, 2, 3 lub 4.");
            break;
        }
    }
}

void ShowInventory(List<string> items)
{
    Console.WriteLine("Ekwipunek: " + string.Join(", ", items));
}

bool CanAfford(int gold, int price) => gold >= price;

int BuyItem(int gold, int price)
{
    if (!CanAfford(gold, price))
    {
        return gold;
    }

    return gold - price;
}