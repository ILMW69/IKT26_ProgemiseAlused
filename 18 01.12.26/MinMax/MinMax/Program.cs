namespace MinMax
{
    internal class Program
    {
        static void Main(string[] args)
        {
            Console.WriteLine("List, numbers");

            int[] numbers = new int[10] { 1, 10, 15, 7, 22, 3, 35, 78, 34, 2 };


            Array.Reverse(numbers);
            Array.Sort(numbers);
            foreach (var number in numbers)
            {
                Console.WriteLine(number);
            }
        }
    }
}
