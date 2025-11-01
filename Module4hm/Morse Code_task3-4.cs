using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Module4hm
{
    namespace Translation
    {
        public static class Morse_Code_task3_4
        {
            private static Dictionary<char, string> textToMorse = new Dictionary<char, string>()
            {
                {'A', ".-"}, {'B', "-..."}, {'C', "-.-."}, {'D', "-.."}, {'E', "."},
                {'F', "..-."}, {'G', "--."}, {'H', "...."}, {'I', ".."}, {'J', ".---"},
                {'K', "-.-"}, {'L', ".-.."}, {'M', "--"}, {'N', "-."}, {'O', "---"},
                {'P', ".--."}, {'Q', "--.-"}, {'R', ".-."}, {'S', "..."}, {'T', "-"},
                {'U', "..-"}, {'V', "...-"}, {'W', ".--"}, {'X', "-..-"}, {'Y', "-.--"},
                {'Z', "--.."}, {'0', "-----"}, {'1', ".----"}, {'2', "..---"}, {'3', "...--"},
                {'4', "....-"}, {'5', "....."}, {'6', "-...."}, {'7', "--..."}, {'8', "---.."},
                {'9', "----."}, {' ', "/"}, {'.', ".-.-.-"}, {',', "--..--"}, {'?', "..--.."},
                {'!', "-.-.--"}, {'\'', ".----."}, {'"', ".-..-."}, {'(', "-.--."}, {')', "-.--.-"},
                {'&', ".-..."}, {':', "---..."}, {';', "-.-.-."}, {'=', "-...-"}, {'+', ".-.-."},
                {'-', "-....-"}, {'_', "..--.-"}, {'$', "...-..-"}, {'@', ".--.-."}
            };

            private static Dictionary<string, char> morseToText = new Dictionary<string, char>();

            static Morse_Code_task3_4()
            {
                foreach (var pair in textToMorse)
                {
                    morseToText[pair.Value] = pair.Key;
                }
            }

            public static string TextToMorse(string text)
            {
                text = text.ToUpper();
                List<string> result = new List<string>();
                foreach (char c in text)
                {
                    if (textToMorse.ContainsKey(c))
                    {
                        result.Add(textToMorse[c]);
                    }
                    else if(c == ' ')
                    {
                        result.Add("/");
                    }
                }
                return string.Join(" ", result);
            }
            public static string MorseToText(string morse)
            {
                List<string> words = morse.Split(new string[] { " / " }, StringSplitOptions.None).ToList();
                List<string> resultWords = new List<string>();
                foreach (string word in words)
                {
                    string[] letters = word.Split(' ');
                    List<char> wordChars = new List<char>();

                    foreach (string letter in letters)
                    {
                        if (morseToText.ContainsKey(letter))
                        {
                            wordChars.Add(morseToText[letter]);
                        }
                    }

                    resultWords.Add(new string(wordChars.ToArray()));
                }

                return string.Join(" ", resultWords);
            }
        }
    }
    public class MorseCodeApp
    {
        private Dictionary<string, char> menuActions;
        public MorseCodeApp()
        {
            menuActions = new Dictionary<string, char>()
            {
                {"1", 'E'},
                {"2", 'D'},
                {"3", 'Q'}
            };
        }
        public void Run()
        {
            while (true)
            {
                Console.WriteLine("Morse Code Translator");
                Console.WriteLine("1. Encode Text to Morse");
                Console.WriteLine("2. Decode Morse to Text");
                Console.WriteLine("3. Quit");
                Console.Write("Select an option: ");
                string choice = Console.ReadLine();
                if (menuActions.ContainsKey(choice))
                {
                    char action = menuActions[choice];
                    if (action == 'E')
                    {
                        Console.Write("Enter text to encode: ");
                        string text = Console.ReadLine();
                        string morse = Translation.Morse_Code_task3_4.TextToMorse(text);
                        Console.WriteLine($"Morse Code: {morse}");
                    }
                    else if (action == 'D')
                    {
                        Console.Write("Enter Morse code to decode: ");
                        string morse = Console.ReadLine();
                        string text = Translation.Morse_Code_task3_4.MorseToText(morse);
                        Console.WriteLine($"Decoded Text: {text}");
                    }
                    else if (action == 'Q')
                    {
                        break;
                    }
                }
                else
                {
                    Console.WriteLine("Invalid option. Please try again.");
                }
                Console.WriteLine();
            }
        }
    }
}
