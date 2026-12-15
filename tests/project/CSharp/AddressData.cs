using Godot;

[GlobalClass]
public partial class AddressData : GodotObject
{
	// registered, so the scene frees it at its end (TestObjects)
	public AddressData() => TestObjects.Track(this);

	[Export] public string City { get; set; } = "";

	[Export] public string Zip { get; set; } = "";

	public Godot.Collections.Dictionary _forge_json_keys() => new() { { "City", "city" }, { "Zip", "zip" } };
}
