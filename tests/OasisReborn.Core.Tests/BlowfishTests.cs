using OasisReborn.Core.Network.Protocol;
using Xunit;

namespace OasisReborn.Core.Tests;

public class BlowfishTests
{
    [Fact]
    public void Encode_then_decode_returns_the_original_bytes()
    {
        var blowfish = new Blowfish();
        blowfish.Initialize("0123456789abcdef"u8.ToArray());

        var input = new byte[] { 1, 2, 3, 4, 5, 6, 7, 8, 9, 10, 11, 12, 13, 14, 15, 16 };

        var encoded = blowfish.Encode(input);
        var decoded = blowfish.Decode(encoded);

        Assert.NotEqual(input, encoded);
        Assert.Equal(input, decoded);
    }

    [Fact]
    public void Output_length_rounds_up_to_a_multiple_of_eight()
    {
        var blowfish = new Blowfish();

        Assert.Equal(8, blowfish.GetOutputLength(5));
        Assert.Equal(16, blowfish.GetOutputLength(16));
    }
}
