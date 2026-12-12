namespace tests;

public class UnitTests
{
    [Theory]
    [InlineData(11,"roygbv")]
    [InlineData(30,"vbgyor")]
    [InlineData(35,"vvvvvv")]
    public void TestingDistances(int expectedDistance, string inputProgram)
    {
        Assert.Equal(expected:expectedDistance,actual: inputProgram.MeasureProgramDistance());
    }

    [Fact]
    public void TestingMaxDistance()
    {
        var inputProgram = "vrvbvg";

        Assert.Equal(expected: "rvvvbg",actual: inputProgram.RearrangedMaxDistanceProgram());
        Assert.Equal(expected: 33, actual: inputProgram.RearrangedMaxDistanceProgram().MeasureProgramDistance()); 
    }
}
