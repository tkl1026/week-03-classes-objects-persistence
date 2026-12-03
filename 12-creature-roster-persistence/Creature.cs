public class Creature
{
    public string Name { get; set; }
    public string Species { get; set; }
    public int Energy { get; set; }

    public Creature(string name, string species, int energy)
    {
        Name = name;
        Species = species;
        Energy = energy;
    }

    // TODO: Det er valgfritt om konvertering/parsing legges her
    // eller i egne metoder/klasser. 
    public string LinjeFile()
    {
        return $"{Name}|{Species}|{Energy}";
    }

    public static Creature FromLinjeFile(string linje)
    {
        string[] parts = linje.Split('|');

        if (parts.Length != 3)
        {
            return null;
        }

        if (!int.TryParse(parts[2], out int energy))
        {
            return null;
        }

        return new Creature(parts[0], parts[1], energy);

    }
}
