namespace Module4hm
{
    using Module4hm.Game;
    using Module4hm.TaskManagement;
    using Module4hm.Translation;

    internal class Program
    {
        private static Dictionary<string, Action> programActions;

        static Program()
        {
            programActions = new Dictionary<string, Action>
            {
                { "1", () => { var game = new TicTacToeGame(); game.StartGame(); } },
                { "2", () => {
                    var twoPlayerGame = new TwoPlayer_TicTacToe();
                    twoPlayerGame.StartGame();
                } },
                { "3", () => { var morseApp = new MorseCodeApp(); morseApp.Run(); } },
                { "4", () => { var libraryApp = new LibraryApp(); libraryApp.Run(); } },
                { "5", () => { var todoApp = new TodoListApp(); todoApp.Run(); } },
                { "6", () => Environment.Exit(0) }
            };
        }

        static void Main(string[] args)
        {
            while (true)
            {
                Console.WriteLine("=== Main Menu ===");
                Console.WriteLine("1. Tic-Tac-Toe (vs Computer)");
                Console.WriteLine("2. Tic-Tac-Toe (Two Players)");
                Console.WriteLine("3. Morse Code Translator");
                Console.WriteLine("4. Library Management");
                Console.WriteLine("5. To-Do List Manager");
                Console.WriteLine("6. Exit");
                Console.Write("Choose a program: ");

                string choice = Console.ReadLine();

                if (programActions.ContainsKey(choice))
                {
                    programActions[choice]();
                }
                else
                {
                    Console.WriteLine("Invalid choice.");
                }
            }
        }
    }
}
