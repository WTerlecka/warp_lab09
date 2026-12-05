Console.OutputEncoding = System.Text.Encoding.UTF8;

Console.WriteLine("========================================");
Console.WriteLine("        KREATOR BOHATERA RPG");
Console.WriteLine("========================================");
Console.WriteLine();
Console.WriteLine();

var name = ReadRequired("Podaj imię bohatera: ");
var heroClass = ReadChoice("Wybierz klasę", "Wojownik", "Mag", "Łotrzyk");
var race = ReadChoice("Wybierz rasę", "Człowiek", "Elf", "Krasnolud");
var skill = ReadChoice("Wybierz główną umiejętność", "Odwaga", "Magia", "Skradanie");

var hero = new Hero(
    name,
    heroClass,
    race,
    skill,
    Health: 20,
    Strength: heroClass == "Wojownik" ? 8 : 5,
    Agility: heroClass == "Łotrzyk" ? 8 : 5,
    Intelligence: heroClass == "Mag" ? 8 : 5);

Console.WriteLine();
Console.WriteLine("----------------------------------------");
Console.WriteLine("              TWÓJ BOHATER");
Console.WriteLine("----------------------------------------");
Console.WriteLine($"Imię:          {hero.Name}");
Console.WriteLine($"Rasa:          {hero.Race}");
Console.WriteLine($"Klasa:         {hero.ClassName}");
Console.WriteLine($"Umiejętność:   {hero.Skill}");
Console.WriteLine();
Console.WriteLine("STATYSTYKI");
Console.WriteLine($"Zdrowie:       {hero.Health}");
Console.WriteLine($"Siła:          {hero.Strength}");
Console.WriteLine($"Zręczność:     {hero.Agility}");
Console.WriteLine($"Inteligencja:  {hero.Intelligence}");
Console.WriteLine("----------------------------------------");
Console.WriteLine();
Console.WriteLine("Gotowe!");

static string ReadRequired(string prompt)
{
    while (true)
    {
        Console.Write(prompt);
        var value = Console.ReadLine()?.Trim();

        if (!string.IsNullOrWhiteSpace(value))
        {
            return value;
        }

        Console.WriteLine("Wartość nie może być pusta.");
    }
}

static string ReadChoice(string question, params string[] choices)
{
    Console.WriteLine(question + ":");

    for (var index = 0; index < choices.Length; index++)
    {
        Console.WriteLine($"  {index + 1}. {choices[index]}");
    }

    while (true)
    {
        Console.Write("Wpisz numer: ");

        if (int.TryParse(Console.ReadLine(), out var selected)
            && selected >= 1
            && selected <= choices.Length)
        {
            return choices[selected - 1];
        }

        Console.WriteLine("Wybierz jeden z numerów z listy.");
    }
}

