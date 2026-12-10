namespace ConsoleAppQueteFonctions
{
    internal class Program
    {

        static int ExperienceRequise(int niveau)
        {
            int resultat = (20 * niveau * niveau) + (30 * niveau) + 50;
            return resultat;
        }

        static void Main(string[] args)
        {
           
            int niveau_utilisateur = 0;
            Console.WriteLine("Saisissez votre niveau : ");
            niveau_utilisateur = int.Parse(Console.ReadLine());

            Console.WriteLine(ExperienceRequise(niveau_utilisateur));

        }
    }
}