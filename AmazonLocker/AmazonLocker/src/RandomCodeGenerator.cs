using System.Security.Cryptography;

namespace AmazonLocker.src;

public class RandomCodeGenerator
{
    private readonly int _randomNumberExclusiveMax;

    public RandomCodeGenerator(int randomNumberExclusiveMax = 1_000_000)
    {
        _randomNumberExclusiveMax = randomNumberExclusiveMax;
    }

    public string Generate()
    {
        return RandomNumberGenerator.GetInt32(_randomNumberExclusiveMax).ToString("D6");
    }
}
