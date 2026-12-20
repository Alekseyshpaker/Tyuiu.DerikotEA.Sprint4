using Tyuiu.DerikotEA.Sprint4.Task2.V2.Lib;

namespace Tyuiu.DerikotEA.Sprint4.Task2.V2.Test
{
    [TestClass]
    public class DataServiceTest
    {
        [TestMethod]
        public void ValidCalculate()
        {
            DataService ds = new DataService();
            int[] array = { 1, 2, 3, 4, 5, 6, 7, 8, 1, 2, 3 };
            int res = ds.Calculate(array);
            Assert.AreEqual(315, res);
        }
    }
}
