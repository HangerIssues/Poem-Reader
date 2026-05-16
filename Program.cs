using System.Text.Json;
using PoemReader;

Poem? poem = JsonSerializer.Deserialize<Poem>(File.ReadAllText("Poem.json"));

Console.WriteLine($"Title: {poem?.Title}");
Console.WriteLine($"Author: {poem?.Author}");
Console.WriteLine("Press Enter to print each line of the poem...");
Console.ReadLine();

try
{
    foreach (string line in poem.Lines)
    {
        Console.WriteLine(line);
        Console.ReadLine();
    }
}
catch (NullReferenceException)
{
    Console.WriteLine("Noone wanted to read Leaves from the Vine, I guess...");
}

Console.WriteLine("Thank you for coming to poetry night!");