## Minimal assertion helper shared by the test scenes. Failures are counted and printed to stderr.
class_name TestUtil

static var failures: int = 0
## Every error and warning Godot prints while a scene runs (the engine's, a script's, and the addon's
## own push_warning). finish() fails the scene on one that no test expected with expect_printed(),
## and on an expected one that never came. Loading this class starts listening.
static var _printed: PrintedLog = _listen()
static var _expected: PackedStringArray = []


class PrintedLog extends Logger:
	var _mutex: Mutex = Mutex.new()
	var _lines: PackedStringArray = []

	func _log_error(function: String, file: String, line: int, code: String, rationale: String, _editor_notify: bool, error_type: int, script_backtraces: Array[ScriptBacktrace]) -> void:
		var text: String = (rationale if rationale != "" else code).replace("\n", " ").strip_edges()
		text = ("warning: " if error_type == ERROR_TYPE_WARNING else "error: ") + text
		text += " (%s:%d %s)" % [file.get_file(), line, function]
		for backtrace: ScriptBacktrace in script_backtraces:
			for i: int in range(mini(backtrace.get_frame_count(), 4)):
				text += " <- %s:%d %s" % [backtrace.get_frame_file(i).get_file(), backtrace.get_frame_line(i), backtrace.get_frame_function(i)]
		_mutex.lock()
		_lines.append(text)
		_mutex.unlock()

	func taken() -> PackedStringArray:
		_mutex.lock()
		var out: PackedStringArray = _lines.duplicate()
		_mutex.unlock()
		return out


static func _listen() -> PrintedLog:
	var printed: PrintedLog = PrintedLog.new()
	OS.add_logger(printed)
	return printed


## Says that the steps that follow print an error or a warning that contains this text (once or
## more): the scene then passes with it, and fails if it never comes.
static func expect_printed(part: String) -> void:
	if not _expected.has(part):
		_expected.append(part)


## What the scene printed that no test expected, and what was expected and never printed. Empty
## when all is well. The C# scene calls it too.
static func printed_problems() -> PackedStringArray:
	var problems: PackedStringArray = []
	var seen: Dictionary = {}
	for line: String in _printed.taken():
		var known: bool = false
		for part: String in _expected:
			if line.contains(part):
				known = true
				seen[part] = true
		if not known and not problems.has("printed: " + line):
			problems.append("printed: " + line)
	for part: String in _expected:
		if not seen.has(part):
			problems.append("expected to be printed, never was: " + part)
	return problems


static func check(condition: bool, test_name: String) -> void:
	if condition:
		print("PASS: ", test_name)
	else:
		failures += 1
		printerr("FAIL: ", test_name)


## Documents a behavior that is known to be broken in the addon. It never counts as a failure,
## and prints a notice once it starts passing so it can be promoted to a normal check().
static func known_issue(condition: bool, test_name: String) -> void:
	if condition:
		print("FIXED (promote to check): ", test_name)
	else:
		print("KNOWN ISSUE: ", test_name)


## Prints a summary. Pass the scene tree to quit with a non-zero exit code on failure (useful for --headless runs).
static func finish(suite: String, tree: SceneTree = null) -> void:
	for problem: String in printed_problems():
		check(false, problem)
	print("== %s: %s ==" % [suite, "OK" if failures == 0 else "%d FAILED" % failures])
	free_orphan_nodes()
	# C# test classes that extend GodotObject register themselves (CSharp/TestObjects.cs); a GDScript scene
	# that loaded them frees them too
	var freer: Script = load("res://CSharp/TestObjectsFreer.cs")
	if freer != null and freer.can_instantiate():
		freer.new().call("FreeAll")
	if tree:
		tree.quit(1 if failures > 0 else 0)


## Several test models extend Node, and a Node is not freed by itself. Frees the ones the tests created and left
## outside the scene tree, so Godot does not report them as leaked when the scene quits.
static func free_orphan_nodes() -> void:
	for id: int in Node.get_orphan_node_ids():
		var node: Object = instance_from_id(id)
		if is_instance_valid(node):
			node.free()


## True for a plain Object: what loading returns when the JSON names no usable class. A plain Object is not freed
## by itself, so it is freed here.
static func is_plain_object(object: Object) -> bool:
	var plain: bool = object != null and object.get_class() == "Object" and object.get_script() == null
	if plain:
		object.free()
	return plain


## Frees an object that is not reference counted (a class that extends Object, or GodotObject in C#), with the
## objects of that kind its variables hold.
static func free_object(object: Object) -> void:
	if object == null or object is RefCounted or not is_instance_valid(object):
		return
	for property: Dictionary in object.get_property_list():
		if property.usage & PROPERTY_USAGE_SCRIPT_VARIABLE and property.type == TYPE_OBJECT:
			var member: Variant = object.get(property.name)
			if member is Object and is_instance_valid(member):
				free_object(member)
	object.free()
