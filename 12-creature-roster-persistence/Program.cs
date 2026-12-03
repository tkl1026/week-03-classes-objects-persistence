string path = "creatures.txt";

List<Creature> creatures = new List<Creature>
{
    new Creature("Mora", "Lumen Fox", 72),
    new Creature("Kip", "Dust Eel", 18),
    new Creature("Senn", "Cloud Moth", 41)
};

// TODO: Konverter objektene til linjer og skriv dem til fil.
// TODO: Les filen.
// TODO: Rekonstruer gyldige Creature-objekter i en ny liste.
// TODO: Skriv resultatet.
List<string> linjer = new List<string>();

foreach (Creature creature in creatures)
{
    linjer.Add(creature.LinjeFile());
}

File.WriteAllLines(path, linjer);

string[] lagredeLinjer = File.ReadAllLines(path);

List<Creature> loadedCreatures = new List<Creature>();

foreach (string linje in lagredeLinjer)
{
    Creature creature = Creature.FromLinjeFile(linje);

    if (creature != null)
    {
        loadedCreatures.Add(creature);
    }
}

foreach (Creature creature in loadedCreatures)
{
    Console.WriteLine($"{creature.Name} | {creature.Species} | Energy: {creature.Energy}");
}