using Godot;

[GlobalClass]
public partial class ItemHolderCs : GodotObject
{
	// registered, so the scene frees it at its end (TestObjects)
	public ItemHolderCs() => TestObjects.Track(this);

	[Export] public ItemResourceCs Item { get; set; }

	[Export] public Godot.Collections.Array<ItemResourceCs> Items { get; set; } = new();
}
