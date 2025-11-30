using StarWars.Services;

namespace StarWars.Commands
{
    // Задача 1: Відображення даних
    public class ListPlayersCommand : IConsoleCommand
    {
        private readonly IPlayerService _service;

        public ListPlayersCommand(IPlayerService service)
        {
            _service = service;
        }

        public string Description => "Show all registered players";

        public void Execute()
        {
            var players = _service.GetAllPlayers();
            Console.WriteLine("\n--- Galactic Registry ---");
            int idx = 1;
            foreach (var p in players)
            {
                Console.WriteLine($"{idx++}. {p.Name} [{p.Faction}] - Rating: {p.Rating}");
            }
            Console.WriteLine("-------------------------");
        }
    }
}