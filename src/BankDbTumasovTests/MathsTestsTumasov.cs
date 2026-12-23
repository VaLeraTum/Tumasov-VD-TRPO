using System;
using BankDbTumasov;
using Microsoft.VisualStudio.TestTools.UnitTesting;
namespace BankDbTumasovTests
{
    [TestClass]
    public class MathsTestsTumasov
    {
        public TestContext TestContext { get; set; }

        [TestMethod]
        [DeploymentItem("NumbersTumasov.xml")]
        [DataSource("Microsoft.VisualStudio.TestTools.DataSource.XML",
            "|DataDirectory|\\NumbersTumasov.xml", "RowTumasov",
            DataAccessMethod.Sequential)]
        public void AddFromXmlTumasov()
        {
            var row = TestContext.DataRow;
            int a = Convert.ToInt32(row["FirstTumasov"]);
            int b = Convert.ToInt32(row["SecondTumasov"]);
            int expected = Convert.ToInt32(row["ExpectedTumasov"]);
            int actual = new MathsTumasov().AddIntegers(a, b);
            TestContext.WriteLine("Tumasov: {0} + ({1}) = {2}, expected {3}",
                                  a, b, actual, expected);
            Assert.AreEqual(expected, actual, "Tumasov: {0}, {1}", a, b);
        }

        [TestMethod]
        [ExpectedException(typeof(OverflowException))]
        public void OverflowTumasov()
        {
            new MathsTumasov().AddIntegers(int.MaxValue, 1);
        }
    }
}

