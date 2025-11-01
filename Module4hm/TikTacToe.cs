using System;
using System.Collections.Generic;
using System.Data;
using System.Linq;
using System.Runtime.InteropServices.Marshalling;
using System.Text;
using System.Threading.Tasks;

namespace Module4hm
{
    namespace Game
    {
        public enum CellState
        {
            Empty,
            X,
            O
        }
        public class Board
        {
            private CellState[,] cells;
            public Board()
            {
                cells = new CellState[3, 3];
                Clear();
            }

            public void Clear()
            {
                for (int i = 0; i < 3; i++)
                {
                    for (int j = 0; j < 3; j++)
                    {
                        cells[i, j] = CellState.Empty;
                    }
                }
            }
            public bool MakeMove(int row, int col, CellState player)
            {
                if (cells[row, col] == CellState.Empty)
                {
                    cells[row, col] = player;
                    return true;
                }
                return false;
            }

            public bool isFull()
            {
                for (int i = 0; i < 3; i++)
                {
                    for (int j = 0; j < 3; j++)
                    {
                        if (cells[i, j] == CellState.Empty)
                        {
                            return false;
                        }
                    }
                }
                return true;
            }

            public CellState CheckWinner()
            {
                for (int i = 0; i < 3; i++)
                {
                    if (cells[i, 0] != CellState.Empty && cells[i, 0] == cells[i, 1] && cells[i, 1] == cells[i, 2])
                    {
                        return cells[i, 0];
                    }
                    if (cells[0, i] != CellState.Empty && cells[0, i] == cells[1, i] && cells[1, i] == cells[2, i])
                    {
                        return cells[0, i];
                    }
                }

                if (cells[0, 0] != CellState.Empty && cells[0, 0] == cells[1, 1] && cells[1, 1] == cells[2, 2])
                {
                    return cells[0, 0];
                }

                if (cells[0, 2] != CellState.Empty && cells[0, 2] == cells[1, 1] && cells[1, 1] == cells[2, 0])
                {
                    return cells[0, 2];
                }
                return CellState.Empty;
            }

            public void Display()
            {
                Console.WriteLine("\n  0 1 2");
                for (int i = 0; i < 3; i++)
                {
                    Console.Write($"{i} ");
                    for (int j = 0; j < 3; j++)
                    {
                        char symbol = '.';
                        if (cells[i, j] == CellState.X) symbol = 'X';
                        else if (cells[i, j] == CellState.O) symbol = 'O';
                        Console.Write($"{symbol} ");
                    }
                    Console.WriteLine();
                }
                Console.WriteLine();
            }
        }
    }
}
namespace AI
{
    using Module4hm.Game;
    public class ComputerPlayer
    {
        private Random random;

        public ComputerPlayer()
        {
            random = new Random();
        }

        public (int, int) GetMove(Board board)
        {
            int attempts = 0;
            while (attempts < 100)
            {
                int row = random.Next(0, 3);
                int col = random.Next(0, 3);
                if (row >= 0 && row < 3 && col >= 0 && col < 3)
                    return (row, col);

                attempts++;
            }
            return (0, 0);
        }
    }
}

public class TicTacToeGame
{
    private Module4hm.Game.Board board;
    private AI.ComputerPlayer computer;
    private Random random;
    private bool playerTurn;

    public TicTacToeGame()
    {
        board = new Module4hm.Game.Board();
        computer = new AI.ComputerPlayer();
        random = new Random();
    }
    public void StartGame()
    {
        Console.WriteLine("=== Tic-Tac-Toe ===");

        playerTurn = random.Next(2) == 0;
        Console.WriteLine(playerTurn ? "You go first (X)!" : "Computer goes first (O)!");

        PlayGame();
    }

    private void PlayGame()
    {
        while (true)
        {
            board.Display();

            var winner = board.CheckWinner();
            if (winner != Module4hm.Game.CellState.Empty)
            {
                if (winner == Module4hm.Game.CellState.X)
                    Console.WriteLine("You win! 🎉");
                else
                    Console.WriteLine("Computer wins! 🤖");
                break;
            }

            if (board.isFull())
            {
                Console.WriteLine("It's a tie! 🤝");
                break;
            }

            if (playerTurn)
            {
                PlayerMove();
            }
            else
            {
                ComputerMove();
            }

            playerTurn = !playerTurn;
        }
    }

    private void PlayerMove()
    {
        while (true)
        {
            Console.Write("Your move (row column): ");
            string input = Console.ReadLine();

            if (string.IsNullOrEmpty(input))
                continue;

            string[] parts = input.Split(' ');
            if (parts.Length != 2 ||
                !int.TryParse(parts[0], out int row) ||
                !int.TryParse(parts[1], out int col))
            {
                Console.WriteLine("Invalid format. Enter two numbers separated by space (e.g., 1 2)");
                continue;
            }

            if (board.MakeMove(row, col, Module4hm.Game.CellState.X))
                break;
            else
                Console.WriteLine("Invalid move. Try again.");
        }
    }

    private void ComputerMove()
    {
        Console.WriteLine("Computer's turn...");
        var (row, col) = computer.GetMove(board);
        board.MakeMove(row, col, Module4hm.Game.CellState.O);
    }
}

