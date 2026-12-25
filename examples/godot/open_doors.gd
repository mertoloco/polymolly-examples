# open_doors.gd — opens a Poly Molly model's doors over one second, then closes them again (Godot 4).
# `model` is an instance of the package's .tscn (its root carries polymolly_parts.gd).
extends Node

@export var model: Node3D
@export var parts: PackedStringArray = ["door_driver", "door_passenger"]
var t := 0.0

func _process(delta: float) -> void:
	t += delta
	var amount := 0.5 - 0.5 * cos(t * PI)   # 0 → 1 → 0, smooth
	for part in parts:
		model.set_open(part, amount)
