string path = "blackbox.txt";

// TODO: Hvis filen ikke finnes, skriv eksempeldata.
// TODO: Les så alle linjene og skriv dem ut.
if (!File.Exists(path))
{
    string[] linjer =
    {
        "Example line 1",
        "Example line 2",
        "Example line 3"
    };

    File.WriteAllLines(path, linjer);

    Console.WriteLine("File created");
}

string[] lagretLinjer = File.ReadAllLines(path);

foreach (string linje in lagretLinjer)
{
    Console.WriteLine(linje);
}
