extends Marker2D

var can_spawn: bool = true
var PLANKTON = preload("res://scenes/plankton/plankton_simple.tscn")
var cooldown: bool = true
@export var timer_offset: int

# Called when the node enters the scene tree for the first time.
func _ready() -> void:
	pass # Replace with function body.

# Called every frame. 'delta' is the elapsed time since the previous frame.
func _process(delta: float) -> void:
	if can_spawn and cooldown:
		spawn()

func spawn():
	cooldown = false
	var plank_ins = PLANKTON.instantiate()
	plank_ins.position = position
	add_child(plank_ins)
	await get_tree().create_timer(10.0 + timer_offset).timeout
	cooldown = true
