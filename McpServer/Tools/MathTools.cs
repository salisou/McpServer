using System.ComponentModel;
using ModelContextProtocol.Server;

[Description("Math utilities for MCP and local HTTP endpoints.")]
internal sealed class MathTools
{
    [McpServerTool]
    [Description("Adds two integers.")]
    public int Add(
        [Description("First addend")] int left,
        [Description("Second addend")] int right) => left + right;

    [McpServerTool]
    [Description("Multiplies two integers.")]
    public int Multiply(
        [Description("Multiplicand")] int multiplicand,
        [Description("Multiplier")] int multiplier) => multiplicand * multiplier;

    [McpServerTool]
    [Description("Returns whether the provided integer is a prime number.")]
    public bool IsPrime(
        [Description("Value to test")] int number)
    {
        if (number < 2)
        {
            return false;
        }

        if (number % 2 == 0)
        {
            return number == 2;
        }

        var limit = (int)Math.Sqrt(number);
        for (var i = 3; i <= limit; i += 2)
        {
            if (number % i == 0)
            {
                return false;
            }
        }

        return true;
    }
}
