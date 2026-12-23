using System;
using BankTumasov;
using Microsoft.VisualStudio.TestTools.UnitTesting;
namespace BankTumasovTests
{
    [TestClass]
    public class BankAccountTestsTumasov
    {
        [TestMethod]
        public void DebitValidTumasov()
        {
            var account = new BankAccountTumasov(11.99m);
            account.Debit(4.55m);
            Assert.AreEqual(7.44m, account.Balance);
        }

        [TestMethod]
        public void DebitNegativeTumasov()
        {
            RejectTumasov(-0.01m, BankAccountTumasov.NegativeTumasov);
        }

        [TestMethod]
        public void DebitExcessTumasov()
        {
            RejectTumasov(12.00m, BankAccountTumasov.ExcessTumasov);
        }

        private static void RejectTumasov(decimal value, string reason)
        {
            var account = new BankAccountTumasov(11.99m);
            try { account.Debit(value); }
            catch (ArgumentOutOfRangeException ex)
            {
                Assert.AreEqual("amount", ex.ParamName);
                Assert.AreEqual(value, (decimal)ex.ActualValue);
                StringAssert.Contains(ex.Message, reason);
                Assert.AreEqual(11.99m, account.Balance);
                return;
            }
            Assert.Fail("Tumasov: expected ArgumentOutOfRangeException");
        }

        [TestMethod]
        public void DebitBoundariesTumasov()
        {
            var account = new BankAccountTumasov(11.99m);
            account.Debit(0m);
            Assert.AreEqual(11.99m, account.Balance);
            account.Debit(11.99m);
            Assert.AreEqual(0m, account.Balance);
        }

        [TestMethod]
        public void NegativeInitialTumasov()
        {
            try { new BankAccountTumasov(-1m); }
            catch (ArgumentOutOfRangeException ex)
            {
                Assert.AreEqual("initial", ex.ParamName);
                return;
            }
            Assert.Fail("Tumasov: expected rejection");
        }
    }
}
