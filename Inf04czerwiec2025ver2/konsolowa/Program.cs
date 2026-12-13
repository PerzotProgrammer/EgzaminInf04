namespace konsolowa
{
    internal class Program
    {
        static void Main(string[] args)
        {
            Console.WriteLine("Szyfr cezara");
            while (true)
            {
                Console.Write("Podaj tekst: ");
                string tekst = Console.ReadLine();
                Console.Write("Podaj przesunięcie: ");
                int p = int.Parse(Console.ReadLine());

                Console.WriteLine($"Tekst: {tekst} przesunięcie: {p}");
                Console.WriteLine($"Wynik: {Cezar.Szyfruj(tekst, p)}");
            }
        }
    }
}
