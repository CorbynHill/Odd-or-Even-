Random number = new Random();
int randomNumber = number.Next(1, 101);
Console.WriteLine(randomNumber);

if (randomNumber % 2 == 0)
{
    Console.WriteLine("The number is even.");
}
else
{
    Console.WriteLine("The number is odd.");
}