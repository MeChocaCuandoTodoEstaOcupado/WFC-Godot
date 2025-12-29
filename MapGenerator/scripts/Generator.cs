using Godot;
using System;
using System.Collections.Generic;

public abstract class Generator
{
    private int[] _states;
    private List<(int val, int neighboor, int position)> _restrictions;
    static void Test(int a)
    {
        Console.WriteLine("line");
    }

    public abstract void setExample(Object example, Object result);

    public bool generate()
    {
        // flat the matrix to one line to simplify dimensions
        return true;
    }

}
