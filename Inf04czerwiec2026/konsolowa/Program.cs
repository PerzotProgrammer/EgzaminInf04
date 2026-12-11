namespace konsolowa
{
    internal class Program
    {
        static void Main(string[] args)
        {
            for (int i = 0; i < 5; i++)
                Console.WriteLine($"Hasło {i + 1}: {GeneratorHasla.Generuj()}");
        }
    }
}
