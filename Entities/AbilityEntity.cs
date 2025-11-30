// File: Entities/AbilityEntity.cs
using System;

namespace StarWars.Entities
{
    public enum ForceSide { Light, Dark, Neutral }

    public class AbilityEntity
    {
        public Guid Id { get; set; }
        public string Name { get; set; }
        public double Damage { get; set; }
        public ForceSide Side { get; set; }
    }
}