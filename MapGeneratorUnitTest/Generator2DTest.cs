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
    public void TestResultGenerateComplex()
    {
        var example = new int[] {0,
            1,
            1,
            1,
            1,
            1,
            2,
            3,
            4,
            5,
            5,
            5,
            6,
            7,
            3,
            8,
            9,
            10,
            9,
            11,
            7,
            3,
            8,
            10,
            9,
            10,
            11,
            7,
            3,
            8,
            9,
            10,
            9,
            11,
            7,
            3,
            12,
            13,
            13,
            13,
            14,
            7,
            15,
            16,
            16,
            16,
            16,
            16,
            17,
        };
        var exampleDimentions = new int[] {7,7};
        var resultDimentions = new int[] {8,8};
        var expectedResult = new int[] {
            0,
            1,
            1,
            1,
            1,
            1,
            1,
            2,
            3,
            4,
            5,
            5,
            5,
            5,
            6,
            7,
            3,
            8,
            10,
            9,
            10,
            9,
            11,
            7,
            3,
            8,
            9,
            10,
            9,
            10,
            11,
            7,
            3,
            8,
            10,
            9,
            10,
            9,
            11,
            7,
            3,
            8,
            9,
            10,
            9,
            10,
            11,
            7,
            3,
            12,
            13,
            13,
            13,
            13,
            14,
            7,
            15,
            16,
            16,
            16,
            16,
            16,
            16,
            17,
        };
        var gen = new Generator2D(example, exampleDimentions, resultDimentions, seed:1);
        var newGrid = gen.Generate();
        Assert.Equal(expectedResult, newGrid);
    }

    [Fact]
    public void TestResultGenerateBig()
    {
        var example = new int[] {
        0,
        0,
        0,
        0,
        0,
        0,
        0,
        0,
        0,
        0,
        0,
        0,
        0,
        0,
        0,
        0,
        1,
        2,
        2,
        2,
        2,
        2,
        3,
        0,
        0,
        0,
        0,
        0,
        4,
        5,
        6,
        6,
        6,
        7,
        8,
        0,
        0,
        0,
        0,
        0,
        4,
        9,
        10,
        11,
        10,
        12,
        8,
        0,
        0,
        0,
        0,
        0,
        4,
        9,
        11,
        10,
        11,
        12,
        8,
        0,
        0,
        1,
        2,
        2,
        13,
        9,
        10,
        11,
        10,
        12,
        8,
        0,
        0,
        4,
        5,
        6,
        6,
        14,
        15,
        15,
        15,
        16,
        8,
        0,
        0,
        4,
        9,
        10,
        11,
        12,
        13,
        17,
        17,
        17,
        18,
        0,
        0,
        4,
        9,
        10,
        10,
        12,
        8,
        0,
        0,
        0,
        0,
        0,
        0,
        4,
        9,
        11,
        11,
        12,
        8,
        0,
        0,
        0,
        0,
        0,
        0,
        4,
        9,
        11,
        11,
        12,
        8,
        0,
        0,
        0,
        0,
        0,
        0,
        4,
        19,
        15,
        15,
        16,
        8,
        0,
        0,
        0,
        0,
        0,
        0,
        20,
        17,
        17,
        17,
        17,
        18,
        0,
        0,
        0,
        0,
        0,
        0,
        0,
        0,
        0,
        0,
        0,
        0,
        0,
        0,
        0,
        0,
        0,
        };
        var exampleDimentions = new int[] {12,14};
        var resultDimentions = new int[] {28,28};
        var expectedResult = new int[] {
            0,
            1,
            1,
            1,
            1,
            1,
            1,
            2,
            3,
            4,
            5,
            5,
            5,
            5,
            6,
            7,
            3,
            8,
            10,
            9,
            10,
            9,
            11,
            7,
            3,
            8,
            9,
            10,
            9,
            10,
            11,
            7,
            3,
            8,
            10,
            9,
            10,
            9,
            11,
            7,
            3,
            8,
            9,
            10,
            9,
            10,
            11,
            7,
            3,
            12,
            13,
            13,
            13,
            13,
            14,
            7,
            15,
            16,
            16,
            16,
            16,
            16,
            16,
            17,
        };
        var gen = new Generator2D(example, exampleDimentions, resultDimentions, seed:1);
        var newGrid = gen.Generate();
        Assert.Equal(expectedResult, newGrid);
    }

}
