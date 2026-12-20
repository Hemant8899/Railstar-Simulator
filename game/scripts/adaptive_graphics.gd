extends Node

# Adaptive graphics for mid-range Android devices.
# Keeps gameplay intact and scales rendering cost instead of deleting scene content.

const PROFILE_HIGH := {
	"scale": 1.0,
	"shadows": true,
	"label": "HIGH"
}
const PROFILE_MEDIUM := {
	"scale": 0.85,
	"shadows": false,
	"label": "MEDIUM"
}
const PROFILE_ECO := {
	"scale": 0.70,
	"shadows": false,
	"label": "ECO"
}

var _sample_elapsed := 0.0
var _profile_name := "MEDIUM"
var _directional_lights: Array[DirectionalLight3D] = []

func _ready() -> void:
	# Medium is a safer starting point for 6 GB Android phones.
	call_deferred("_initialize_graphics")

func _initialize_graphics() -> void:
	await get_tree().process_frame
	var scene := get_tree().current_scene
	if scene != null:
		for node in scene.find_children("*", "DirectionalLight3D", true, false):
			var light := node as DirectionalLight3D
			if light != null:
				_directional_lights.append(light)
	_apply_profile(PROFILE_MEDIUM)

func _process(delta: float) -> void:
	_sample_elapsed += delta
	if _sample_elapsed < 3.0:
		return
	_sample_elapsed = 0.0

	var fps := Engine.get_frames_per_second()
	# Hysteresis avoids rapid profile switching.
	if fps < 23 and _profile_name != "ECO":
		_apply_profile(PROFILE_ECO)
	elif fps < 28 and _profile_name == "HIGH":
		_apply_profile(PROFILE_MEDIUM)
	elif fps > 38 and _profile_name == "ECO":
		_apply_profile(PROFILE_MEDIUM)
	elif fps > 45 and _profile_name == "MEDIUM":
		_apply_profile(PROFILE_HIGH)

func _apply_profile(profile: Dictionary) -> void:
	var viewport := get_viewport()
	if viewport != null:
		viewport.scaling_3d_scale = float(profile["scale"])
		viewport.msaa_3d = Viewport.MSAA_DISABLED

	var enable_shadows := bool(profile["shadows"])
	for light in _directional_lights:
		if is_instance_valid(light):
			light.shadow_enabled = enable_shadows

	_profile_name = str(profile["label"])
	print("Railstar graphics profile: ", _profile_name)
