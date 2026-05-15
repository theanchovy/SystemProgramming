using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace HomeWork2._2
{
    public interface IATM
    {
        decimal Balance { get; }
        bool Deposit(decimal amount);
        bool Withdraw(decimal amount);
    }
}
