
// File: Services/PlayerService.cs
using StarWars.Repositories;
using StarWars.Data;
using System.Linq;
using StarWars.Characters;
using StarWars.Core;
using StarWars.Entities;
using StarWars.Repositories.Base;
using StarWars.Services.Base;
using StarWars.Services.Mappers;

namespace StarWars.Services
{
    public class PlayerService : IPlayerService
    {
        private readonly IPlayerRepository _playerRepo;
        private readonly IAbilityRepository _abilityRepo;

        public PlayerService(StarWarsDbContext context)
        {
            var playerRepo = new PlayerRepository(context);
            var abilityRepo = new AbilityRepository(context);
        }

        public List<PlayerEntity> GetAllPlayers() => _playerRepo.GetAll();

        public void CreatePlayer(string name, string faction)
        {
            var entity = new PlayerEntity
            {
                Name = name,
                Faction = faction,
                Rating = 100,
                MaxHealth = 100,
                Health = 100
            };
            _playerRepo.Add(entity);
            Console.WriteLine($"[Service] Player {name} joined the {faction}.");
        }

        public void RunBattle(Guid id1, Guid id2, string planetName)
        {
            var p1 = _playerRepo.GetById(id1);
            var p2 = _playerRepo.GetById(id2);

            if (p1 == null || p2 == null) { Console.WriteLine("Players not found."); return; }

            // Mapping Entity -> Domain
            var char1 = PlayerMapper.MapToDomain(p1);
            var char2 = PlayerMapper.MapToDomain(p2);

            Console.WriteLine($"--- BATTLE STARTED ON {planetName.ToUpper()} ---");

            // Logic similar to "TrainingDuel" or "BattleField"
            List<string> logs = new List<string>();
            int turn = 0;
            while (char1.Health > 0 && char2.Health > 0 && turn < 20)
            {
                turn++;
                // P1 attacks
                var ab1 = char1.UseAbility();
                char2.TakeDamage(ab1);
                logs.Add($"T{turn}: {char1.LastLog} -> {char2.LastLog}");

                if (char2.Health <= 0) break;

                // P2 attacks
                var ab2 = char2.UseAbility();
                char1.TakeDamage(ab2);
                logs.Add($"T{turn}: {char2.LastLog} -> {char1.LastLog}");
            }

            var winner = char1.Health > 0 ? char1 : char2;
            Console.WriteLine($"Winner: {winner.Name}!");
            foreach (var log in logs) Console.WriteLine(log);

            // Update Stats via Repo
            p1.Rating += (winner == char1) ? 10 : -5;
            p2.Rating += (winner == char2) ? 10 : -5;
            _playerRepo.Update(p1);
            _playerRepo.Update(p2);
        }
    }
}