Random random = new Random();
int secretNumber = random.Next(1, 101);
int b = 0;
int c = 0;

Console.WriteLine("загадано число от 1 до 100 ");
while (b != secretNumber)
{
    Console.WriteLine("число");
    b = Convert.ToInt32(Console.ReadLine());
    c++;
    if (b < secretNumber)
    {
        Console.WriteLine("загаданное число больше");
    }else if (b > secretNumber)
    {
        Console.WriteLine("загаданное число меньше");
    }
}
Console.WriteLine("вы угадали "+ secretNumber + " за "+ c +"попыток");
Console.ReadLine();