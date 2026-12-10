using System.Reflection.Metadata.Ecma335;
using System.Runtime.CompilerServices;

namespace ConsoleAppFicheHeros
{
    internal class Program
    {
        static void AfficherFiche(string pseudo, string classe, string serveur, int niveau)
        {
            Console.WriteLine("==============================");
            Console.WriteLine($"Pseudo : {pseudo}.{classe}.{serveur}");
            Console.WriteLine($"Niveau : {niveau}");
            Console.WriteLine($"XP pour le niveau suivant : {niveau * 100 + 190}");
            Console.WriteLine("==============================");
        }

        static void Main(string[] args)
        {
            Console.WriteLine("Entrez le pseudo du héros :");
            string pseudo = Console.ReadLine();

            Console.WriteLine("Entrez la classe du héros :");
            String classe = Console.ReadLine();

            Console.WriteLine("Entrez le serveur du héros :");
            String serveur = Console.ReadLine();

            Console.WriteLine("Entrez le niveau du héros :");
            int niveau = int.Parse(Console.ReadLine());

            AfficherFiche(pseudo, classe, serveur, niveau);
        }
    }
}