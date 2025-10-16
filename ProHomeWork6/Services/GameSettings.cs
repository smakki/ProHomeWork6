using ProHomeWork6.Interfaces;

namespace ProHomeWork6.Services;

public class GameSettings() : IGameSettings
{
        public int Min { get; } = 1;
        public int Max { get; } = 100;
        public int Attempts { get; } = 5;
}