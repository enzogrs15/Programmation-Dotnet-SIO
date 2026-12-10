namespace ConsoleAppBlasonHeros
{
    internal class Program
    {
        static string AfficherBlason(string prenom, string nom)
        {
            return $"{prenom[0]} {nom[0]}";
        }
        static void Main(string[] args)
        {
            Console.WriteLine("Entrez le prénom du héros :");
            string prenom = Console.ReadLine();
            Console.WriteLine("Entrez le nom du héros :");
            string nom = Console.ReadLine();
            string blason = AfficherBlason(prenom, nom);
            Console.WriteLine($"Le blason du héros est : {blason}");
        }
    }
}
