using System.Collections.Generic;

namespace StarWars.Commands
{
    // Клас для управління списком команд
    public class CommandInvoker
    {
        private List<IConsoleCommand> _commands = new List<IConsoleCommand>();

        public void RegisterCommand(IConsoleCommand command)
        {
            _commands.Add(command);
        }

        public void ShowMenu()
        {
            Console.WriteLine("\n=== STAR WARS SYSTEM TERMINAL ===");
            for (int i = 0; i < _commands.Count; i++)
            {
                Console.WriteLine($"{i + 1}. {_commands[i].Description}");
            }
            Console.WriteLine("0. Exit");
            Console.Write("Select option: ");
        }

        public void Run()
        {
            while (true)
            {
                ShowMenu();
                string input = Console.ReadLine();
                if (input == "0") break;

                if (int.TryParse(input, out int choice) && choice > 0 && choice <= _commands.Count)
                {
                    _commands[choice - 1].Execute();
                }
                else
                {
                    Console.WriteLine("Invalid command.");
                }
            }
        }
    }
}