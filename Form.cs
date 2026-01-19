
class Form
{
    public static void GetForm()
    {
        System.Console.Write("Введите имя: ");
        string name = Console.ReadLine()!;
        System.Console.Write("Введите фамилию: ");
        string surname = Console.ReadLine()!;
        System.Console.WriteLine($"Ваше имяЖ {name}\nВаше фамилие: {surname}");
        Console.ReadLine();
    }
}