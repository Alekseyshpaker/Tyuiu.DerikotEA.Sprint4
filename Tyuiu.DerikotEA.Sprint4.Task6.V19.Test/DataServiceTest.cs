using Tyuiu.DerikotEA.Sprint4.Task6.V19.Lib;

namespace Tyuiu.DerikotEA.Sprint4.Task6.V19.Test
{
    [TestClass]
    public class DataServiceTest
    {
        [TestMethod]
        public void ValidCalculate()
        {
            DataService ds = new DataService();
            string[] array = { "Chrome", "Firefox", "Safari", "Opera", "Edge", "Internet Explorer", "Brave" };
            int res = ds.Calculate(array);
            Assert.AreEqual(4, res);
        }
    }
}
