using System;
using System.Collections.Generic;
using StarWars.Core;

namespace StarWars.Characters
{
    public abstract class BaseCharacter
    {
        public string Name { get; set; }
        public double Health { get; set; }
        public double MaxHealth { get; set; }
        public int Rating { get; protected set; }
        public List<Ability> Abilities { get; set; } = new List<Ability>();
        public string LastLog { get; protected set; }

        private static Random rnd = new Random();

        public BaseCharacter(string name) { Name = name; }

        public Ability UseAbility()
        {
            if (Abilities.Count == 0) return new Ability("Panic", 0);
            var ability = Abilities[rnd.Next(Abilities.Count)];
            LastLog = $"{Name} uses {ability.Name}!";
            return ability;
        }

        public abstract void TakeDamage(Ability ability);
        public void ChangeRating(int delta) => Rating += delta;
    }
}