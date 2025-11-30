using StarWars.Services;
using StarWars.Repositories;
using System;
using StarWars.Repositories.Base;

namespace StarWars.Commands
{
    public class PlayerStatsCommand : IConsoleCommand
    {
        private readonly IPlayerService _service;
        private readonly IPlayerRepository _repo; 
        private readonly IAbilityRepository _abRepo;

        public PlayerStatsCommand(IPlayerRepository repo, IAbilityRepository abRepo)
        {
            _repo = repo;
            _abRepo = abRepo;
        }

        public string Description => "View detailed player dossier";

        public void Execute()
        {
            Console.WriteLine("\n--- Dossier Request ---");
            var players = _repo.GetAll();
            for (int i = 0; i < players.Count; i++)
                Console.WriteLine($"{i + 1}. {players[i].Name}");

            Console.Write("Select player index: ");
            if (int.TryParse(Console.ReadLine(), out int idx) && idx > 0 && idx <= players.Count)
            {
                var player = players[idx - 1];
                var abilities = _abRepo.GetAbilitiesByPlayerId(player.Id);

                Console.WriteLine($"\n=== DATA FILE: {player.Name.ToUpper()} ===");
                Console.WriteLine($"Faction: {player.Faction}");
                Console.WriteLine($"Rating:  {player.Rating}");
                Console.WriteLine($"Health:  {player.Health}/{player.MaxHealth}");
                Console.WriteLine($"Known Force Arts:");
                foreach (var a in abilities)
                {
                    Console.WriteLine($" - {a.Name} (Dmg: {a.Damage})");
                }
                Console.WriteLine("==========================\n");
            }
        }
    }
}