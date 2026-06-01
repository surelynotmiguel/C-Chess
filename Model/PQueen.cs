using System;
using System.Collections.Generic;
using System.Text;

namespace C_Chess.Model
{
    internal class PQueen(Color color, Board board) : Piece("Q", color, board)
    {
        public override bool[,] PossibleMoves()
        {
            bool[,] mat = new bool[Board.Lines, Board.Columns];

            Position pos = new(0, 0);

            // UP
            pos.DefinePosition(Position.Line - 1, Position.Column);
            while (Board.IsPosValid(pos) && CanMove(pos))
            {
                mat[pos.Line, pos.Column] = true;
                if (Board.Piece(pos) != null && Board.Piece(pos).Color != this.Color)
                {
                    break;
                }
                pos.Line--;
            }

            // DOWN
            pos.DefinePosition(Position.Line + 1, Position.Column);
            while (Board.IsPosValid(pos) && CanMove(pos))
            {
                mat[pos.Line, pos.Column] = true;
                if (Board.Piece(pos) != null && Board.Piece(pos).Color != this.Color)
                {
                    break;
                }
                pos.Line++;
            }

            // RIGHT
            pos.DefinePosition(Position.Line, Position.Column + 1);
            while (Board.IsPosValid(pos) && CanMove(pos))
            {
                mat[pos.Line, pos.Column] = true;
                if (Board.Piece(pos) != null && Board.Piece(pos).Color != this.Color)
                {
                    break;
                }
                pos.Column++;
            }

            // LEFT
            pos.DefinePosition(Position.Line, Position.Column - 1);
            while (Board.IsPosValid(pos) && CanMove(pos))
            {
                mat[pos.Line, pos.Column] = true;
                if (Board.Piece(pos) != null && Board.Piece(pos).Color != this.Color)
                {
                    break;
                }
                pos.Column--;
            }

            // NE
            pos.DefinePosition(Position.Line - 1, Position.Column + 1);
            while (Board.IsPosValid(pos) && CanMove(pos))
            {
                mat[pos.Line, pos.Column] = true;
                if (Board.Piece(pos) != null && Board.Piece(pos).Color != this.Color)
                {
                    break;
                }
                pos.Line--;
                pos.Column++;
            }

            // NW
            pos.DefinePosition(Position.Line - 1, Position.Column - 1);
            while (Board.IsPosValid(pos) && CanMove(pos))
            {
                mat[pos.Line, pos.Column] = true;
                if (Board.Piece(pos) != null && Board.Piece(pos).Color != this.Color)
                {
                    break;
                }
                pos.Line--;
                pos.Column--;
            }

            // SE
            pos.DefinePosition(Position.Line + 1, Position.Column + 1);
            while (Board.IsPosValid(pos) && CanMove(pos))
            {
                mat[pos.Line, pos.Column] = true;
                if (Board.Piece(pos) != null && Board.Piece(pos).Color != this.Color)
                {
                    break;
                }
                pos.Line++;
                pos.Column++;
            }

            // SW
            pos.DefinePosition(Position.Line + 1, Position.Column - 1);
            while (Board.IsPosValid(pos) && CanMove(pos))
            {
                mat[pos.Line, pos.Column] = true;
                if (Board.Piece(pos) != null && Board.Piece(pos).Color != this.Color)
                {
                    break;
                }
                pos.Line++;
                pos.Column--;
            }

            return mat;
        }
    }
}
