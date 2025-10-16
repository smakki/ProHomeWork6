using System.Text.Json;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.Configuration.Json;
using System.Text.Json;
using Microsoft.Extensions.DependencyInjection;
using ProHomeWork6.Services;
using Serilog;
namespace ProHomeWork6;

class Program
{
    static void Main(string[] args)
    {
        const string configFile = "appsettings.json";
        
        GameSettings settings;

        if (File.Exists(configFile))
        {
            // читаем конфиг
            var config = new ConfigurationBuilder()
                .AddJsonFile(configFile, optional: false, reloadOnChange: true)
                .Build();

            settings = config.GetSection("GameSettings").Get<GameSettings>() ?? new GameSettings();
        }
        else
        {
            // используем дефолтные и создаём файл
            settings = new GameSettings();

            var json = JsonSerializer.Serialize(new { GameSettings = settings }, new JsonSerializerOptions { WriteIndented = true });
            File.WriteAllText(configFile, json);
        }
        // Инициализируем игру
        var generator = new RandomGenerator();
        var logic = new GameLogic(settings, generator);
        var ui = new ConsoleGameUI();
        var controller = new GameController(logic, ui);

        controller.Start();
    } 
}