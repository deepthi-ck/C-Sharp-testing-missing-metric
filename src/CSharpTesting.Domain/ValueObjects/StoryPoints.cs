namespace CSharpTesting.Domain.ValueObjects;

public readonly record struct StoryPoints(int Value)
{
    public static StoryPoints Create(int value)
    {
        if (value < 1 || value > 21)
        {
            throw new ArgumentOutOfRangeException(nameof(value), "story points must be 1-21");
        }

        return new StoryPoints(value);
    }
}
