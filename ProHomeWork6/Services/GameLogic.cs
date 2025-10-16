using ProHomeWork6.Interfaces;

namespace ProHomeWork6.Services;

public class GameLogic : IGameLogic
{
    private readonly int _secretNumber;
    private readonly GameSettings _settings;
    private int _attemptsLeft;

    public GameLogic(GameSettings settings, INumberGenerator generator)
    {
        _settings = settings;
        _secretNumber = generator.Generate(settings.Min, settings.Max);
        _attemptsLeft = settings.Attempts;
    }

    public string Guess(int number)
    {
        _attemptsLeft--;
        if (number == _secretNumber) return "Угадал!";
        if (_attemptsLeft == 0) return $"Проиграл! Загаданное число: {_secretNumber}";
        return number < _secretNumber ? "Больше" : "Меньше";
    }

    public bool HasAttempts() => _attemptsLeft > 0;
}