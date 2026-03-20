using System;
using System.Collections.Generic;

namespace Lab7_Command_Chess_Var10
{
    public interface ICommand
    {
        void Execute();
        void Undo();
    }

    public sealed class ChessGame
    {
        private readonly char[,] _board = new char[8, 8];

        public void NewGame()
        {
            for (int r = 0; r < 8; r++)
                for (int c = 0; c < 8; c++)
                    _board[r, c] = '.';

            SetRow(0, "rnbqkbnr");
            SetRow(1, "pppppppp");
            SetRow(6, "PPPPPPPP");
            SetRow(7, "RNBQKBNR");
        }

        private void SetRow(int row, string pieces)
        {
            for (int c = 0; c < 8; c++)
                _board[row, c] = pieces[c];
        }

        public void PrintBoard()
        {
            Console.WriteLine();
            Console.WriteLine("    a b c d e f g h");
            Console.WriteLine("  +-----------------+");
            for (int r = 0; r < 8; r++)
            {
                int rank = 8 - r;
                Console.Write($"{rank} | ");
                for (int c = 0; c < 8; c++)
                {
                    Console.Write(_board[r, c]);
                    Console.Write(' ');
                }
                Console.WriteLine($"| {rank}");
            }
            Console.WriteLine("  +-----------------+");
            Console.WriteLine("    a b c d e f g h");
            Console.WriteLine();
        }

        public char GetPiece(int row, int col) => _board[row, col];
        public void SetPiece(int row, int col, char piece) => _board[row, col] = piece;

        public bool TryParseMove(string move, out Position from, out Position to, out string error)
        {
            from = default;
            to = default;
            error = "";

            move = (move ?? "").Trim();

            if (move.Length != 4)
            {
                error = "Format: e2e4";
                return false;
            }

            char fFile = char.ToLower(move[0]);
            char fRank = move[1];
            char tFile = char.ToLower(move[2]);
            char tRank = move[3];

            if (fFile < 'a' || fFile > 'h' || tFile < 'a' || tFile > 'h' ||
                fRank < '1' || fRank > '8' || tRank < '1' || tRank > '8')
            {
                error = "Invalid coordinates.";
                return false;
            }

            from = new Position(8 - (fRank - '0'), fFile - 'a');
            to = new Position(8 - (tRank - '0'), tFile - 'a');

            return true;
        }
    }

    public readonly struct Position
    {
        public int Row { get; }
        public int Col { get; }

        public Position(int row, int col)
        {
            Row = row;
            Col = col;
        }

        public override string ToString()
        {
            char file = (char)('a' + Col);
            char rank = (char)('8' - Row);
            return $"{file}{rank}";
        }
    }

    public sealed class NewGameCommand : ICommand
    {
        private readonly ChessGame _game;
        public NewGameCommand(ChessGame game) => _game = game;
        public void Execute() => _game.NewGame();
        public void Undo() { }
    }

    public sealed class MoveCommand : ICommand
    {
        private readonly ChessGame _game;
        private readonly Position _from;
        private readonly Position _to;

        private bool _executed;
        private char _movedPiece;
        private char _capturedPiece;

        public MoveCommand(ChessGame game, Position from, Position to)
        {
            _game = game;
            _from = from;
            _to = to;
        }

        public void Execute()
        {
            _movedPiece = _game.GetPiece(_from.Row, _from.Col);
            if (_movedPiece == '.')
                throw new InvalidOperationException("No piece to move.");

            _capturedPiece = _game.GetPiece(_to.Row, _to.Col);

            _game.SetPiece(_to.Row, _to.Col, _movedPiece);
            _game.SetPiece(_from.Row, _from.Col, '.');

            _executed = true;
        }

        public void Undo()
        {
            if (!_executed) return;

            _game.SetPiece(_from.Row, _from.Col, _movedPiece);
            _game.SetPiece(_to.Row, _to.Col, _capturedPiece);

            _executed = false;
        }
    }

    public sealed class CommandInvoker
    {
        private readonly Stack<ICommand> _history = new();

        public void ExecuteCommand(ICommand cmd, bool addToHistory)
        {
            cmd.Execute();
            if (addToHistory)
                _history.Push(cmd);
        }

        public bool UndoLast()
        {
            if (_history.Count == 0)
                return false;

            var cmd = _history.Pop();
            cmd.Undo();
            return true;
        }

        public void ClearHistory() => _history.Clear();
    }

    internal static class Program
    {
        static void Main()
        {
            var game = new ChessGame();
            var invoker = new CommandInvoker();

            invoker.ExecuteCommand(new NewGameCommand(game), false);
            invoker.ClearHistory();

            while (true)
            {
                Console.WriteLine("1 - New Game");
                Console.WriteLine("2 - Move");
                Console.WriteLine("3 - Undo");
                Console.WriteLine("4 - Print Board");
                Console.WriteLine("0 - Exit");
                Console.Write("Choice: ");
                string choice = Console.ReadLine();

                if (choice == "0") break;

                if (choice == "1")
                {
                    invoker.ExecuteCommand(new NewGameCommand(game), false);
                    invoker.ClearHistory();
                    Console.WriteLine("New game started.");
                }
                else if (choice == "2")
                {
                    Console.Write("Enter move (e2e4): ");
                    string move = Console.ReadLine();
                    if (game.TryParseMove(move, out var from, out var to, out var error))
                    {
                        var cmd = new MoveCommand(game, from, to);
                        invoker.ExecuteCommand(cmd, true);
                        Console.WriteLine("Move done.");
                    }
                    else
                    {
                        Console.WriteLine(error);
                    }
                }
                else if (choice == "3")
                {
                    if (!invoker.UndoLast())
                        Console.WriteLine("Nothing to undo.");
                    else
                        Console.WriteLine("Move undone.");
                }
                else if (choice == "4")
                {
                    game.PrintBoard();
                }

                Console.WriteLine();
            }
        }
    }
}
