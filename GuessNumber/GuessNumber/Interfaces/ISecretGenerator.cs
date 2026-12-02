namespace GuessNumber
{
    public interface ISecretGenerator
    {
        int Generate(int min, int max);
    }
}
