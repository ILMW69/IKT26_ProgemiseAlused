namespace AnimalLenght
{
    internal class Program
    {
        static void Main(string[] args)
        {
            Console.WriteLine("");

            string[] NAMES = {
                "koer",
                "kass",
                "jänes",
                "sipelgasiil",
                "lendorav",
            };

            int LongestName = NAMES[0].Length;
            string LongestNameStr = NAMES[0];

            for (int i = 0; i < NAMES.Length; i++)
            {
                if (NameLenght(NAMES[i]) > LongestName)
                {
                    LongestName = NameLenght(NAMES[i]);
                    LongestNameStr = NAMES[i];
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
