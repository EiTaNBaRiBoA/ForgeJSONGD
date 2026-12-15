using Godot;

[GlobalClass]
public partial class RenamedData : GodotObject
{
	// registered, so the scene frees it at its end (TestObjects)
	public RenamedData() => TestObjects.Track(this);

	// Was called "Name" in older versions.
	[Export] public string DisplayName { get; set; } = "default";

	public Godot.Collections.Dictionary _forge_renamed_properties() => new() { { "Name", "DisplayName" } };
}
