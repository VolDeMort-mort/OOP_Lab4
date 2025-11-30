
using StarWars.Services;

namespace StarWars.Commands
{
    public class AddPlayerCommand : IConsoleCommand
    {
        private readonly IPlayerService _service;

        public AddPlayerCommand(IPlayerService service)
        {
            _service = service;
        }

        public string Description => "Recruit a new player";

        public void Execute()
        {
            Console.Write("Enter name: ");
            string name = Console.ReadLine();
            Console.Write("Enter faction (JediOrder/GalacticEmpire): ");
            string faction = Console.ReadLine();

            _service.CreatePlayer(name, faction);
        }
    }
}