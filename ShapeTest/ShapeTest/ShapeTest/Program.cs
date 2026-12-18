namespace ShapeTest
{
    internal class Program
    {
        static void Main(string[] args)
        {
            Console.WriteLine("Kirjuta mis kujundit sa tahad.");
            Console.WriteLine("Ring \nRistkülik \nRomb \nRisttahukas");

            //kasutaja valik
            string choice = Console.ReadLine().ToLower();

            // kontrolli kasutaja valikut
            if (choice == "ring")
            {
                CalculateCircle();
            }
            else if (choice == "ristkülik")
            {
                Ristkülik();
            }
            else if (choice == "romb")
            {
                DrawRombus();
            }
            else if (choice == "risttahukas")
            {
                CalculateCuboid();
            }
            else
            {
                Console.WriteLine("sellist valikut pole");
            }
        }

        static void CalculateCircle()
        {
            Console.WriteLine("Kirjuta raadjus");
            double radius = double.Parse(Console.ReadLine());

            double S = Math.PI * Math.Pow(radius, 2);
            double P = 2 * Math.PI * radius;

            Console.WriteLine("pindala on {0} ja ümbermõõt on {1}", Math.Round(S, 2), Math.Round(P, 2));
        }

        static void Ristkülik()
        {
            Console.WriteLine("sisesta mõõdud");
            Console.WriteLine("laius");
            double lenght = double.Parse(Console.ReadLine());

            Console.WriteLine("kõrgus");
            double height = double.Parse(Console.ReadLine());


            double S = lenght * height;
            double P = 2 * (lenght + height);

            Console.WriteLine("pindala on {0} ja ümbermõõt on {1}", Math.Round(S, 2), Math.Round(P, 2));

            for (int i = 1; i <= height; i++)
            {
                for (int j = 1; j <= lenght; j++)
                {
                    Console.Write("* ");
                }
                Console.WriteLine();
            }
        }

        static void DrawRombus()
        {
            Console.WriteLine("sisesta Rombi külje pikkus");
            int side = int.Parse(Console.ReadLine());

            double P = 4 * side;

            Console.WriteLine("ümbermõõt on {0}", Math.Round(P, 2));

            for (int i = 0; i <= side; i++)
            {
                for (int j = 1; j <= side - i; j++)
                {
                    Console.Write(" ");
                }

                for (int j = 1; j <= 2 * i - 1; j++)
                {
                    Console.Write("*");
                }

                Console.Write("\n");
            }
            for (int i = side; i >= 0; i--)
            {
                for (int j = 1; j <= side - i; j++)
                {
                    Console.Write(" ");
                }

                for (int j = 1; j <= 2 * i - 1; j++)
                {
                    Console.Write("*");
                }

                Console.Write("\n");
            }
        }

        static void CalculateCuboid()
        {
            Console.WriteLine("sisesta risttahuka mõõdud");
            Console.WriteLine("kõrgus");
            double h = double.Parse(Console.ReadLine());

            Console.WriteLine("laius");
            double l = double.Parse(Console.ReadLine());

            double side = Math.Sqrt(Math.Pow(h, 2) * Math.Pow(l, 2));

            double V = side * l * h;
            double S = 2 * (side * l + side * h + l * h);

            Console.WriteLine("ristahuka ruumala on {0} ja täispindala on {1}", V, S);
        }
    }
}
