using System;
using System.Collections.Generic;
using StarWars.Data;
using StarWars.Entities;

namespace StarWars.Repositories.Base
{
    public interface IPlayerRepository
    {
        List<PlayerEntity> GetAll();
        PlayerEntity GetById(Guid id);
        void Add(PlayerEntity player);
        void Update(PlayerEntity player);
    }
}