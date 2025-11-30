using System.Linq;
using StarWars.Data;
using StarWars.Entities;
using StarWars.Repositories.Base;

namespace StarWars.Repositories
{
    public class AbilityRepository : IAbilityRepository
    {
        private readonly StarWarsDbContext _context;

        public AbilityRepository(StarWarsDbContext context)
        {
            _context = context;
        }

        public List<AbilityEntity> GetAbilitiesByPlayerId(Guid playerId)
        {
            var abilityIds = _context.PlayerAbilities
                .Where(pa => pa.PlayerId == playerId)
                .Select(pa => pa.AbilityId)
                .ToList();

            return _context.Abilities.Where(a => abilityIds.Contains(a.Id)).ToList();
        }

        public void AddAbilityToPlayer(Guid playerId, AbilityEntity ability)
        {
            if (!_context.Abilities.Any(a => a.Id == ability.Id))
            {
                _context.Abilities.Add(ability);
            }

            _context.PlayerAbilities.Add((playerId, ability.Id));
        }
    }
}