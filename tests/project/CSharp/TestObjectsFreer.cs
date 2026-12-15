using Godot;

// TestObjects.FreeAll for the GDScript scenes, which reach C# through an object (TestUtil.finish).
public partial class TestObjectsFreer : RefCounted
{
	public int FreeAll() => TestObjects.FreeAll();
}
