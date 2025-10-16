using ProHomeWork6.Interfaces;

namespace ProHomeWork6.Services;

public class RandomGenerator : INumberGenerator
{
    private readonly Random _random = new();
    public int Generate(int min, int max) => _random.Next(min, max+1);
}