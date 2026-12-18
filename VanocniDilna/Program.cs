namespace VanocniDilna;

class Program
{
    static void Main(string[] args)
    {
        Console.OutputEncoding = System.Text.Encoding.UTF8;
        Console.WriteLine("Veselé Vánoce!");
        
        //List<string> _seznamDarku = new List<string>();
        List<Darek> _seznamDarku = new List<Darek>();
        
        while (true)
        {
            Console.WriteLine("co Ježíšek nadělí");
            string input = Console.ReadLine();
            if (input == "")
            {
                break;
            }
            Console.WriteLine("Zadejte cenu darku: ");
            int cena = int.Parse(Console.ReadLine());
            _seznamDarku.Add(new Darek(input, cena));
        }

        int pocet = 0;
        double celkovaCena = 0;
        foreach (var darek in _seznamDarku)
        {
            pocet++;
            Console.WriteLine($"{pocet}) {darek.Nazev} : {darek.Cena}Kc");
            celkovaCena += darek.Cena;
        }

        Console.WriteLine($"Pocet: {pocet}, Celokva cena: {celkovaCena}");
        
        
        
        /*
        int index = 0;
        foreach (var darek in _seznamDarku)
        {
            index++;
            Console.WriteLine($"{index}) {darek}");
        }
        Console.WriteLine($"Celkem {index} darku");
        */
        Console.ReadLine();
    }
}