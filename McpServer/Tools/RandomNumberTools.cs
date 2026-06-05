using System.ComponentModel;
using ModelContextProtocol.Server;

[Description("Random generation tools for MCP and local HTTP endpoints.")]
internal sealed class RandomNumberTools
{
    [McpServerTool]
    [Description("Generates a random number between the specified minimum and maximum values.")]
    public int GetRandomNumber(
        [Description("Minimum value (inclusive)")] int min = 0,
        [Description("Maximum value (exclusive)")] int max = 100)
    {
        if (min >= max)
        {
            throw new ArgumentException("The minimum value must be less than the maximum value.", nameof(min));
        }

        return Random.Shared.Next(min, max);
    }

    [McpServerTool]
    [Description("Returns a random boolean value.")]
    public bool FlipCoin(
        [Description("Number of coin flips to perform.")] int count = 1)
    {
        if (count < 1)
        {
            throw new ArgumentOutOfRangeException(nameof(count), "Count must be at least 1.");
        }

        var heads = 0;
        for (var i = 0; i < count; i++)
        {
            if (Random.Shared.Next(2) == 0)
            {
                heads++;
            }
        }

        return heads > count / 2;
    }

    [McpServerTool]
    [Description("Generates a new random GUID.")]
    public Guid GetRandomGuid() => Guid.NewGuid();
}
