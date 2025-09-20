namespace es_19._14
{
    internal class Program
    {
        static void Main(string[] args)
        {
            List<int> numbers = new();
            for (int i = 0; i < 30; i++)
            {
                if (i % 2 == 0)
                    numbers.Add(0);
                else
                    numbers.Add(1);
            }
            foreach (var number in numbers)
            {
                Console.Write($"{number},");
            }
        }
    }
}
