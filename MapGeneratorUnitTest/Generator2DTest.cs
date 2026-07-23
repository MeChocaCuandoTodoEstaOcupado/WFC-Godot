namespace MapGeneratorUnitTest;


public class Generator2DTest
{
    [Fact]
    public void TestvalidDimentions()
    {
        var gen = new Generator2D([1,2,3],[1,3],[2,3],seed:1);
        Assert.Equal(2, gen.Dimentions[0]);
        Assert.Equal(3, gen.Dimentions[1]);
    }

    [Fact]
    public void TestInvalidDimentions()
    {
        Assert.Throws<Exception>(() => new Generator2D([1,2,3],[2],[2,3,3],seed:1));
    }


    [Fact]
    public void TestFindMinimumEntropy()
    {
        var gen = new Generator2D([1,2,3],[1,3],[2,3],seed:1);
        Assert.Equal((0,3), gen.FindMinimumEntropy());
    }

    
    [Theory]
    [InlineData(3, 1, 1)]
    [InlineData(0, 0, 0)]
    [InlineData(4, 0, 2)]
    [InlineData(5, 1, 2)]
    public void TestGetPosition(int position, int x, int y)
    {
        var gen = new Generator2D([1,2,3],[1,3],[2,3],seed:1);
        Assert.Equal([x,y], gen.GetPosition(position));
    }

    [Fact]
    public void TestErrorGetPosition()
    {
        var gen = new Generator2D([1,2,3],[1,3],[2,3],seed:1);
        Assert.Throws<IndexOutOfRangeException>(() => gen.GetPosition(8));
    }

    [Theory]
    [InlineData(3, null, 0, 4, 6)]
    [InlineData(0, null, null, 1, 3)]
    [InlineData(4, 3, 1, 5, 7)]
    [InlineData(7, 6, 4, 8, null)]
    public void TestGetNeighbours(int position, int? left, int? up, int? right, int? down)
    {
        var gen = new Generator2D([1,2,3,4,5,6,7,8,9],[3,3],[3,3],seed:1);
        Assert.Equal([left, up, right, down], gen.GetNeighbours(position));
    }

    [Fact]
    public void TestErrorGetNeighbours()
    {
        var gen = new Generator2D([1,2,3],[1,3],[2,3],seed:1);
        Assert.Throws<IndexOutOfRangeException>(() => gen.GetNeighbours(8));
    }

    [Fact]
    public void TestresultGenerate()
    {
        var gen = new Generator2D([1,2,3,4,5,6,7,8,9],[3,3],[3,3],seed:1);
        Assert.Equal([1,2,3,4,5,6,7,8,9], gen.Generate());
    }

    [Fact]
    public void Testrandom()
    {
        var random = new Random(1);
        random.Next(1, 9);
        Assert.Equal(1, random.Next(1, 9));
        Assert.Equal(4, random.Next(1, 9));
        Assert.Equal(7, random.Next(1, 9));
        Assert.Equal(6, random.Next(1, 9));
        Assert.Equal(4, random.Next(1, 9));
        Assert.Equal(3, random.Next(1, 9));
        Assert.Equal(8, random.Next(1, 9));
        Assert.Equal(1, random.Next(1, 9));
        Assert.Equal(6, random.Next(1, 9));
        Assert.Equal(1, random.Next(1, 9));
        Assert.Equal(2, random.Next(1, 9));
    }

}
