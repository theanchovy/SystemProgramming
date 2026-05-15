using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace HomeWork2._2
{
    public class ATM : IATM
    {
        private decimal _balance;
        private readonly object _lockObject = new object();
        private static long _transactionCounter = 0;

        public ATM(decimal initialBalance = 0m)
        {
            if (initialBalance < 0)
                throw new ArgumentException("Начальный баланс не может быть отрицательным");
            _balance = initialBalance;
        }

        public decimal Balance => _balance;

        /// <summary>
        /// Пополнение счёта
        /// </summary>
        /// <param name="amount">Сумма пополнения (должна быть > 0)</param>
        /// <returns>true при успешном пополнении, false при ошибке</returns>
        public bool Deposit(decimal amount)
        {
            if (amount <= 0)
            {
                Console.WriteLine($"Ошибка: Сумма пополнения {amount} недопустима");
                return false;
            }

            lock (_lockObject)
            {
                var transactionId = Interlocked.Increment(ref _transactionCounter);
                Console.WriteLine($"Транзакция #{transactionId}: Пополнение на {amount}");

                _balance += amount;
                Console.WriteLine($"Баланс после пополнения: {_balance}");
                return true;
            }
        }

        /// <summary>
        /// Списание средств со счёта
        /// </summary>
        /// <param name="amount">Сумма списания (должна быть > 0 и ≤ балансу)</param>
        /// <returns>true при успешном списании, false при недостатке средств или ошибке</returns>
        public bool Withdraw(decimal amount)
        {
            if (amount <= 0)
            {
                Console.WriteLine($"Ошибка: Сумма списания {amount} недопустима");
                return false;
            }

            lock (_lockObject)
            {
                var transactionId = Interlocked.Increment(ref _transactionCounter);

                if (_balance < amount)
                {
                    Console.WriteLine($"Транзакция #{transactionId}: Отказ в списании {amount}. Недостаточно средств. Баланс: {_balance}");
                    return false;
                }

                _balance -= amount;
                Console.WriteLine($"Транзакция #{transactionId}: Списание {amount}. Баланс после: {_balance}");
                return true;
            }
        }
    }
}
