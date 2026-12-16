namespace DicionaryCountryCode
{
    internal class Program
    {
        static void Main(string[] args)
        {
            var domains = new Dictionary<string, string>()
            {
                {"fi", "Finland"},
                {"se", "Sweden"},
                {"de", "Germany"},
                {"fr", "France"},
                {"es", "Spain"},
            };

            Console.WriteLine("kirjuta oma riigi kood");
            string riigikood = Console.ReadLine();

            if (domains.ContainsKey(riigikood))
            {
                Console.WriteLine("sinu riik on " + domains[riigikood]);
            }
            else
            {
                Console.WriteLine("sellist riigikoodi andmebaasis");
            }

            /*foreach (var domain in domains)
            {
                if (domain.Key == riigikood)
                {
                    Console.WriteLine("sinu riik on " + domain.Value);
                    return;
                }
            }
            Console.WriteLine("sellist riigikoodi andmebaasis");*/
        }
    }
}
