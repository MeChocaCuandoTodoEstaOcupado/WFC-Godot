using System;
using System.Collections.Generic;

public class Generator2D : Generator
{
    public Generator2D(int[] example, int[] exampleDimentions, int[] resultDimentions) : base(example, exampleDimentions, resultDimentions)
    {
    }

    static void Test(int a)
    {
        Console.WriteLine("line");
    }


    protected override void SetDimentions(int[] exampleDimentions, int[] resultDimentions)
    {
        
        if (exampleDimentions.Length != 2 || resultDimentions.Length != 2)
        {
            throw new Exception("dimentions invalid");
        }
        this.Dimentions = resultDimentions;
    }

    public override int[] GetPosition(int index)
    {
        if (this.Dimentions != null && this.Dimentions.Length == 2)
        {
            if (index>Wave.Length) throw new IndexOutOfRangeException("uff");
            int x = index % Dimentions[0];
            int y = index / Dimentions[0];
            return [x, y];
        }

        throw new Exception("dimentions not set");
    }

    public override int?[] GetNeighbours(int index)
    {
        int[] position = GetPosition(index);
        int? left = position[0]==0 ? null : index - 1;
        int? right = position[0]==Dimentions[0]-1 ? null : index + 1;
        int? up = position[1]==0 ? null : index - Dimentions[0];
        int? down = position[1]==Dimentions[1]-1 ? null : index + Dimentions[0];
        return [left,up,right,down];
    }

    protected override void SetRestrictions(int[] example, int[] exampleDimentions)
    {
        this.Restrictions = new List<(int val, int neighboor, int position)> 
        {
            (1,2,2),
            (1,4,3),
            (2,1,0),
            (2,3,2),
            (2,5,3),
            (3,2,0),
            (3,6,3),
            (4,1,1),
            (4,5,2),
            (4,7,3),
            (5,4,0),
            (5,2,1),
            (5,6,2),
            (5,8,3),
            (6,5,0),
            (6,3,1),
            (6,9,3),
            (7,4,1),
            (7,8,2),
            (8,7,0),
            (8,5,1),
            (8,9,2),
            (9,8,0),
            (9,6,1)
        };
    }
}