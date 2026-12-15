using System.Collections.Generic;
using Godot;

// The test classes that extend GodotObject are not freed by C# (only RefCounted objects are). Each one
// registers itself when it is created, and a scene frees what is left at its end: the objects the tests
// made, the ones loading made, and the ones the editor build of Godot makes while it loads a C# script
// (it creates an object of the class to read its exported default values and frees it, but not the
// objects that object's members created, such as "Friend = new Data()").
public static class TestObjects
{
	private static readonly List<GodotObject> Made = new();

	public static void Track(GodotObject created)
	{
		lock (Made)
			Made.Add(created);
	}

	// Frees every registered object that is still alive. Returns how many it freed.
	public static int FreeAll()
	{
		GodotObject[] all;
		lock (Made)
		{
			all = Made.ToArray();
			Made.Clear();
		}
		int freed = 0;
		foreach (GodotObject created in all)
		{
			if (GodotObject.IsInstanceValid(created))
			{
				created.Free();
				freed++;
			}
		}
		return freed;
	}
}
