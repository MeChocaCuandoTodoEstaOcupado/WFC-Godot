using System;

public class Generator3D : Generator
{

    private int? planesize = 0;

    public Generator3D(int[] example, int[] exampleDimentions, int[] resultDimentions) : base(example, exampleDimentions, resultDimentions)
    {
    }

    static void Test(int a)
    {
        Console.WriteLine("line");
    }


    protected override void SetDimentions(int[] exampleDimentions, int[] resultDimentions)
    {
        
        if (exampleDimentions.Length != 3 || resultDimentions.Length != 3)
        {
            throw new Exception("dimentions invalid");
        }
        planesize = resultDimentions[0]*resultDimentions[1];
        Dimentions = resultDimentions;
    }

    public override int[] GetPosition(int index)
    {
        if (this.Dimentions != null && this.Dimentions.Length == 3 && planesize != null)
        {
            
            int z = (int)(index / planesize);
            index = (int)(index - planesize*z);
            int x = index % Dimentions[0];
            int y = index / Dimentions[0];
            return [x, y];
        }

        throw new Exception("dimentions not set");
    }

    public override int?[] GetNeighbours(int index)
    {
        return [];
    }

    protected override void SetRestrictions(int[] example, int[] exampleDimentions)
    {
        throw new NotImplementedException();
    }
}
