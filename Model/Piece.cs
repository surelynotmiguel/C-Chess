using System;
using System.Collections.Generic;
using System.Text;

namespace C_Chess.Model
{
    abstract internal class Piece
    {
        public Position? Position { get; set; }
        public Color Color { get; protected set; }
        public int Moves { get; protected set; }
        public Board Board { get; protected set; }
        public string Name { get; set; } = "";

        public Piece(string name, Color color, Board board)
        {
            Position = null;
            Color = color;
            Moves = 0;
            Board = board;
            Name = name.ToUpper().Trim();
        }

        protected bool CanMove(Position pos)
        {
            Piece? piece = Board.Piece(pos);
            return piece == null || piece.Color != Color;
        }

        public abstract bool[,] PossibleMoves();

        public void IncrementMoveCounter()
        {
            Moves++;
        }

        public void DecrementMoveCounter()
        {
            Moves--;
        }

        public bool AreTherePossibleMoves()
        {
            bool[,] mat = PossibleMoves();

            for (int i = 0; i < Board.Lines; i++)
            {
                for (int j = 0; j < Board.Columns; j++)
                {
                    if (mat[i, j])
                    {
                        return true;
                    }
                }
            }

            return false;
        }

        public bool IsPossibleMove(Position pos)
        {
            return PossibleMoves()[pos.Line, pos.Column];
        }

        public override string ToString()
        {
            return $"{Name}";
        }
    }
}
