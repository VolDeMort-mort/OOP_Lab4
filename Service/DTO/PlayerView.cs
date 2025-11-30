using System;
using System.Collections.Generic;

namespace StarWars.Services.Views
{
    public class PlayerView
    {
        public Guid Id { get; set; }
        public string DisplayName { get; set; } // Наприклад: "[Jedi] Luke"
        public string Faction { get; set; }
        public int Rating { get; set; }
        public double HealthStatus { get; set; } // Поточне здоров'я
        public List<string> KnownAbilities { get; set; } = new List<string>();
    }
}