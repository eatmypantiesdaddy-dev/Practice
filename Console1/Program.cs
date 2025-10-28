// See https://aka.ms/new-console-template for more information
Console.WriteLine("Hello, World!");

Console.WriteLine("Hello, World!");
Console.WriteLine("Кулькулятор");
Console.WriteLine("Введите первое число:");
int a = int.Parse(Console.ReadLine());
Console.WriteLine("Введите второе число:");
int b = int.Parse(Console.ReadLine());

Console.WriteLine("Выберите действие (сложение, вычитание, деление, умножение)");
string word = Console.ReadLine();

switch (word)
{
    case "сложение":
        int c = a + b;
        Console.WriteLine(c);
        break;

    case "вычитание":
        int d = a - b;
        Console.WriteLine(d);
        break;

    case "деление":
        int e = a / b;
        Console.WriteLine(e);
        break;

    case "умножение":
        int f = a * b;
        Console.WriteLine(f);
        break;