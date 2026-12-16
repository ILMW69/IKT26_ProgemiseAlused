namespace ForLoopArray
{
    internal class Program
    {
        static void Main(string[] args)
        {
            string[] textArray = { "H", "e", "l", "l", "o", };

            foreach (string i in textArray)
            {
                Console.WriteLine(i);
            }
        }
    }
}
