using System;
using System.Collections.Generic;
using System.Drawing;
using System.Text;

namespace C_Chess.Model
{
    internal class PBishop(Color color, Board board) : Piece("B", color, board)
    {
        public override bool[,] PossibleMoves()
        {
            bool[,] mat = new bool[Board.Lines, Board.Columns];

            Position pos = new(0, 0);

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
