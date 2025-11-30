using System;
using StarWars.Data;
using StarWars.Repositories;
using StarWars.Services;
using StarWars.Commands;

static void Main(string[] args)
{
    Console.WriteLine("Initializing Galactic Systems...");

    // 1. Context (Data Layer)
    var dbContext = new StarWarsDbContext();

    // 2. Services (Business Logic Layer)
    var playerService = new PlayerService(dbContext);

    // 3. Command Invoker (Presentation/Control Layer)
    var invoker = new CommandInvoker();

    // Реєстрація команд
    invoker.RegisterCommand(new ListPlayersCommand(playerService));
    invoker.RegisterCommand(new AddPlayerCommand(playerService));

    // Команда перегляду статистики (вимагає репозиторіїв для читання)
    invoker.RegisterCommand(new PlayerStatsCommand(playerRepo, abilityRepo));

    // Команда видачі спорядження
    invoker.RegisterCommand(new EquipCommand(playerService));

    // Оновлена команда битви (тепер запитує тип гри)
    // Примітка: Вам треба оновити StartBattleCommand, щоб вона зчитувала тип гри (War/Training)
    // або передавати хардкод, наприклад:
    invoker.RegisterCommand(new StartBattleCommand(playerService));

    Console.WriteLine("System Ready.");

    // 4. Run Application
    invoker.Run();
}
