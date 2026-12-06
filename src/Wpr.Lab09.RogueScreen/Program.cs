using Spectre.Console;
using System.Globalization;
using CsvHelper;
using Wpr.Lab09.RogueScreen;

Console.OutputEncoding = System.Text.Encoding.UTF8;

AnsiConsole.Write(new FigletText("HERO FORGE").Color(Color.Cyan1));
AnsiConsole.MarkupLine("[grey]Kreator bohatera RPG[/]");
AnsiConsole.WriteLine();

var name = AnsiConsole.Ask<string>("Podaj imię bohatera:");

var heroClass = AnsiConsole.Prompt(
    new SelectionPrompt<string>()
        .Title("Wybierz [green]klasę[/] bohatera")
        .AddChoices("Wojownik", "Mag", "Łotrzyk"));

var race = AnsiConsole.Prompt(
    new SelectionPrompt<string>()
        .Title("Wybierz [green]rasę[/] bohatera")
        .AddChoices("Człowiek", "Elf", "Krasnolud"));
var skills = AnsiConsole.Prompt(
    new MultiSelectionPrompt<string>()
        .Title("Wybierz umiejętności")
        .NotRequired()
        .AddChoices("Odwaga", "Magia", "Skradanie", "Alchemia"));

var hero = new Hero(
    name,
    heroClass,
    race,
    skills,
    Health: 20,
    Strength: heroClass == "Wojownik" ? 8 : 5,
    Agility: heroClass == "Łotrzyk" ? 8 : 5,
    Intelligence: heroClass == "Mag" ? 8 : 5);

var heroPanel = new Panel(
    $"[bold cyan]{Markup.Escape(hero.Name)}[/]\n" +
    $"[grey]Rasa:[/] {hero.Race}\n" +
    $"[grey]Klasa:[/] [yellow]{hero.ClassName}[/]\n" +
    $"[grey]Umiejętności:[/] {string.Join(", ", hero.Skill)}")
{
    Header = new PanelHeader(" [bold]BOHATER[/] "),
    Border = BoxBorder.Rounded,
    Expand = false
};

AnsiConsole.Write(heroPanel);

var stats = new Table()
    .Border(TableBorder.Rounded)
    .AddColumn("[bold]Cecha[/]")
    .AddColumn("[bold]Wartość[/]")
    .AddColumn("[bold]Opis[/]");

stats.AddRow("Zdrowie", hero.Health.ToString(), "Punkty życia");
stats.AddRow("Siła", hero.Strength.ToString(), "Obrażenia fizyczne");
stats.AddRow("Zręczność", hero.Agility.ToString(), "Szybkość i unik");
stats.AddRow("Inteligencja", hero.Intelligence.ToString(), "Moc zaklęć");
AnsiConsole.Write(stats);

var chart = new BarChart()
    .Width(60)
    .Label("STATYSTYKI BOHATERA")
    .CenterLabel();

chart.AddItem("Siła", hero.Strength, Color.Red);
chart.AddItem("Zręczność", hero.Agility, Color.Green);
chart.AddItem("Inteligencja", hero.Intelligence, Color.Blue);

AnsiConsole.Write(chart);

AnsiConsole.Progress()
    .Start(ctx =>
    {
        var identity = ctx.AddTask("Tożsamość");
        var statistics = ctx.AddTask("Statystyki");
        var equipment = ctx.AddTask("Wyposażenie");

        identity.Increment(100);
        statistics.Increment(100);
        equipment.Increment(100);
    });

Console.WriteLine();
AnsiConsole.MarkupLine(
    $"Bohater [bold cyan]{Markup.Escape(hero.Name)}[/] " +
    $"jest gotowy jako [yellow]{hero.ClassName}[/].");

AnsiConsole.MarkupLine("[grey]Następny krok: przygotowanie statystyk...[/]");

static List<Monster> LoadMonsters()
{
    var path = Path.Combine(
        AppContext.BaseDirectory,
        "Data",
        "monsters.csv");

    using var reader = new StreamReader(path);
    using var csv = new CsvReader(reader, CultureInfo.InvariantCulture);

    return csv.GetRecords<Monster>().ToList();
}

var monsters = LoadMonsters();

var enemyCards = monsters
    .Select(monster => new Panel(
        $"[bold]{Markup.Escape(monster.Symbol.ToString())}[/] " +
        $"[bold]{Markup.Escape(monster.Name)}[/]\n" +
        $"[grey]HP:[/] {monster.Health}\n" +
        $"[grey]Zagrożenie:[/] {Markup.Escape(monster.Threat)}")
    {
        Header = new PanelHeader($" [bold]{Markup.Escape(monster.Name)}[/] "),
        Border = BoxBorder.Rounded,
        Expand = true
    })
    .ToList();

AnsiConsole.Write(new Columns(enemyCards));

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

