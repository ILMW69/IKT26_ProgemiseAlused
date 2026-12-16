namespace MethodCall
{
    internal class Program
    {
        static void Main(string[] args)
        {
            Counter counter = new Counter();

            counter.ShowNumber();
        }

        class Counter
        {
            public int number = 5;

            public void ShowNumber()
            {
                Console.WriteLine(number);
            }
        }
    }
}
