using ProHomeWork6.Interfaces;

namespace ProHomeWork6.Services;

public class ConsoleGameUI : IGameUI
{
    public void ShowMessage(string message) => Console.WriteLine(message);
    public int GetUserGuess() => int.Parse(Console.ReadLine() ?? "0");   
}