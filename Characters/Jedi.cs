using StarWars.Characters;
using System.Xml.Linq;

namespace StarWars.Core
{
    public class Jedi : BaseCharacter
    {
        public Jedi(string name) : base(name) { MaxHealth = 110; Health = MaxHealth; }
        public override void TakeDamage(Ability ability)
        {
            double reducedDmg = ability.Damage * 0.8; // Jedi deflection
            Health -= reducedDmg;
            LastLog = $"{Name} deflects part of the attack, taking {reducedDmg:F1} damage.";
        }
    }
}