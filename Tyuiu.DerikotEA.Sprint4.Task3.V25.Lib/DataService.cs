using tyuiu.cources.programming.interfaces.Sprint4;

namespace Tyuiu.DerikotEA.Sprint4.Task3.V25.Lib
{
    public class DataService : ISprint4Task3V25
    {
        public int Calculate(int[,] array)
        {
            int rows = array.GetUpperBound(0) + 1;
            int mult = 1;

            for (int i = 0; i < rows; i++)
            {
                mult *= array[i, 3];
            }

            return mult;
        }
    }
}
