using Godot;

[GlobalClass]
public partial class CustomData : GodotObject
{
	// registered, so the scene frees it at its end (TestObjects)
	public CustomData() => TestObjects.Track(this);

	public string Code { get; set; } = "";

	// Replaces the automatic serialization.
	public Godot.Collections.Dictionary _forge_serialize() => new() { { "packed", "code:" + Code } };

	// C# classes use an instance method: it receives the JSON and returns the finished object.
	public GodotObject _forge_deserialize(Godot.Collections.Dictionary json)
	{
		Code = ((string)json["packed"]).Substring("code:".Length);
		return this;
	}
}
