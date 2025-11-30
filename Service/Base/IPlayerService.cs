using System;
using System.Collections.Generic;
using StarWars.Services.Views; 
namespace StarWars.Services.Base
{
    public interface IPlayerService
    {
        List<PlayerView> GetAllPlayers(); 
        PlayerView GetPlayerDetails(Guid id); 

        void CreatePlayer(string name, string faction);
        void RunBattle(Guid id1, Guid id2, string gameType);
        void GiveEquipment(Guid playerId, string itemName, double atk, double def);
    }
}