static int Attack(string heroName, string alienName, int heroHP, int alienHP, int heroDMG, int alienDMG)
{
    while (heroHP > 0 && alienHP > 0)
    {
        Console.Clear();
        heroHP = heroHP - alienDMG;
        alienHP = alienHP - heroDMG;

        if (heroHP < 0)
        {
            heroHP = 0;
        }
        if (alienHP < 0)  {
            alienHP = 0;
        }

        Console.WriteLine(heroName + " gjorde " + heroDMG + " skada på " + alienName + " och hjälten har " + heroHP + " liv kvar");
        Console.WriteLine(alienName + " gjorde " + alienDMG + " skada på " + heroName + " och fienden har " + alienHP + " liv kvar");
        Console.ReadLine();
    }
    Console.Clear();
    if (heroHP > alienHP)
    {
        Console.WriteLine(heroName + " vann!");
        Console.ReadLine();
    }
    if (heroHP < alienHP)
    {
        Console.WriteLine(alienName + " vann!");
        Console.ReadLine();
    }

    if (heroHP == alienHP)
    {
        Console.WriteLine("Det blev ovadgjort :(");
        Console.ReadLine();
    }

    return 1;
}
Console.WriteLine("Välj din superhjälte");
Console.WriteLine("");
Console.WriteLine("(1) Frozone");
Console.WriteLine("(2) Supermannen");
Console.WriteLine("(3) Tor");

string val = Console.ReadLine();
int intVal = 0;

int[] tal = [];

bool success = int.TryParse(val, out intVal);

while (success == false || intVal > 4 || intVal < 1)
{
    Console.WriteLine("Ange en siffra från 1 till 3");

    val = Console.ReadLine();
    success = int.TryParse(val, out intVal);
}

if (success)
{
    Superhero superhjälte = new Superhero();
    if (intVal == 1)
    {
        superhjälte.name = "Frozone";
        superhjälte.hp = 125;
        superhjälte.styrka = 30;
    }
    if (intVal == 2)
    {
        superhjälte.name = "Supermannen";
        superhjälte.hp = 200;
        superhjälte.styrka = 75;
    }
    if (intVal == 3)
    {
        superhjälte.name = "Tor";
        superhjälte.hp = 175;
        superhjälte.styrka = 50;
    }

    Alien alien = new Alien();

    int randomAlien = Random.Shared.Next(1, 3);

    if (randomAlien == 1)
    {
        alien.name = "Martian";
        alien.hp = 300;
        alien.styrka = 30;
    }
    if (randomAlien == 2)
    {
        alien.name = "Nova";
        alien.hp = 100;
        alien.styrka = 70;
    }
    if (randomAlien == 3)
    {
        alien.name = "Orion";
        alien.hp = 200;
        alien.styrka = 80;
    }

    Console.Clear();

    Console.WriteLine(superhjälte.name + " VS " + alien.name);
    Console.WriteLine("Tryck ENTER för att fortsätta");
    Console.ReadLine();

    Attack(superhjälte.name, alien.name, superhjälte.hp, alien.hp, superhjälte.styrka, alien.styrka);


}
