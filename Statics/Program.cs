using Statics;

class Program
{
    static void Main(string[] args)
    {
        string text = "seyidaga123";
        int number = 31;
        Console.WriteLine(number.IsEven());
        Console.WriteLine(number.IsOdd());
        Console.WriteLine(text.HasDigit());
        Console.WriteLine(text.CheckPassword());
        Console.WriteLine(text.Capitalize());
        Console.WriteLine(text.CustomSubstring(2));
        Console.WriteLine(text.CustomSubstring(2,5));
        Console.WriteLine(text.CustomContains("23"));
        Console.WriteLine(text.CustomContains('3'));


    }
}