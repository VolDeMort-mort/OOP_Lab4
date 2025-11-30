// File: Entities/PlayerEntity.cs
using StarWars.Entities;
using System;

namespace StarWars.Entities
{
    public class PlayerEntity
    {
        public Guid Id { get; set; }
        public string Name { get; set; }
        public string Faction { get; set; } // JediOrder, GalacticEmpire, RebelAlliance
        public double Health { get; set; }
        public double MaxHealth { get; set; }
        public int Rating { get; set; }
    }
}