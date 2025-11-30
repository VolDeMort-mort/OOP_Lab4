using System;
using System.Collections.Generic;
using StarWars.Data;
using StarWars.Entities;

namespace StarWars.Repositories
{
    public interface IAbilityRepository
    {
        List<AbilityEntity> GetAbilitiesByPlayerId(Guid playerId);
        void AddAbilityToPlayer(Guid playerId, AbilityEntity ability); // Для надання навичок
    }
}
}