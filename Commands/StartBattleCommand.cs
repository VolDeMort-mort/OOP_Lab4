using StarWars.Services;
using System.Linq;
using StarWars.Data;

namespace StarWars.Commands
{
    // Задача 3: Виклик складного функціоналу Services
    public class StartBattleCommand : IConsoleCommand
    {
        private readonly IPlayerService _service;

        public StartBattleCommand(IPlayerService service)
        {
            _service = service;
        }

        public string Description => "Start a Battle Simulation";

        public void Execute()
        {
            var players = _service.GetAllPlayers();
            if (players.Count < 2)
            {
                Console.WriteLine("Not enough players to fight.");
                return;
            }

            // Simple selection for demo
            Console.WriteLine("Select Player 1 (Index):");
            int idx1 = int.Parse(Console.ReadLine()) - 1;
            Console.WriteLine("Select Player 2 (Index):");
            int idx2 = int.Parse(Console.ReadLine()) - 1;

            Console.WriteLine("Enter Planet Name (Map):");
            string planet = Console.ReadLine();

            _service.RunBattle(players[idx1].Id, players[idx2].Id, planet);
        }
    }
}