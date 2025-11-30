using System.Linq;
using StarWars.Entities;
using StarWars.Data;
using StarWars.Repositories.Base;

namespace StarWars.Repositories
{
    public class PlayerRepository : IPlayerRepository
    {
        private readonly StarWarsDbContext _context;
        public PlayerRepository(StarWarsDbContext context) => _context = context;

        public List<PlayerEntity> GetAll() => _context.Players;
        public PlayerEntity GetById(Guid id) => _context.Players.FirstOrDefault(p => p.Id == id);

        public void Add(PlayerEntity player)
        {
            player.Id = Guid.NewGuid();
            _context.Players.Add(player);
        }

        public void Update(PlayerEntity player)
        {
            var existing = GetById(player.Id);
            if (existing != null)
            {
                existing.Rating = player.Rating;
                existing.Health = player.Health;
            }
        }
    }
}

