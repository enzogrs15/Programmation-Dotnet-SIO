namespace ConsoleAppPuissance4
{
    internal class Program
    {

        // Initialise le plateau de jeu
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

        // Affiche le plateau de jeu
        static void DisplayGame(int[,] tab)
        {
            for (int i = 0; i < tab.GetLength(0); i++)
            {
                for (int j = 0; j < tab.GetLength(1); j++)
                {

                    Console.Write("[ " + PlayerToChar(tab[i, j]) + " ]");

                }
                Console.WriteLine();

            }
            Console.WriteLine("--1----2----3----4----5----6----7--");
        }

        // Passe au joueur suivant
        static int NextPlayer(int player)
        {
            if (player == 1)
            {
                return 2;
            }
            else
            {
                return 1;
            }

        }

        static char PlayerToChar(int player)
        {

            if (player == 1)
            {
                return 'X';
            }
            else if (player == 2)
            {
                return 'O';
            }
            else
            {
                return ' ';
            }


        }

        // Renvoie vrai si une colonne est pleine
        static bool IsFull(int[,] tab, int colonne)
        {
            if (tab[0, colonne] != 0)
            {
                return true;
            }
            else
            {
                return false;
            }
        }

        // Ajoute un pion du joueur -player- dans la colonne -colonne- du jeu
        static void PlayColumn(int[,] tab, int colonne, int player)
        {
            if (!IsFull(tab, colonne))
            {
                for (int i = tab.GetLength(0) - 1; i >= 0; i--)
                {
                    if (tab[i, colonne] == 0)
                    {
                        tab[i, colonne] = player;
                        break;
                    }
                }
            }
            else
            {
                Console.WriteLine("Colonne pleine !");
            }
        }



        // Renvoie vrai si 4 pions sont alignés verticalement
        static bool VerticalAlign(int[,] gameTab)
        {
            do
            {
                for (int i = 0; i < gameTab.GetLength(0) - 3; i++)
                {
                    for (int j = 0; j < gameTab.GetLength(1); j++)
                    {
                        if (gameTab[i, j] != 0 && gameTab[i, j] == gameTab[i + 1, j] && gameTab[i, j] == gameTab[i + 2, j] && gameTab[i, j] == gameTab[i + 3, j])
                        {
                            Console.WriteLine("Le joueur " + gameTab[i, j] + " a gagné !");
                            return true;
                        }
                    }
                }
            } while (false);
            return false;
        }

        // Renvoie vrai si 4 pions sont alignés horizontalement
        static bool HorizontalAlign(int[,] gameTab)
        {
            do
            {
                for (int i = 0; i < gameTab.GetLength(0); i++)
                {
                    for (int j = 0; j < gameTab.GetLength(1) - 3; j++)
                    {
                        if (gameTab[i, j] != 0 && gameTab[i, j] == gameTab[i, j + 1] && gameTab[i, j] == gameTab[i, j + 2] && gameTab[i, j] == gameTab[i, j + 3])
                        {
                            Console.WriteLine("Le joueur " + gameTab[i, j] + " a gagné !");
                            return true;
                        }
                    }
                }
            } while (false);
            return false;
        }

        // Renvoie vrai si 4 pions sont alignés en diagonale montante vers la droite
        static bool DiagonaleDroiteAlign(int[,] gameTab)
        {
            do
                for (int i = 3; i < gameTab.GetLength(0); i++)
                {
                    for (int j = 0; j < gameTab.GetLength(1) - 3; j++)
                    {
                        if (gameTab[i, j] != 0 && gameTab[i, j] == gameTab[i - 1, j + 1] && gameTab[i, j] == gameTab[i - 2, j + 2] && gameTab[i, j] == gameTab[i - 3, j + 3])
                        {
                            Console.WriteLine("Le joueur " + gameTab[i, j] + " a gagné !");
                            return true;
                        }
                    }
                } while (false);
            return false;
        }


        // Renvoie vrai si 4 pions sont alignés en diagonale montante vers la gauche
        static bool DiagonaleGaucheAlign(int[,] gameTab)
        {
            do
                for (int i = 3; i < gameTab.GetLength(0); i++)
                {
                    for (int j = 3; j < gameTab.GetLength(1); j++)
                    {
                        if (gameTab[i, j] != 0 && gameTab[i, j] == gameTab[i - 1, j - 1] && gameTab[i, j] == gameTab[i - 2, j - 2] && gameTab[i, j] == gameTab[i - 3, j - 3])
                        {
                            Console.WriteLine("Le joueur " + gameTab[i, j] + " a gagné !");
                            return true;
                        }
                    }
                } while (false);
            return false;
        }

        static void Main(string[] args)
        {
            int[,] gameTab = new int[6, 7];   // tableau de 6 lignes et 7 colonnes
            int player = 2; // Joueur 1 commence la partie
            int column;
            NewGame(gameTab); // Initialise le plateau de jeu

            DisplayGame(gameTab); // Affiche le plateau de jeu

            do
            {
                player = NextPlayer(player); // Passe au joueur suivant

                Console.WriteLine("Joueur " + player + " à vous de jouer !");
                Console.WriteLine("Choisissez une colonne (1 à 7) ou 0 pour sortir: ");
                column = int.Parse(Console.ReadLine());

                while (IsFull(gameTab, column - 1) || column < 1 || column > 7)
                {
                    Console.WriteLine("Saisie invalide !");
                    Console.WriteLine("Choisissez une colonne (1 à 7) ou 0 pour sortir: ");
                    column = int.Parse(Console.ReadLine());
                }  // Vérifie que la colonne est valide et pas pleine

                PlayColumn(gameTab, column - 1, player); // Le joueur joue dans la colonne choisie
                Console.Clear();
                DisplayGame(gameTab); // Affiche le plateau de jeu     

            } while (!VerticalAlign(gameTab) && !HorizontalAlign(gameTab) && !DiagonaleDroiteAlign(gameTab) && !DiagonaleGaucheAlign(gameTab));
        }

    }
}