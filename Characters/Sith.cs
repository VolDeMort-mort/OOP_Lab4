using StarWars.Core;
using StarWars.Characters;

namespace StarWars.Characters
{
    public class Sith : BaseCharacter
    {
        public Sith(string name) : base(name) { MaxHealth = 130; Health = MaxHealth; }
        public override void TakeDamage(Ability ability)
        {
            Health -= ability.Damage;
            LastLog = $"{Name} takes full force of attack ({ability.Damage:F1} dmg) but uses pain to fuel anger.";
        }
    }
}