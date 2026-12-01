namespace RectangleFor
{
    internal class Program
    {
        static void Main(string[] args)
        {
            Console.WriteLine("sisesta pikkus");
            int lenght = int.Parse(Console.ReadLine());

            Console.WriteLine("sisesta kõrgus");
            int height = int.Parse(Console.ReadLine());


            for (int y = 1; y <= height; y++)
            {
                for (int x = 1; x < lenght; x++)
                {
                    string mark;
                    if (x == y || x + y <= +1)
                    {
                        mark = "* ";
                    }
                    else
                    {
                        mark = "* ";
                    }
                    Console.Write(mark);
                }
                Console.WriteLine();
            }
        }
    }
}
