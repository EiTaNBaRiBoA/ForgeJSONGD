using Godot;

// Two classes in one file: only the one named like the file can be found by name (a Godot rule).
[GlobalClass]
public partial class MultiClassFile : GodotObject
{
	// registered, so the scene frees it at its end (TestObjects)
	public MultiClassFile() => TestObjects.Track(this);

	[Export] public string First { get; set; } = "first";
}

[GlobalClass]
public partial class SecondInFile : GodotObject
{
	// registered, so the scene frees it at its end (TestObjects)
	public SecondInFile() => TestObjects.Track(this);

	[Export] public string Second { get; set; } = "second";
}
