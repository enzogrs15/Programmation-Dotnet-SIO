namespace ConsoleAppPuissance4
{
    internal class Program
    {

        // Initialisation le plateau de jeu

        static void NewGame(int[,] tab)
        {
            for (int i = 0; i < tab.GetLength(0); i++)
            {
                for (int j = 0; j < tab.GetLength(1); j++)
                {
                    tab[i, j] = 0;
                }
            }
        }

        // Affichage du plateau de jeu

        static void DisplayGame(int[,] tab)
        {
            for (int i = 0; i < tab.GetLength(0); i++)
            {
                for (int j = 0; j < tab.GetLength(1); j++)
                { 
                    if (tab[i, j] == 0)
                    { 
                        Console.Write("[0]");
                    }
                    else
                    {
                        Console.Write("[" + PlayerToChar(tab[i, j]) + "]");
                    }
                }
                Console.WriteLine();
            }
}
        static char PlayerToChar(int player)
        {
            return player == 1 ? 'X' : 'O';
        }

        static void Main(string[] args)
        {
            int[,] tab = new int[6, 7]; // tableau de 6 lignes et 7 colonnes
            NewGame(tab); // Initialisation du plateau de jeu
            DisplayGame(tab); // Affichage du plateau de jeu
            char player1Char = PlayerToChar(1); // Conversion du joueur 1 en caractère
            char player2Char = PlayerToChar(2); // Conversion du joueur 2 en caractère

            Console.WriteLine("-1--2--3--4--5--6--7");
        }
    }
}
