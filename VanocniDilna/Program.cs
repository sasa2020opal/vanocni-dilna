namespace VanocniDilna;

class Program
{
    static void Main(string[] args)
    {
        Console.OutputEncoding = System.Text.Encoding.UTF8;
        Console.WriteLine("Veselé Vánoce!");



        List<string> _seznamDarku = new List<string>();
        
        while (true)
        {
            Console.WriteLine("co Ježíšek nadělí");
            string input = Console.ReadLine();
            if (input == "")
            {
                break;
            }
            _seznamDarku.Add(input);
        }

        int index = 0;
        foreach (var darek in _seznamDarku)
        {
            index++;
            Console.WriteLine($"{index}) {darek}");
        }
        Console.WriteLine($"Celkem {index} darku");
        Console.ReadLine();
    }
}