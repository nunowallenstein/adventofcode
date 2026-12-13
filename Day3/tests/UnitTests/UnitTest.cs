namespace UnitTests;

public class UnitTest
{
    [Fact]
    public void Test1()
    {
        using var reader = new StreamReader(@"..\..\..\..\..\Input\input.txt");

        var s = reader.ReadToEnd();

    }
    [Fact]
    public void TestLoadMatrix()
    {
        var stringInputCharArray = new char[]{'a','b','\n','c','d','\n'};
        var stringInput= new string(stringInputCharArray);

        var matrix = stringInput.LoadForestMatrix();

        Assert.Equal(expected:'a',matrix[0,0]);
        Assert.Equal(expected:'b',matrix[0,1]);
        Assert.Equal(expected:'c',matrix[1,0]);
        Assert.Equal(expected:'d',matrix[1,1]);
    }

    [Fact]
    public void TestSquareCouting()
    {

        var stringInput="""
                        #...#
                        .....
                        .....
                        .....
                        #...#

                        """.Replace("\r\n","\n");

        var matrix = stringInput.LoadForestMatrix();

       var squareNumber = matrix.GetSquareNumber();

       Assert.Equal(1,squareNumber);
    }

    
    [Fact]
    public void TestSquareCouting_Example2()
    {

        var stringInput="""
                        #####
                        #####
                        #####
                        #####
                        #####

                        """.Replace("\r\n","\n");

        var matrix = stringInput.LoadForestMatrix();

       var squareNumber = matrix.GetSquareNumber();

       Assert.Equal(30,squareNumber);
    }

        [Fact]
    public void TestSquareCouting_ExampleRotatingSquares()
    {

        var stringInput="""
                        #######
                        #######
                        #######
                        #######
                        #######
                        #######
                        #######
                        
                        """.Replace("\r\n","\n");

        var matrix = stringInput.LoadForestMatrix();

       var squareNumber = matrix.GetSquareNumberWithRotations();

       Assert.Equal(196,squareNumber);
    }
}
