using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace BankOOP
{
    public class BankAccount
    {
        public string Owner { get; set; }
        public Guid AccountNumber { get; set; }
        public decimal balance { get; protected set; }

        public BankAccount(string Owner )
        {
            this.Owner = Owner;
            balance = 0;
            AccountNumber = Guid.NewGuid();
        }

        public virtual string Deposit(decimal amount)
        {
            if(amount <= 0)
            {
                return "Invalid amount";
            }
            
            if(amount > 5000)
            {
                return "Amount is too large for deposit";
            }

            balance += amount;

            return amount+"$ has been successfully deposited";
        }


        public string withdraw(decimal amount)
        {
            if (amount <= 0)
            {
                return "Invalid amount";
            }

            if (amount > 1000)
            {
                return "Amount is too large for withdraw";
            }

            if(amount > balance)
            {
                return "insufficiant balance in your bank account";
            }

            balance -= amount;

            return amount + "$ has been successfully withdrawn";
        }


    }
}
