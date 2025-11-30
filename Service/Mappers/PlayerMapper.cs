// File: Services/Mappers/PlayerMapper.cs
using StarWars.Entities;
using StarWars.Services.Views;
using System.Collections.Generic;
using System.Linq;

namespace StarWars.Services.Mappers
{
    public static class PlayerMapper
    {
        public static PlayerView ToView(PlayerEntity entity, List<AbilityEntity> abilities)
        {
            return new PlayerView
            {
                Id = entity.Id,
                DisplayName = entity.Name,
                Faction = entity.Faction,
                Rating = entity.Rating,
                HealthStatus = entity.Health,
                KnownAbilities = abilities.Select(a => $"{a.Name} ({a.Damage} dmg)").ToList()
            };
        }
    }
}