using System;
using System.Collections.Generic;
using System.Linq;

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

    public override int[] GetPosition(int index, int[] dimentions = null)
    {
        dimentions ??= this.Dimentions;
        if (dimentions != null && dimentions.Length == 2)
        {
            if (index>dimentions.Aggregate((x,y)=>x*y)) throw new IndexOutOfRangeException("uff");
            int x = index % dimentions[0];
            int y = index / dimentions[0];
            return [x, y];
        }

        throw new Exception("dimentions not set");
    }

    public override int?[] GetNeighbours(int index, int[] dimentions = null)
    {
        int[] position = GetPosition(index, dimentions);
        dimentions ??= this.Dimentions;
        int? left = position[0]==0 ? null : index - 1;
        int? right = position[0]==dimentions[0]-1 ? null : index + 1;
        int? up = position[1]==0 ? null : index - dimentions[0];
        int? down = position[1]==dimentions[1]-1 ? null : index + dimentions[0];
        return [left,up,right,down];
    }

    protected override void SetRestrictions(int[] example, int[] exampleDimentions)
    {
        int xSize = exampleDimentions[0], ySize = exampleDimentions[1];
        var restrictions = new List<(int val, int neighboor, int position)>();
        for (int i = 0; i < example.Length; i++)
        {
            var neighboors = GetNeighbours(i, exampleDimentions);
            restrictions.Add((example[i],neighboors[0]==null?-1:example[(int)neighboors[0]],0));
            restrictions.Add((example[i],neighboors[1]==null?-1:example[(int)neighboors[1]],1));
            restrictions.Add((example[i],neighboors[2]==null?-1:example[(int)neighboors[2]],2));
            restrictions.Add((example[i],neighboors[3]==null?-1:example[(int)neighboors[3]],3));

        }
        this.Restrictions = restrictions;
        /*this.Restrictions = new List<(int val, int neighboor, int position)> 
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
        };*/
    }
}