
using System;
using System.Collections.Generic;
using StarWars.Entities;

namespace StarWars.Data
{
    public class StarWarsDbContext
    {
        public List<PlayerEntity> Players { get; set; }
        public List<AbilityEntity> Abilities { get; set; }

        // Імітація зв'язку багато-до-багатьох
        public List<(Guid PlayerId, Guid AbilityId)> PlayerAbilities { get; set; }

        public StarWarsDbContext()
        {
            Players = new List<PlayerEntity>();
            Abilities = new List<AbilityEntity>();
            PlayerAbilities = new List<(Guid, Guid)>();
            SeedData();
        }

        private void SeedData()
        {
            var push = new AbilityEntity { Id = Guid.NewGuid(), Name = "Force Push", Damage = 10, Side = ForceSide.Neutral };
            var lightning = new AbilityEntity { Id = Guid.NewGuid(), Name = "Force Lightning", Damage = 25, Side = ForceSide.Dark };
            var saberThrow = new AbilityEntity { Id = Guid.NewGuid(), Name = "Saber Throw", Damage = 15, Side = ForceSide.Light };

            Abilities.AddRange(new[] { push, lightning, saberThrow });

            var luke = new PlayerEntity { Id = Guid.NewGuid(), Name = "Luke Skywalker", Faction = "JediOrder", Health = 100, MaxHealth = 100, Rating = 150 };
            var vader = new PlayerEntity { Id = Guid.NewGuid(), Name = "Darth Vader", Faction = "GalacticEmpire", Health = 120, MaxHealth = 120, Rating = 200 };

            Players.Add(luke);
            Players.Add(vader);

            PlayerAbilities.Add((luke.Id, push.Id));
            PlayerAbilities.Add((luke.Id, saberThrow.Id));
            PlayerAbilities.Add((vader.Id, push.Id));
            PlayerAbilities.Add((vader.Id, lightning.Id));
        }
    }
}