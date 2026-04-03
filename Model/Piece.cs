using System;
using System.Collections.Generic;
using System.Text;

namespace C_Chess.Model
{
    internal class Piece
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

        public override string ToString()
        {
            return $"{Name}";
        }
    }
}
