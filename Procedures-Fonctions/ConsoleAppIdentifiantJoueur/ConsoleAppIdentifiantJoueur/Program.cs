namespace ConsoleAppIdentifiantJoueur
{
    internal class Program
    {
        static string TagJoueur(string pseudo, string classe, string serveur)
        {
            return $"{pseudo}.{classe}@{serveur}";
        }

        static void Main(string[] args)
        {
            Console.WriteLine("Entrez votre pseudo :");
            string pseudo = Console.ReadLine();

            Console.WriteLine("Entrez votre classe :");
            string classe = Console.ReadLine();

            Console.WriteLine("Entrez votre serveur :");
            string serveur = Console.ReadLine();

            Console.WriteLine(TagJoueur(pseudo, classe, serveur));

            Console.WriteLine("Votre tag de joueur est : " + TagJoueur(pseudo, classe, serveur));

            int niveau_utilisateur = 0;
            Console.WriteLine("Saisissez votre niveau :");
            niveau_utilisateur = int.Parse(Console.ReadLine());
        }
    }
}
