using StarWars.Services;

namespace StarWars.Commands
{
    public interface IConsoleCommand
    {
        string Description { get; }
        void Execute();
    }
}