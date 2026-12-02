List<Artifact> artifacts = new List<Artifact>();

// TODO: Opprett minst fire Artifact-objekter og legg dem i listen.
// TODO: Skriv Count og alle objektene.
// TODO: Legg til ett ekstra objekt og skriv Count igjen.

artifacts.Add(new Artifact("Diamond", "America", 1));
artifacts.Add(new Artifact("Emerald", "Asia", 2));
artifacts.Add(new Artifact("Ruby", "Europe", 3));
artifacts.Add(new Artifact("Amethyst", "Africa", 4));

Console.WriteLine($"Count: {artifacts.Count}");

foreach (Artifact artifact in artifacts)
{
    Console.WriteLine($"Name: {artifact.Name}");
    Console.WriteLine($"Origin: {artifact.Origin}");
    Console.WriteLine($"Risk: {artifact.Risk}");
    Console.WriteLine();
}

artifacts.Add(new Artifact("Garnet", "Australia", 5));

Console.WriteLine($"Count: {artifacts.Count}");