using ProHomeWork6.Interfaces;

namespace ProHomeWork6.Services;

public class GameController : IGameController
{
    private readonly GameLogic _logic;
    private readonly IGameUI _ui;

    public GameController(GameLogic logic, IGameUI ui)
    {
        _logic = logic;
        _ui = ui;
    }

    public void Start()
    {
        _ui.ShowMessage("Начинаем игру 'Угадай число'!");
        while (_logic.HasAttempts())
        {
            _ui.ShowMessage("Введите число:");
            var guess = _ui.GetUserGuess();
            var result = _logic.Guess(guess);
            _ui.ShowMessage(result);
            if (result == "Угадал!") break;
        }
    }
}