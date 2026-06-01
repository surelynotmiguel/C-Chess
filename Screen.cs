using C_Chess.Model;

namespace C_Chess
{
    internal class Screen
    {

        public static void PrintMatch(ChessMatch match)
        {
            PrintBoard(match.Board);
            Console.WriteLine();
            PrintCapturedPieces(match);
            Console.WriteLine();
            Console.WriteLine($"Turn: {match.Turn}");

            if (!match.Finished)
            {
                Console.WriteLine($"Awaiting {match.CurrentPlayer}'s move...");
                if (match.Checkmate)
                {
                    Console.WriteLine("You are in checkmate!");
                }
            } else
            {
                Console.WriteLine("Checkmate!");
                Console.WriteLine($"Winner: {match.CurrentPlayer}");
            }
        }

        public static void PrintCapturedPieces(ChessMatch match)
        {
            Console.WriteLine("Captured pieces: ");
            Console.Write("Whites: ");
            PrintSet(match.CapturedPieces(Color.White));
            Console.Write("\nBlacks: ");
            ConsoleColor aux = Console.ForegroundColor;
            Console.ForegroundColor = ConsoleColor.Yellow;
            PrintSet(match.CapturedPieces(Color.Black));
            Console.ForegroundColor = aux;
            Console.WriteLine();
        }

        public static void PrintSet(HashSet<Piece> set)
        {
            Console.Write("[ ");
            foreach (Piece piece in set)
            {
                Console.Write($"{piece} ");
            }
            Console.Write("]");
        }

        public static void PrintBoard(Board board) 
        {
            for (int i = 0; i < board.Lines; i++)
            {
                Console.Write($"{board.Lines - i} ");
                for (int j = 0; j < board.Columns;  j++)
                {
                    PrintPiece(board.Piece(i, j));
                }

                if (i == board.Lines - 1)
                {
                    Console.WriteLine();
                    char ch = 'a';
                    for (int j = 0; j < board.Columns; j++)
                    {
                        Console.Write(j == 0 ? $"  {ch++} " : $"{ch++} ");
                    }
                }
                Console.WriteLine();
            }
        }

        public static void PrintBoard(Board board, bool[,] possibleMoves)
        {
            ConsoleColor originalBackground = Console.BackgroundColor;
            ConsoleColor newBackground = ConsoleColor.DarkGray;

            for (int i = 0; i < board.Lines; i++)
            {
                Console.Write($"{board.Lines - i} ");
                for (int j = 0; j < board.Columns; j++)
                {
                    if (possibleMoves[i, j])
                    {
                        Console.BackgroundColor = newBackground;
                    } else
                    {
                        Console.BackgroundColor = originalBackground;
                    }


                    PrintPiece(board.Piece(i, j));
                    Console.BackgroundColor = originalBackground;
                }

                if (i == board.Lines - 1)
                {
                    Console.WriteLine();
                    char ch = 'a';
                    for (int j = 0; j < board.Columns; j++)
                    {
                        Console.Write(j == 0 ? $"  {ch++} " : $"{ch++} ");
                    }
                }
                Console.WriteLine();
            }

            Console.BackgroundColor = originalBackground;
        }

        public static ChessMove GetChessMove()
        {
            string s = Console.ReadLine()!.Trim();
            char column = s[0];
            int line = int.Parse($"{s[1]}");
            return new ChessMove(column, line);
        }

        public static void PrintPiece(Piece piece) 
        {
            if (piece == null)
            {
                Console.Write("- ");
            } else
            {
                if (piece.Color == Color.White)
                {
                    Console.Write($"{piece} ");
                }
                else
                {
                    ConsoleColor aux = Console.ForegroundColor;
                    Console.ForegroundColor = ConsoleColor.Yellow;
                    Console.Write($"{piece} ");
                    Console.ForegroundColor = aux;
                }
            }
        }
    }
}
