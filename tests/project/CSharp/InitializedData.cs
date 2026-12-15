using Godot;

[GlobalClass]
public partial class InitializedData : GodotObject
{
	// registered, so the scene frees it at its end (TestObjects)
	public InitializedData() => TestObjects.Track(this);

	// Initialized, like most C# members.
	[Export] public Data Friend { get; set; } = new Data();
}
