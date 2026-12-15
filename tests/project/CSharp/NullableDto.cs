using Godot;

[GlobalClass]
public partial class NullableDto : GodotObject
{
	// registered, so the scene frees it at its end (TestObjects)
	public NullableDto() => TestObjects.Track(this);

	[Export] public string Name { get; set; } = "";

	// Not initialized: Godot 4.8 reports its declared class, so it is created from the data; with
	// Godot 4.7 (which reported none) it stays null.
	[Export] public AddressData Address { get; set; }

	// This class talks to a web API: it is written and read as standard JSON.
	public bool _forge_plain_json() => true;
}
