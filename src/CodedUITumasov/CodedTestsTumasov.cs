using System.IO;
using Microsoft.VisualStudio.TestTools.UITesting;
using Microsoft.VisualStudio.TestTools.UnitTesting;

namespace CodedUITumasov
{
    [CodedUITest]
    public class CodedTestsTumasov
    {
        public TestContext TestContext { get; set; }
        private ApplicationUnderTest appTumasov;
        private UIMapTumasov mapTumasov;
        private string FolderTumasov {
            get { return Path.GetDirectoryName(typeof(CodedTestsTumasov).Assembly.Location); }
        }

        [TestInitialize]
        public void StartTumasov()
        {
            appTumasov = ApplicationUnderTest.Launch(
                Path.Combine(FolderTumasov, "CalculatorTumasov.exe"));
            mapTumasov = new UIMapTumasov(); mapTumasov.UseAutomationTumasov = TestContext == null;
        }

        [TestMethod]
        public void SumAndClearTumasov()
        {
            mapTumasov.CalculateTumasov("7", "2");
            Assert.AreEqual("9", mapTumasov.ResultTumasov.Text);
            mapTumasov.ClickTumasov(mapTumasov.ClearTumasov);
            Assert.AreEqual("", mapTumasov.FirstTumasov.Text);
            Assert.AreEqual("", mapTumasov.SecondTumasov.Text);
            Assert.AreEqual("", mapTumasov.ResultTumasov.Text);
        }

        [DataSource("Microsoft.VisualStudio.TestTools.DataSource.XML",
            "|DataDirectory|\\UiDataTumasov.xml", "RowTumasov",
            DataAccessMethod.Sequential)]
        [DeploymentItem("UiDataTumasov.xml"), TestMethod]
        public void UiFromXmlTumasov()
        {
            var row = TestContext.DataRow;
            VerifyRowTumasov(row["FirstTumasov"].ToString(),
                row["SecondTumasov"].ToString(), row["ExpectedTumasov"].ToString());
        }

        public void VerifyRowTumasov(string first, string second, string expected)
        {
            mapTumasov.CalculateTumasov(first, second);
            string actual = mapTumasov.ResultTumasov.Text;
            System.Console.WriteLine("Tumasov {0} + ({1}) expected={2} actual={3}",
                first, second, expected, actual);
            Assert.AreEqual(expected, actual);
        }

        [TestCleanup]
        public void CloseTumasov()
        {
            if (appTumasov != null) appTumasov.Close();
        }
    }
}


