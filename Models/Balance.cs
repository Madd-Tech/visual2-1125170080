using System;
using System.Collections.Generic;
using System.Text;

namespace visual2_1125170080.Models
{
    public class Balance
    {
        // Encapsulation: saldo disimpan di field private, hanya bisa diubah lewat Credit/Debit
        private double amount;

        public Guid Id { get; set; } = Guid.NewGuid();
        public Guid? AccountId { get; set; }
        public  Account Account { get; set; }

        public double Amount
        {
            get => amount;
             set
            {
                if (value < 0)
                    throw new ArgumentException("Saldo tidak boleh negatif");
                amount = value;
            }
        }

        public ICollection<BalanceHistory> BalanceHistories { get; set; } = new HashSet<BalanceHistory>();

        public void Credit(double value)
        {
            if (value <= 0)
                throw new ArgumentException("Nominal harus lebih dari 0");
            Amount += value;
        }

        public void Debit(double value)
        {
            if (value <= 0)
                throw new ArgumentException("Nominal harus lebih dari 0");
            if (value > Amount)
                throw new InvalidOperationException("Saldo tidak mencukupi");
            Amount -= value;
        }
    }
}
