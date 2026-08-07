using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Linq;
using System.Runtime.CompilerServices;
using Godot;

public abstract class Generator
{
    public int[] states {get; protected set;}
    // value for current, neighboor aceptable value, neighboor position 0 left 1 up 2 right 3 down
    public List<(int val, int neighboor, int position)> Restrictions {get; protected set;}
    public int[][] Wave {get; protected set;}
    public bool[][] Coheficients {get; protected set;}
    public int[] Dimentions {get; protected set;}
    public int Seed {get; protected set;}

    public Random Randomer {get; protected set;}

    public Generator(int[] example, int[] exampleDimentions, int[] resultDimentions, Random randomer=null, int seed=0)
    {
        if (randomer==null)
        {
            if (seed == 0)
            {
                Seed = System.Environment.TickCount;
                
            }
            else
            {
                Seed = seed;
            }
            Randomer = new Random(Seed);
        }
        else
        {
            Randomer = randomer;
        }
        SetInitialsValues(example, exampleDimentions, resultDimentions);
    }

    private void SetInitialsValues(int[] example, int[] exampleDimentions, int[] resultDimentions)
    {
        SetDimentions(exampleDimentions, resultDimentions);
        SetRestrictions(example, exampleDimentions);
        var waveP =  new HashSet<int>[Dimentions.Aggregate((x, y) => x * y)];
        for (int i = 0; i < waveP.Length; i++)
        {
            waveP[i] = [.. example];
        }
        Wave = new int[waveP.Length][];
        Coheficients = new bool[waveP.Length][];
        for (int i = 0; i < waveP.Length; i++)
        {
            Wave[i] = [.. waveP[i]];
            Coheficients[i] = [.. Wave[i].Select(x => true)];
        }
    }

    public int[] Generate(int[] example = null, int[] exampleDimentions = null, int[] resultDimentions = null)
    {
        if (example != null && exampleDimentions != null && resultDimentions != null)
        {
            SetInitialsValues(example, exampleDimentions, resultDimentions);
        }
        bool valid = true;
        while(valid)
        {
            var (pos,val) = FindMinimumEntropy();
            if (val == 0)
            {
                valid = false;
                break;
            }
            if (val == 1)
            {
                break;
            }
            CollapseValue(pos);
            Propagate(pos);
        }
        if(!valid)
        {
            return [];
        }
        var res = Coheficients.Select(x => Array.FindIndex(x, y => y == true)).Select((x,i)=>Wave[i][x]);
        return [..res];
    }

    protected void Propagate(int index)
    {
        var neighboors = GetNeighbours(index);
        for (int i = 0; i < neighboors.Length; i++)
        {
            
            if (neighboors[i] != null)
            {
                bool updated = false;
                var valids = Coheficients[index].Select((v,j) => v ? j : -1).Where(j => j != -1).ToArray();
                var newPosibleStates = new HashSet<int>();
                foreach (var value in valids)
                {
                    var state = Wave[index][value];
                    var states = Restrictions.Where(x => x.val==state && x.position==i).Select(v => v.neighboor).ToArray();
                    foreach (var stt in states)
                    {
                        newPosibleStates.Add(stt);
                    }
                }
                List<int> indexesStates = [];
                // Loop through the array once (O(n) time complexity)
                for (int j = 0; j < Wave[(int)neighboors[i]].Length; j++)
                {
                    if (newPosibleStates.Contains(Wave[(int)neighboors[i]][j])) // Test the predicate
                    {
                        indexesStates.Add(j); // Add index if match
                    }
                }
                for (int j = 0; j < Coheficients[(int)neighboors[i]].Length; j++)
                {
                    if (!indexesStates.Contains(j) && Coheficients[(int)neighboors[i]][j])
                    {
                        Coheficients[(int)neighboors[i]][j] = false;
                        updated = true;
                    }
                }
                if (updated)
                {
                    Propagate((int)neighboors[i]);
                }
            }
        }
    }

    public int? CollapseValue(int index)
    {
        //lacks randomnes to be defined with seeding
        int? value = null;
        while (value == null)
        {
            var randomIndex = Randomer.Next(0, Coheficients[index].Length);
            if (Coheficients[index][randomIndex])
            {
                value = randomIndex;
            }
        }
        for (int i = 0; i < Coheficients[index].Length; i++)
        {
            if (i != value)
            {
                Coheficients[index][i] = false;
            }
        }
        /*for (int i = 0; i < Coheficients[index].Length; i++)
        {
            if(value == null)
            {
                if (Coheficients[index][i]) value = Randomer.Next(0, Coheficients[index].Length);
            } else
            {
                Coheficients[index][i] = false;
            }
        }*/
        return value;
    }

    public (int,int) FindMinimumEntropy()
    {
        //start at max value
        var currentMinEntropy = Coheficients[0].Length + 100;
        int result = 0;
        int backupEntropy = 0;
        int backupResult = 0;

        for (int i = 0; i < Coheficients.Length; i++)
        {
            var entropy = Coheficients[i].Count(x => x);
            if(entropy == 1 && currentMinEntropy != 1)
            {
                backupEntropy = currentMinEntropy;
                backupResult = result;
            }
            if(entropy > 1 && currentMinEntropy == 1)
            {
                backupEntropy = entropy;
                backupResult = i;
            }
            result = currentMinEntropy <= entropy ? result : i;
            currentMinEntropy = currentMinEntropy <= entropy ? currentMinEntropy : entropy;
            if (currentMinEntropy < 1)
            {
                return (result, currentMinEntropy);
            }
        }
        if (backupEntropy != 0 && backupEntropy != Coheficients[0].Length + 100)
        {
            return (backupResult, backupEntropy);
        }
        return (result, currentMinEntropy);
        
    }

    protected abstract void SetRestrictions(int[] example, int[] exampleDimentions);

    protected abstract void SetDimentions(int[] exampleDimentions, int[] resultDimentions);

    public abstract int[] GetPosition(int index, int[] dimentions = null);

    public abstract int?[] GetNeighbours(int index, int[] dimentions = null);

}
