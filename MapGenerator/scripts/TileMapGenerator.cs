
using System.Collections.Generic;
using System.Linq;
using Godot;

public partial class TileMapGenerator : Node2D
{
	[Export]
	public TileMapLayer TileMapExample {get;set;}
	[Export]
	public TileMapLayer TileMapResult {get;set;}
	// Called when the node enters the scene tree for the first time.
	public override void _Ready()
	{
		GD.Print("TileMapExample.GetUsedRect()");
		var usedCells = TileMapExample.GetUsedRect();
		GD.PrintS(usedCells);
		GD.PrintS(usedCells.Position.X);
		GD.PrintS(usedCells.Position.Y);
		GD.PrintS(usedCells.End.X);
		GD.PrintS(usedCells.End.Y);
		GD.PrintS(TileMapExample.GetCellSourceId(new Vector2I(4,-3)));
		var a = TileMapExample.GetCellSourceId(new Vector2I(4,-3));
		var cord = TileMapExample.GetCellAtlasCoords(new Vector2I(4,-3));
		GD.PrintS(cord);
		GD.PrintS(new Vector2I(0,0) == new Vector2I(0,0));
		var mapValues = new HashSet<(int source, int x, int y)>();
		var exampleValues = new (int source, int x, int y)[usedCells.Size.X * usedCells.Size.Y];
		int pos = 0;
		for (int i = usedCells.Position.X; i < usedCells.End.X; i++)
		{
			for (int j = usedCells.Position.Y; j < usedCells.End.Y; j++)
			{
				var source = TileMapExample.GetCellSourceId(new Vector2I(i,j));
				var cords = TileMapExample.GetCellAtlasCoords(new Vector2I(i,j));
				mapValues.Add((source, cords.X, cords.Y));
				exampleValues[pos] = (source, cords.X, cords.Y);
				pos++;
			}
		}
		foreach (var value in mapValues)
		{
			GD.PrintS(value);
		}
		GD.Print("exampleValues");
		foreach (var value in exampleValues)
		{
			GD.PrintS(value);
		}
		var examplegrid = new int[usedCells.Size.X * usedCells.Size.Y];
		var mapValuesList = mapValues.ToList();
		for (int i = 0; i < exampleValues.Length; i++)
		{
			examplegrid[i] = mapValuesList.IndexOf(exampleValues[i]);
		}
		GD.Print("examplegrid");
		for (int i = 0; i < examplegrid.Length; i++)
		{
			GD.PrintS(examplegrid[i]);
		}
		var resultgrid = new int[28 * 28];
		var index = 0;
		for (int i = 0; i < 28; i++)
		{
			for (int j = 0; j < 28; j++)
			{
				resultgrid[index] = -1;
				var source = TileMapResult.GetCellSourceId(new Vector2I(i,j));
				var cords = TileMapResult.GetCellAtlasCoords(new Vector2I(i,j));
				if (mapValues.Contains((source, cords.X, cords.Y)) && source != -1 && cords != new Vector2I(-1,-1))
				{
					resultgrid[index] = mapValuesList.IndexOf((source, cords.X, cords.Y));
				}
				index++;
			}
		}
		GD.Print("resultgrid");
		for (int i = 0; i < resultgrid.Length; i++)
		{
			GD.PrintS(resultgrid[i]);
		}
		Generator2D gen = new Generator2D(examplegrid,[usedCells.Size.Y, usedCells.Size.X],[28,28]);
		var newGrid = gen.Generate(resultStates: resultgrid);
		GD.Print("newGrid");
		for (int i = 0; i < newGrid.Length; i++)
		{
			GD.PrintS(newGrid[i]);
		}
		for (int i = 0; i < newGrid.Length; i++)
		{
			var poss = gen.GetPosition(i);
			var value = newGrid[i];
			var cords = mapValuesList[value];
			TileMapResult.SetCell(new Vector2I(poss[1],poss[0]),cords.source,new Vector2I(cords.x,cords.y));
		}
	}

	// Called every frame. 'delta' is the elapsed time since the previous frame.
	public override void _Process(double delta)
	{
	}
}
