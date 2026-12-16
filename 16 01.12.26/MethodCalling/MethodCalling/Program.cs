namespace MethodCalling
{
    internal class Program
    {
        static void Main(string[] args)
        {
            Console.WriteLine("Saad valida enda meetodi, kui sisestad numbri");

            string i = Console.ReadLine();

            if (i == "1")
            {
                FORLOOP();
            }
            else if (i == "2")
            {
                WHILELOOP();
            }
            else if (i == "3")
            {
                LIITMINE();
            }
            else if (i == "4")
            {
                VANUS();
            }
        }

        static void FORLOOP()
        {
            for (int i = 0; i < 10; i++)
            {
                Console.WriteLine(i);
            }
        }

        static void WHILELOOP()
        {
            int i = 0;
            while (i < 10)
            {
                Console.WriteLine(i);
                i++;
            }
        }

        static void LIITMINE()
        {
            Console.WriteLine("sisesta esimene number");
            int num1 = int.Parse(Console.ReadLine());

            Console.WriteLine("sisesta teine number");
            int num2 = int.Parse(Console.ReadLine());

            Console.WriteLine(num1 + num2);
        }

        static void VANUS()
        {
            Console.WriteLine("mis su vanus on?");

            Console.WriteLine("sinu vanus on " + Console.ReadLine());
        }
    }
}
 