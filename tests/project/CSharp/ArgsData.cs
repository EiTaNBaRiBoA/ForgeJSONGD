using Godot;

[GlobalClass]
public partial class ArgsData : GodotObject
{
	[Export]
	public int Count { get; set; }

	[Export]
	public string Label { get; set; } = "";

	// Godot creates C# scripts with the parameterless constructor.
	public ArgsData()
	{
		TestObjects.Track(this); // freed at the scene's end (TestObjects)
	}

	public ArgsData(int count, string label)
	{
		TestObjects.Track(this);
		Count = count;
		Label = label;
	}

	public Godot.Collections.Array _forge_constructor_args() => new() { Count, Label };
}
