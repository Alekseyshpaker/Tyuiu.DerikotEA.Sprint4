using Tyuiu.DerikotEA.Sprint4.Task5.V13.Lib;

namespace Tyuiu.DerikotEA.Sprint4.Task5.V13.Test
{
    [TestClass]
    public class DataServiceTest
    {
        [TestMethod]
        public void ValidCalculate()
        {
            DataService ds = new DataService();

            int[,] matrix = new int[5, 5]
            {
                { -2,  5,  0, -1,  3 },
                {  4, -2,  2,  1,  0 },
                { -1,  3, -2,  4,  5 },
                {  0,  1,  2, -1, -2 },
                {  5, -1,  0,  3,  2 }
            };

            int[,] wait = new int[5, 5]
            {
                { 0, 5, 0, 0, 3 },
                { 4, 0, 2, 1, 0 },
                { 0, 3, 0, 4, 5 },
                { 0, 1, 2, 0, 0 },
                { 5, 0, 0, 3, 2 }
            };

            int[,] res = ds.Calculate(matrix);
            CollectionAssert.AreEqual(wait, res);
        }
    }
}
