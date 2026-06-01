using System;
using System.Collections.Generic;
using System.Text;

namespace C_Chess.Model.Exceptions
{
    internal class BoardException(string msg) : ApplicationException(msg)
    {
    }
}
