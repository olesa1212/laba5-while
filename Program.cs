Console.WriteLine("введите число a");
int a = Convert.ToInt32(Console.ReadLine());
Console.WriteLine("введите число b");
int b = Convert.ToInt32(Console.ReadLine());
Console.WriteLine("введите число c");
int c = Convert.ToInt32(Console.ReadLine());
Console.WriteLine("введите число d");
int d = Convert.ToInt32(Console.ReadLine());
int s = 0;
int i = c;
if (a <= b && b <= c && c <= d)
{
    while (i >= c && i <= d)
    {
        if (i % 2 != 0)
        {
            s += i;
        }
        i++;
    }
    Console.WriteLine(s);
}
else
{
    Console.WriteLine("Нарушение условия задачи");
}
