namespace MethodCallIfParam
{
    internal class Program
    {
        static void Main(string[] args)
        {
            Console.WriteLine("vali teema");
            Console.WriteLine("1 vanus");
            Console.WriteLine("2 liitmine");

            Program pro = new();

            string choice = Console.ReadLine();

            if (choice == "1")
            {
                Console.WriteLine(pro.intro("Mihkel", 3));
            }
            else if (choice == "2")
            {
                Console.WriteLine(pro.Adding(2, 5));
            }
        }

        public string intro(string name, int age)
        {
            return "su nimi on " + name + "ja su vanus on " + age;
        }

        public int Adding(int num1, int num2)
        {
            return num1 + num2;
        }
    }
}
