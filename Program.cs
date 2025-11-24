
Console.WriteLine("Welcome to: Random Career Generator! Who wanne try?");
var Names = Console.ReadLine();
Console.WriteLine($"Ok! Let's see what career you get!");

Random rand = new Random();
int RandomNumber = rand.Next(0,5);
if(RandomNumber == 0)
{
    Console.WriteLine($"{Names} is now a Devolper");
}
else if(RandomNumber == 1)
{
    Console.WriteLine($"{Names} is now a Gamer");
}
else if(RandomNumber == 2)
{
    Console.WriteLine($"{Names} is now a Football coach");
}
else if(RandomNumber == 3)
{
    Console.WriteLine($"{Names} is now a Cashier");
}
else
{
    Console.WriteLine($"{Names} is now a CEO");
}
