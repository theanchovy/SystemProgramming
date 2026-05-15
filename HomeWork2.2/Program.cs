using System;
using System.Threading.Tasks;
using HomeWork2._2;

class Program
{
    static async Task Main(string[] args)
    {
        var atm = new ATM(1000m); // Начальный баланс 1000

        Console.WriteLine("Начальный баланс: " + atm.Balance);
        Console.WriteLine("\nЗапуск параллельных операций...");

        // Создаём несколько задач для параллельных операций
        var tasks = new Task[]
        {
            Task.Run(() => PerformOperations(atm, "Клиент 1")),
            Task.Run(() => PerformOperations(atm, "Клиент 2")),
            Task.Run(() => PerformOperations(atm, "Клиент 3"))
        };

        await Task.WhenAll(tasks);

        Console.WriteLine($"\nФинальный баланс: {atm.Balance}");
    }

    static void PerformOperations(ATM atm, string clientName)
    {
        Random random = new Random();

        for (int i = 0; i < 5; i++)
        {
            // Случайная операция: 50 % пополнение, 50 % списание
            bool isDeposit = random.Next(2) == 0;
            decimal amount = random.Next(1, 500);

            if (isDeposit)
            {
                atm.Deposit(amount);
            }
            else
            {
                atm.Withdraw(amount);
            }

            Thread.Sleep(100); // Имитация задержки между операциями
        }
    }
}