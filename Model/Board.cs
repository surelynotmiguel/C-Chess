using System;
using System.Collections.Generic;
using System.Text;
using C_Chess.Model.Exceptions;

namespace C_Chess.Model
{
    internal class Board
    {
        public int Lines { get; set; }
        public int Columns { get; set; }
        private Piece?[,] Pieces { get; set; }

        public Board(int lines, int columns)
        {
            Lines = lines;
            Columns = columns;
            Pieces = new Piece[Lines, Columns];
        }

        public Piece Piece(int r, int c)
        {
            return Pieces[r, c]!;
        }

        public Piece? Piece(Position pos)
        {
            return Pieces[pos.Line, pos.Column];
        }

        public bool PieceExists(Position pos)
        {
            ValidatePos(pos);
            return Pieces[pos.Line, pos.Column] != null;
        }

        public void PlacePiece(Piece p, Position pos)
        {
            if (PieceExists(pos)) throw new BoardException("There is already a piece in that position!");
            Pieces[pos.Line, pos.Column] = p;
            p.Position = pos;
        }

        public Piece? RemovePiece(Position pos)
        {
            if (Piece(pos) == null)
            {
                return null;
            }

            Piece aux = Piece(pos);
            aux.Position = null;
            Pieces[pos.Line, pos.Column] = null;
            return aux;
        }

        public bool IsPosValid(Position pos)
        {
            return !(pos.Line < 0 || pos.Line >= Lines || pos.Column < 0 || pos.Column >= Columns);
        }

        public void ValidatePos(Position pos)
        {
            if (!IsPosValid(pos)) throw new BoardException("Invalid position!");
        }
    }
}
