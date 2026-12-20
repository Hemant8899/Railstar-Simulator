extends Node

# Adaptive mobile graphics for Railstar Simulator.
# Starts with the better visual profile, then reduces shadow cost if frame rate drops.
var _sample_elapsed := 0.0
var _profile := "HIGH"
var _directional_lights: Array[DirectionalLight3D] = []

func _ready() -> void:
	call_deferred("_find_scene_lights")

func _find_scene_lights() -> void:
	await get_tree().process_frame
	var scene := get_tree().current_scene
	if scene == null:
		return
	for node in scene.find_children("*", "DirectionalLight3D", true, false):
		var light := node as DirectionalLight3D
		if light != null:
			_directional_lights.append(light)
	_apply_profile(true)

func _process(delta: float) -> void:
	_sample_elapsed += delta
	if _sample_elapsed < 3.0:
		return
	_sample_elapsed = 0.0
	var fps := Engine.get_frames_per_second()
	# Hysteresis prevents rapid toggling around the target frame rate.
	if fps < 27 and _profile != "ECO":
		_profile = "ECO"
		_apply_profile(false)
	elif fps > 42 and _profile != "HIGH":
		_profile = "HIGH"
		_apply_profile(true)

func _apply_profile(enable_shadows: bool) -> void:
	for light in _directional_lights:
		if is_instance_valid(light):
			light.shadow_enabled = enable_shadows
