using System;
using System.Collections.Generic;
using System.Text;

namespace C_Chess.Model
{
    internal class PPawn(Color color, Board board, ChessMatch match) : Piece("P", color, board)
    {
        public bool MadeFirstMove { get; private set; } = false;
        private ChessMatch match = match;

        public void ToggleFirstMove()
        {
            MadeFirstMove = !MadeFirstMove;
        }

        private bool IsThereEnemyAt(Position pos)
        {
            Piece? piece = Board.Piece(pos);
            return piece != null && piece.Color == Color;
        }

        public override bool[,] PossibleMoves()
        {
            bool[,] mat = new bool[Board.Lines, Board.Columns];

            Position pos = new(0, 0);

            if (Color == Color.Black)
            {
                // FORWARD + 1
                pos.DefinePosition(Position.Line + 1, Position.Column);
                if (Board.IsPosValid(pos) && CanMove(pos))
                {
                    mat[pos.Line, pos.Column] = true;
                }

                if (!MadeFirstMove)
                {
                    // FORWARD + 2
                    pos.DefinePosition(Position.Line + 2, Position.Column);
                    if (Board.IsPosValid(pos) && CanMove(pos))
                    {
                        mat[pos.Line, pos.Column] = true;
                    }
                }

                // RIGHT ATTACK
                Position attackPos1 = new(Position.Line + 1, Position.Column + 1);
                if (Board.IsPosValid(attackPos1))
                {
                    Piece? rTarget = Board.Piece(attackPos1);
                    if (rTarget != null && Color != rTarget.Color)
                    {
                        mat[attackPos1.Line, attackPos1.Column] = true;
                    }
                }

                // LEFT ATTACK
                Position attackPos2 = new(Position.Line + 1, Position.Column - 1);
                if (Board.IsPosValid(attackPos2))
                {
                    Piece? lTarget = Board.Piece(attackPos2);
                    if (lTarget != null && Color != lTarget.Color)
                    {
                        mat[attackPos2.Line, attackPos2.Column] = true;
                    }
                }

                // #SPECIALMOVE - EN PASSANT
                if (Position.Line == 3)
                {
                    Position left = new(Position.Line, Position.Column - 1);
                    if (Board.IsPosValid(left) && IsThereEnemyAt(left) && Board.Piece(left) == match.EnPassantCandidate)
                    {
                        mat[left.Line - 1, left.Column] = true;
                    }

                    Position right = new(Position.Line, Position.Column + 1);
                    if (Board.IsPosValid(right) && IsThereEnemyAt(right) && Board.Piece(right) == match.EnPassantCandidate)
                    {
                        mat[right.Line - 1, right.Column] = true;
                    }
                }
            } else
            {
                // FORWARD - 1
                pos.DefinePosition(Position.Line - 1, Position.Column);
                if (Board.IsPosValid(pos) && CanMove(pos))
                {
                    mat[pos.Line, pos.Column] = true;
                }

                if (!MadeFirstMove)
                {
                    // FORWARD - 2
                    pos.DefinePosition(Position.Line - 2, Position.Column);
                    if (Board.IsPosValid(pos) && CanMove(pos))
                    {
                        mat[pos.Line, pos.Column] = true;
                    }
                }

                // RIGHT ATTACK
                Position attackPos = new Position(Position.Line - 1, Position.Column + 1);
                if (Board.IsPosValid(attackPos))
                {
                    Piece? rTarget = Board.Piece(attackPos);
                    if (rTarget != null && Color != rTarget.Color)
                    {
                        mat[attackPos.Line, attackPos.Column] = true;
                    }
                }

                // LEFT ATTACK
                attackPos = new Position(Position.Line - 1, Position.Column - 1);
                if (Board.IsPosValid(attackPos))
                {
                    Piece? lTarget = Board.Piece(attackPos);
                    if (lTarget != null && Color != lTarget.Color)
                    {
                        mat[attackPos.Line, attackPos.Column] = true;
                    }
                }

                // #SPECIALMOVE - EN PASSANT
                if (Position.Line == 4)
                {
                    Position left = new(Position.Line, Position.Column - 1);
                    if (Board.IsPosValid(left) && IsThereEnemyAt(left) && Board.Piece(left) == match.EnPassantCandidate)
                    {
                        mat[left.Line + 1, left.Column] = true;
                    }

                    Position right = new(Position.Line, Position.Column + 1);
                    if (Board.IsPosValid(right) && IsThereEnemyAt(right) && Board.Piece(right) == match.EnPassantCandidate)
                    {
                        mat[right.Line + 1, right.Column] = true;
                    }
                }
            }

            return mat;
        }
    }
}
