
Console.WriteLine("Välkommen till mitt program.");

Console.WriteLine("Vad heter du?");

string namn = Console.ReadLine();

Console.WriteLine($"Hej {namn}, hur gammal är du?");

string alder = Console.ReadLine();
int age = Convert.ToInt32(alder);

Console.WriteLine($"Om ett år är du {age + 1} år gammal.");

if (age < 18)
{
    Console.WriteLine("Du är fortfarande ung.");
}
else
{
    Console.WriteLine("Du är vuxen.");
}

Console.WriteLine("Vad heter huvudstaden i sverige?");
string huvudstad = Console.ReadLine();
if(huvudstad == "Stockholm")
{
    Console.WriteLine("Korrekt!");
}
else
{
    Console.WriteLine("Fel, huvudstaden i Sverige är Stockholm.");
}