using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace BankOOP
{
    public class SavingAccount : BankAccount
    {
        public decimal InterestRate { get; set; }

        public SavingAccount(string Owner, decimal interestRate) : base(Owner+" ("+interestRate+" %)")
        {
            InterestRate = interestRate;
        }

        public override string Deposit(decimal amount)
        {
            if (amount <= 0)
            {
                return "Invalid amount";
            }

            if (amount > 5000)
            {
                return "Amount is too large for deposit";
            }

            decimal interestAmount = amount + (InterestRate / 100) * amount;


            balance += amount + interestAmount;

            return amount + "$ has been successfully deposited";
        }



    }
}
