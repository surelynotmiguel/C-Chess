using C_Chess.Model;
using C_Chess.Model.Exceptions;

namespace C_Chess {
    internal class Program
    {
        public static void Main(string[] args) 
        {
            try
            {
                ChessMatch match = new();

                while (!match.Finished)
                {
                    try
                    {
                        Console.Clear();
                        Screen.PrintMatch(match);

                        Console.Write("\nOrigin: ");
                        Position origin = Screen.GetChessMove().ToPosition();

                        match.ValidateOriginPosition(origin);

                        bool[,] possibleMoves = match.Board.Piece(origin)!.PossibleMoves();

                        Console.Clear();
                        Screen.PrintBoard(match.Board, possibleMoves);

                        Console.Write("\nTarget: ");
                        Position target = Screen.GetChessMove().ToPosition();

                        match.ValidateTargetPosition(origin, target);

                        match.ExecuteMove(origin, target);
                    } catch (BoardException e)
                    {
                        Console.WriteLine(e.Message);
                        Console.ReadLine();
                    }
                }

                Console.Clear();
                Screen.PrintMatch(match);
            }
            catch (BoardException e)
            {
                Console.WriteLine(e.Message);
            }
        }
    }
}