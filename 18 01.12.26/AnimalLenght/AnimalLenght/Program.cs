namespace AnimalLenght
{
    internal class Program
    {
        static void Main(string[] args)
        {
            Console.WriteLine("");

            string[] names = {
                "koer",
                "kass",
                "jänes",
                "sipelgasiil",
                "lendorav",
            };

            int LongestName = names[0].Length;
            string LongestNameStr = names[0];

            for (int i = 0; i < names.Length; i++)
            {
                if (NameLenght(names[i]) > LongestName)
                {
                    LongestName = NameLenght(names[i]);
                    LongestNameStr = names[i];
                }
            }

            Console.WriteLine($"kõige pikema nimega loom oli {LongestNameStr}, kelle tähemärke on kokku {LongestName}");
        }

        static int NameLenght(string name)
        {
            return name.Length;
        }
    }
}
