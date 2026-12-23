using System;
namespace BankTumasov
{
    public sealed class BankAccountTumasov
    {
        public const string NegativeTumasov = "Negative amount";
        public const string ExcessTumasov = "Amount exceeds balance";
        public decimal Balance { get; private set; }

        public BankAccountTumasov(decimal initial)
        {
            if (initial < 0) throw new ArgumentOutOfRangeException(nameof(initial));
            Balance = initial;
        }

        public void Debit(decimal amount)
        {
            if (amount < 0)
                throw new ArgumentOutOfRangeException(nameof(amount), amount, NegativeTumasov);
            if (amount > Balance)
                throw new ArgumentOutOfRangeException(nameof(amount), amount, ExcessTumasov);
            Balance -= amount;
        }
    }
}
