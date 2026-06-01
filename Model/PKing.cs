using System;
using System.Collections.Generic;
using System.Text;

namespace C_Chess.Model
{
    internal class PKing(Color color, Board board, ChessMatch match) : Piece("K", color, board)
    {
        private ChessMatch? match = match;

        private bool CanTowerCastle(Position pos)
        {
            Piece? piece = Board.Piece(pos);
            return piece != null && piece is PTower && piece.Color == Color && piece.Moves == 0;
        }

        public override bool[,] PossibleMoves()
        {
            bool[,] mat = new bool[Board.Lines, Board.Columns];

            Position pos = new(0, 0);

            // UP
            pos.DefinePosition(Position.Line - 1, Position.Column);
            if (Board.IsPosValid(pos) && CanMove(pos))
            {
                mat[pos.Line, pos.Column] = true;
            }

            // NE
            pos.DefinePosition(Position.Line - 1, Position.Column + 1);
            if (Board.IsPosValid(pos) && CanMove(pos))
            {
                mat[pos.Line, pos.Column] = true;
            }

            // DOWN
            pos.DefinePosition(Position.Line + 1, Position.Column);
            if (Board.IsPosValid(pos) && CanMove(pos))
            {
                mat[pos.Line, pos.Column] = true;
            }

            // NW
            pos.DefinePosition(Position.Line + 1, Position.Column - 1);
            if (Board.IsPosValid(pos) && CanMove(pos))
            {
                mat[pos.Line, pos.Column] = true;
            }

            // RIGHT
            pos.DefinePosition(Position.Line, Position.Column + 1);
            if (Board.IsPosValid(pos) && CanMove(pos))
            {
                mat[pos.Line, pos.Column] = true;
            }

            // SE
            pos.DefinePosition(Position.Line + 1, Position.Column + 1);
            if (Board.IsPosValid(pos) && CanMove(pos))
            {
                mat[pos.Line, pos.Column] = true;
            }

            // LEFT
            pos.DefinePosition(Position.Line, Position.Column - 1);
            if (Board.IsPosValid(pos) && CanMove(pos))
            {
                mat[pos.Line, pos.Column] = true;
            }

            // SW
            pos.DefinePosition(Position.Line + 1, Position.Column - 1);
            if (Board.IsPosValid(pos) && CanMove(pos))
            {
                mat[pos.Line, pos.Column] = true;
            }

            // #SPECIALMOVE - CASTLING
            if (Moves == 0 && match != null && !match.Checkmate)
            {
                // SHORT CASTLING
                Position posT1 = new(Position.Line, Position.Column + 3);
                if (CanTowerCastle(posT1))
                {
                    Position p1 = new(Position.Line, Position.Column + 1);
                    Position p2 = new(Position.Line, Position.Column + 2);

                    if (Board.Piece(p1) == null && Board.Piece(p2) == null)
                    {
                        mat[Position.Line, Position.Column + 2] = true;
                    }

                }

                // LONG CASTLING
                Position posT2 = new(Position.Line, Position.Column - 4);
                if (CanTowerCastle(posT2))
                {
                    Position p1 = new(Position.Line, Position.Column - 1);
                    Position p2 = new(Position.Line, Position.Column - 2);
                    Position p3 = new(Position.Line, Position.Column - 3);

                    if (Board.Piece(p1) == null && Board.Piece(p2) == null && Board.Piece(p3) == null)
                    {
                        mat[Position.Line, Position.Column - 2] = true;
                    }
                }
            }

            return mat;
        }
    }
}
