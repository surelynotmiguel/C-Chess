using System;
using System.Collections.Generic;
using System.Text;

namespace C_Chess.Model
{
    internal class ChessMove(char column, int line)
    {
        public char Column { get; set; } = char.ToLower(column);
        public int Line { get; set; } = line;

        public Position ToPosition()
        {
            return new Position(8 - Line, Column - 'a');
        }

        public override string ToString()
        {
            return $"{Line}{Column}";
        }
    }
}
