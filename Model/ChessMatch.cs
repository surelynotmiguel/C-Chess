using C_Chess.Model.Exceptions;
using System;
using System.Collections.Generic;
using System.Text;

namespace C_Chess.Model
{
    internal class ChessMatch
    {
        public Board Board { get; private set; }
        public int Turn { get; private set; }
        public Color CurrentPlayer { get; private set; }
        public bool Finished {  get; private set; }
        private HashSet<Piece> Pieces;
        private HashSet<Piece> Captured;
        public bool Checkmate { get; private set; }
        public Piece? EnPassantCandidate { get; private set; }

        public ChessMatch()
        {
            Board = new Board(8, 8);
            Turn = 1;
            CurrentPlayer = Color.White;
            Finished = false;
            Checkmate = false;
            EnPassantCandidate = null;
            Pieces = [];
            Captured = [];
            PlacePieces();
        }

        private Piece? MovePiece(Position origin, Position target)
        {
            Piece piece = Board.RemovePiece(origin)!;
            piece.IncrementMoveCounter();
            Piece? capturedPiece = Board.RemovePiece(target);
            Board.PlacePiece(piece, target);

            if (piece is PPawn)
            {
                PPawn pawn = (piece as PPawn)!;
                if (!pawn.MadeFirstMove)
                {
                    pawn.ToggleFirstMove();
                }
            }

            if (capturedPiece != null)
            {
                Captured.Add(capturedPiece);
            }

            // #SPECIALMOVE - SHORT CASTLING
            if (piece is PKing && target.Column == origin.Column + 2)
            {
                Position towerOrigin = new(origin.Line, origin.Column + 3);
                Position towerTarget = new(origin.Line, origin.Column + 1);
                Piece tower = Board.RemovePiece(towerOrigin)!;

                tower.IncrementMoveCounter();
                Board.PlacePiece(tower, towerTarget);
            }

            // #SPECIALMOVE - LONG CASTLING
            if (piece is PKing && target.Column == origin.Column - 2)
            {
                Position towerOrigin = new(origin.Line, origin.Column - 4);
                Position towerTarget = new(origin.Line, origin.Column - 1);
                Piece tower = Board.RemovePiece(towerOrigin)!;

                tower.IncrementMoveCounter();
                Board.PlacePiece(tower, towerTarget);
            }

            // #SPECIALMOVE - EN PASSANT
            if (piece is PPawn)
            {
                if (origin.Column != target.Column && capturedPiece == null)
                {
                    Position posP;
                    if (piece.Color == Color.White)
                    {
                        posP = new(target.Line + 1, target.Column);
                    } else
                    {
                        posP = new(target.Line - 1, target.Column);
                    }
                    capturedPiece = Board.RemovePiece(posP);
                    Captured.Add(capturedPiece!);
                }
            }

            return capturedPiece;
        }

        private void TogglePlayer()
        {
            if (CurrentPlayer == Color.White)
            {
                CurrentPlayer = Color.Black;
            }
            else
            {
                CurrentPlayer = Color.White;
            }
        }

        public HashSet<Piece> CapturedPieces(Color color)
        {
            HashSet<Piece> aux = [];

            foreach(Piece piece in Captured)
            {
                if (piece.Color == color)
                {
                    aux.Add(piece);
                }
            }

            return aux;
        }

        public HashSet<Piece> PiecesInGame(Color color)
        {
            HashSet<Piece> aux = [];

            foreach (Piece piece in Pieces)
            {
                if (piece.Color == color)
                {
                    aux.Add(piece);
                }
            }

            aux.ExceptWith(CapturedPieces(color));

            return aux;
        }

        public void UndoMove(Position origin, Position target, Piece? capturedPiece)
        {
            Piece? piece = Board.RemovePiece(target);
            piece!.DecrementMoveCounter();
            if (piece != null)
            {
                Board.PlacePiece(capturedPiece!, target);
                Captured.Remove(capturedPiece!);
            }
            Board.PlacePiece(piece!, origin);

            // #SPECIALMOVE - SHORT CASTLING
            if (piece is PKing && target.Column == origin.Column + 2)
            {
                Position towerOrigin = new(origin.Line, origin.Column + 3);
                Position towerTarget = new(origin.Line, origin.Column + 1);
                Piece tower = Board.RemovePiece(towerTarget)!;

                tower.DecrementMoveCounter();
                Board.PlacePiece(tower, towerOrigin);
            }

            // #SPECIALMOVE - LONG CASTLING
            if (piece is PKing && target.Column == origin.Column - 2)
            {
                Position towerOrigin = new(origin.Line, origin.Column - 4);
                Position towerTarget = new(origin.Line, origin.Column - 1);
                Piece tower = Board.RemovePiece(towerTarget)!;

                tower.DecrementMoveCounter();
                Board.PlacePiece(tower, towerOrigin);
            }

            // #SPECIALMOVE - EN PASSANT
            if (piece is PPawn)
            {
                if (origin.Column != target.Column && capturedPiece == EnPassantCandidate)
                {
                    Piece pawn = Board.RemovePiece(target)!;
                    Position posP;
                    if (piece.Color == Color.White)
                    {
                        posP = new(3, target.Column);
                    } else
                    {
                        posP = new(4, target.Column);
                    }
                    Board.PlacePiece(pawn, posP);
                }
            }
        }

        public void ExecuteMove(Position origin, Position target)
        {
            Piece? capturedPiece = MovePiece(origin, target);

            if (IsInCheck(CurrentPlayer))
            {
                UndoMove(origin, target, capturedPiece);
                throw new BoardException("You are not allowed to put yourself in check!");
            }

            Piece? piece = Board.Piece(target);

            // #SPECIALMOVE - PROMOTION
            if (piece != null && piece is PPawn)
            {
                if ((piece.Color == Color.White && target.Line == 0) || (piece.Color == Color.Black && target.Line == 7))
                {
                    piece = Board.RemovePiece(target)!;
                    Pieces.Remove(piece);

                    Piece queen = new PQueen(piece.Color, Board);
                    Board.PlacePiece(queen, target);
                    Pieces.Add(queen);
                }
            }

            if (IsInCheck(RivalColor(CurrentPlayer)))
            {
                Checkmate = true;
            } else
            {
                Checkmate = false;
            }

            if (IsCheckmate(RivalColor(CurrentPlayer)))
            {
                Finished = true;
            } else
            {
                Turn++;
                TogglePlayer();
            }

            // #SPECIALMOVE - EN PASSANT
            if (piece != null && piece is PPawn && (target.Line == origin.Line - 2 || target.Line == origin.Line - 2))
            {
                EnPassantCandidate = piece;
            } else
            {
                EnPassantCandidate = null;
            }
        }

        public void ValidateOriginPosition(Position pos)
        {
            if (Board.Piece(pos) == null)
            {
                throw new BoardException("There is no piece on specified position!");
            }

            if (CurrentPlayer != Board.Piece(pos)!.Color)
            {
                throw new BoardException("The chosen piece is not yours!");
            }

            if (!Board.Piece(pos)!.AreTherePossibleMoves())
            {
                throw new BoardException("There are no possible moves for chosen piece!");
            }
        }

        public void ValidateTargetPosition(Position origin, Position target)
        {
            if (!Board.Piece(origin)!.IsPossibleMove(target))
            {
                throw new BoardException("Invalid target position!");
            }
        }
        
        private static Color RivalColor(Color color)
        {
            if (color == Color.White) return Color.Black;
            return Color.White;
        }

        private Piece? King(Color color)
        {
            foreach (Piece piece in PiecesInGame(color))
            {
                if (piece is PKing)
                {
                    return piece;
                }
            }

            return null;
        }

        public bool IsInCheck(Color color)
        {
            Piece? king = King(color) ?? throw new BoardException($"There is no {color} king on board!");

            foreach (Piece piece in PiecesInGame(RivalColor(color)))
            {
                bool[,] mat = piece.PossibleMoves();
                if (mat[king.Position!.Line, king.Position.Column])
                {
                    return true;
                }
            }

            return false;
        }

        public bool IsCheckmate(Color color)
        {
            if (!IsInCheck(color)) return false;

            foreach (Piece piece in PiecesInGame(color))
            {
                bool[,] mat = piece.PossibleMoves();

                for (int i = 0; i < Board.Lines; i++)
                {
                    for  (int j = 0; j < Board.Columns; j++)
                    {
                        if (mat[i, j])
                        {
                            Position origin = piece.Position!;
                            Position target = new(i, j);
                            Piece capPiece = MovePiece(origin, target)!;
                            bool isInCheck = IsInCheck(color);
                            UndoMove(origin, target, capPiece);

                            if (!isInCheck) return false;
                        }
                    }
                }
            }

            return true;
        }

        public void PlaceNewPiece(char column, int line, Piece piece)
        {
            Board.PlacePiece(piece, new ChessMove(column, line).ToPosition());
            Pieces.Add(piece);
        }

        private void PlacePieces() 
        {
            // BLACKS
            PlaceNewPiece('a', 8, new PTower(Color.Black, Board));
            PlaceNewPiece('b', 8, new PHorse(Color.Black, Board));
            PlaceNewPiece('c', 8, new PBishop(Color.Black, Board));
            PlaceNewPiece('d', 8, new PQueen(Color.Black, Board));
            PlaceNewPiece('e', 8, new PKing(Color.Black, Board, this));
            PlaceNewPiece('f', 8, new PBishop(Color.Black, Board));
            PlaceNewPiece('g', 8, new PHorse(Color.Black, Board));
            PlaceNewPiece('h', 8, new PTower(Color.Black, Board));

            for (int i = 0; i < Board.Lines; i++)
            {
                PlaceNewPiece((char)('a' + i), 7, new PPawn(Color.Black, Board, this));
            }

            // WHITES
            PlaceNewPiece('a', 1, new PTower(Color.White, Board));
            PlaceNewPiece('b', 1, new PHorse(Color.White, Board));
            PlaceNewPiece('c', 1, new PBishop(Color.White, Board));
            PlaceNewPiece('d', 1, new PQueen(Color.White, Board));
            PlaceNewPiece('e', 1, new PKing(Color.White, Board, this));
            PlaceNewPiece('f', 1, new PBishop(Color.White, Board));
            PlaceNewPiece('g', 1, new PHorse(Color.White, Board));
            PlaceNewPiece('h', 1, new PTower(Color.White, Board));

            for (int i = 0; i < Board.Lines; i++)
            {
                PlaceNewPiece((char)('a' + i), 2, new PPawn(Color.White, Board, this));
            }
        }
    }
}
