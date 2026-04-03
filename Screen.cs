using C_Chess.Model;

namespace C_Chess
{
    internal class Screen
    {
        public static void PrintBoard(Board board) 
        {
            for (int i = 0; i < board.Lines; i++)
            {
                Console.Write($"{board.Lines - i} ");
                for (int j = 0; j < board.Columns;  j++)
                {
                    Piece piece = board.Piece(i, j);
                    Console.Write(piece != null ? $"{piece} " : "- ");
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
    }
}
