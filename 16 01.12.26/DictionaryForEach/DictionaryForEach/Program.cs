namespace DictionaryForEach
{
    internal class Program
    {
        static void Main(string[] args)
        {
            Console.WriteLine("Hello, World!");

            var domains = new Dictionary<string, string>()
            {
                {"fi", "Finland"},
                {"se", "Sweden"},
                {"de", "Germany"},
                {"fr", "France"},
                {"es", "Spain"},
            };

            var num = 0;
            foreach (var domain in domains)
            {
                num++;
                Console.WriteLine($"{domain.Key} - {domain.Value} - {num}");
            }

            Console.WriteLine();

            var num2 = 0;
            foreach (var domain in domains)
            {
                num2--;
                Console.WriteLine($"{domain.Key} - {domain.Value} - {num2}");
            }
        }
    }
}
