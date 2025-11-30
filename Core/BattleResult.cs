// File: Core/BattleResult.cs
using StarWars.Characters;
using System.Collections.Generic;

namespace StarWars.Core
{
    public class BattleResult
    {
        public BaseCharacter Winner { get; set; }
        public List<string> Logs { get; set; } = new List<string>();
        public int RatingStake { get; set; }
    }
}