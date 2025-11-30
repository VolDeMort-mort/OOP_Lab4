namespace StarWars.Core
{
    public class Ability
    {
        public string Name { get; set; }
        public double Damage { get; set; }
        public Ability(string name, double damage) { Name = name; Damage = damage; }
    }
}