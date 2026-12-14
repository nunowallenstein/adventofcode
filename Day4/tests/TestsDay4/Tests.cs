namespace TestsDay4;

public class Tests
{
    [Fact]
    public void SimpleBarcodes()
    {
       Assert.Equal(3,Utils.MinimumInstructionsCounter("rgbrgbrgbr"));
       Assert.Equal(2,Utils.MinimumInstructionsCounter("?rv"));
       Assert.Equal(5,Utils.MinimumInstructionsCounter("o??v???y"));
       Assert.Equal(4,Utils.MinimumInstructionsCounter("??bg?v??")); 
       Assert.Equal(1,Utils.MinimumInstructionsCounter("??b?????"));
       Assert.Equal(1,Utils.MinimumInstructionsCounter("???"));
    }
    [Fact]
    public void ComplexBarcode()
    {
        Assert.Equal(16,Utils.MinimumInstructionsCounter("rro???g?g?????r???????g???yy?v?o???vb?g???y??v?or????r?o????????r??v?r"));
    }
}
