using Godot;

public partial class TileMapGenerator : Node2D
{
	[Export]
	public TileMapLayer TileMapExample {get;set;}
	// Called when the node enters the scene tree for the first time.
	public override void _Ready()
	{
		GD.Print("TileMapExample.GetUsedRect()");
		GD.PrintS(TileMapExample.GetUsedRect());
		GD.PrintS(TileMapExample.GetCellSourceId(new Vector2I(-3,-3)));
		var a = TileMapExample.GetCellSourceId(new Vector2I(-3,-3));
		var cord = TileMapExample.GetCellAtlasCoords(new Vector2I(-3,-3));
		GD.PrintS(cord);
		TileMapExample.SetCell(new Vector2I(0,0),a,cord);
		GD.PrintS(new Vector2I(0,0) == new Vector2I(0,0));
	}

	// Called every frame. 'delta' is the elapsed time since the previous frame.
	public override void _Process(double delta)
	{
	}
}
