using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Module4hm
{
    using Game;
    public class TwoPlayer_TicTacToe
    {
        private Board board;
        private bool firstPlayerTurn;

        public TwoPlayer_TicTacToe()
        {
            board = new Board();
        }

        public void StartGame()
        {
            Console.WriteLine("=== Two-Player Tic-Tac-Toe ===");
            Console.WriteLine("Player 1: X, Player 2: O");
            firstPlayerTurn = true;

            PlayGame();
        }

        private void PlayGame()
        {
            while (true)
            {
                board.Display();

                var winner = board.CheckWinner();
                if (winner != CellState.Empty)
                {
                    string playerName = winner == CellState.X ? "Player 1 (X)" : "Player 2 (O)";
                    Console.WriteLine($"{playerName} wins! 🎉");
                    break;
                }

                if (board.isFull())
                {
                    Console.WriteLine("It's a tie! 🤝");
                    break;
                }

                PlayerMove(firstPlayerTurn ? CellState.X : CellState.O);
                firstPlayerTurn = !firstPlayerTurn;
            }
        }

        private void PlayerMove(CellState symbol)
        {
            string playerName = symbol == CellState.X ? "Player 1 (X)" : "Player 2 (O)";

            while (true)
            {
                Console.Write($"{playerName}, your move (row column): ");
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

                if (board.MakeMove(row, col, symbol))
                    break;
                else
                    Console.WriteLine("Invalid move. Try again.");
            }

        }
    }
}
