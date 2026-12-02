class CharacterCreator
{
    const int StartingGuld = 50; // startguld
    const int HpPotPrice = 10; // pris per HpPot
static void Main()
{   
    string name;
    Console.WriteLine("vad ska din karaktär heta");
    name = Console.ReadLine() ?? "";

    string klass;
    Console.WriteLine("vad är din klass");
    klass = Console.ReadLine() ?? "";
    
    string weapon;
    Console.WriteLine("vilket vapen ska du ha");
    weapon = Console.ReadLine() ?? "";

    string HpPot;
    Console.WriteLine("hur många hpPot vill du köpa");
    HpPot = Console.ReadLine() ?? "";
    Console.WriteLine($"Du vill köpa {HpPot} hpPot.");

    Console.Clear();

    int amountOfHpPot = int.Parse(HpPot);
    Console.WriteLine($"Du köper {amountOfHpPot} st");

    int totalCost = amountOfHpPot * HpPotPrice; // räkna ut 

    Console.WriteLine($"Du köper {amountOfHpPot} st för {totalCost} guld.");

    int guld = StartingGuld;
    if (totalCost > guld) // kolla så spelaren har råd
    {
        Console.WriteLine($"Du har inte råd! Du har {guld} guld, det kostar {totalCost}.");    
    }
    else
        {
            guld -= totalCost;
            Console.WriteLine($"Köpt! Kvar: {guld} guld.");
        }

        PrintCharacterCard(name, klass, weapon, amountOfHpPot, guld);
    }
    static void PrintCharacterCard(string name, string klass, string weapon, int amountOfHpPot, int guld)
    {
        Console.WriteLine("Karaktärskort:");
        Console.WriteLine($"Namn: {name}");
        Console.WriteLine($"Klass: {klass}");
        Console.WriteLine($"Vapen: {weapon}");
        Console.WriteLine($"HpPot: {amountOfHpPot}");
        Console.WriteLine($"Guld: {guld}");
        Console.WriteLine("================================");
    }

    static string Ask(string prompt)
    {
        Console.WriteLine(prompt);
        return Console.ReadLine() ?? "";
    }   

    static int AskForInt(string prompt)
    {
        while (true)
        {
            Console.WriteLine(prompt);
            string input = Console.ReadLine() ?? "";
            if (int.TryParse(input, out int value) && value >= 0)
                return value;
                Console.WriteLine("Ange ett giltigt heltalお願いｗ");
        }
    }
    
    /*
    Console.WriteLine("")
    int amountOfHpPotion;
    */
    
   
}