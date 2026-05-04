using System.Runtime.InteropServices;
public class Program
{

    [DllImport("SimpleMath.dll", EntryPoint = "Add")]
    public static extern int Add(int a, int b);

    [DllImport("SimpleMath.dll", EntryPoint = "Sub")]
    public static extern int Sub(int a, int b);

    [DllImport("SimpleMath.dll", EntryPoint = "Mul")]
    public static extern int Mul(int a, int b);

    [DllImport("SimpleMath.dll", EntryPoint = "Div")]
    public static extern int Div(int a, int b);
    public static void Main()
    {
        Console.WriteLine("Введите первое число");
        var firstNumber = int.Parse(Console.ReadLine());

        Console.WriteLine("Введите второе число");
        var secondNumber = int.Parse(Console.ReadLine());

        var result = Add(firstNumber, secondNumber);
        Console.WriteLine(result);

        result = Sub(firstNumber, secondNumber);
        Console.WriteLine(result);

        result = Mul(firstNumber, secondNumber);
        Console.WriteLine(result);

        result = Div(firstNumber, secondNumber);
        Console.WriteLine(result);
    }
}