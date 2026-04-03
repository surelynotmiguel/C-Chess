using C_Chess.Model;

namespace C_Chess {
    internal class Program
    {
        public static void Main(string[] args) 
        {
            Board board = new(8, 8);

            board.PlacePiece(new PKing(Color.Black, board), new(0, 0));
            board.PlacePiece(new PTower(Color.Black, board), new(1, 1));

            Screen.PrintBoard(board);

            Console.WriteLine();
        }
    }
}