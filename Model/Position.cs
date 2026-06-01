namespace C_Chess.Model
{
    internal class Position(int line, int column)
    {
        public int Line { get; set; } = line;
        public int Column { get; set; } = column;

        public void DefinePosition(int line, int column)
        {
            this.Line = line;
            this.Column = column;
        }

        public override string ToString()
        {
            return $"\nLine = {Line}, Column = {Column + 1}";
        }
    }
}
