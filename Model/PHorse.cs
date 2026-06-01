using System;
using System.Collections.Generic;
using System.Text;

namespace C_Chess.Model
{
    internal class PHorse(Color color, Board board) : Piece("H", color, board)
    {
        public override bool[,] PossibleMoves()
        {
            bool[,] mat = new bool[Board.Lines, Board.Columns];

            Position pos = new(0, 0);

            // UP-RIGHT
            pos.DefinePosition(Position.Line - 1, Position.Column - 2);
            if (Board.IsPosValid(pos) && CanMove(pos))
            {
                mat[pos.Line, pos.Column] = true;
            }

            // UP-LEFT
            pos.DefinePosition(Position.Line - 2, Position.Column - 1);
            if (Board.IsPosValid(pos) && CanMove(pos))
            {
                mat[pos.Line, pos.Column] = true;
            }

            // LEFT-UP
            pos.DefinePosition(Position.Line - 2, Position.Column + 1);
            if (Board.IsPosValid(pos) && CanMove(pos))
            {
                mat[pos.Line, pos.Column] = true;
            }

            // LEFT-DOWN
            pos.DefinePosition(Position.Line - 1, Position.Column + 2);
            if (Board.IsPosValid(pos) && CanMove(pos))
            {
                mat[pos.Line, pos.Column] = true;
            }

            // RIGHT-UP
            pos.DefinePosition(Position.Line + 1, Position.Column + 2);
            if (Board.IsPosValid(pos) && CanMove(pos))
            {
                mat[pos.Line, pos.Column] = true;
            }

            // RIGHT-DOWN
            pos.DefinePosition(Position.Line + 2, Position.Column + 1);
            if (Board.IsPosValid(pos) && CanMove(pos))
            {
                mat[pos.Line, pos.Column] = true;
            }

            // DOWN-RIGHT
            pos.DefinePosition(Position.Line + 2, Position.Column - 1);
            if (Board.IsPosValid(pos) && CanMove(pos))
            {
                mat[pos.Line, pos.Column] = true;
            }

            // DOWN-LEFT
            pos.DefinePosition(Position.Line + 1, Position.Column - 2);
            if (Board.IsPosValid(pos) && CanMove(pos))
            {
                mat[pos.Line, pos.Column] = true;
            }

            return mat;
        }
    }
}
