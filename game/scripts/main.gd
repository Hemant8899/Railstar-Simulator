extends Node3D

# First native prototype: simple low-poly locomotive, track and touch controls.
# All geometry is generated locally; no web page, WebView or network assets.

var train: Node3D
var outside_camera: Camera3D
var cabin_camera: Camera3D
var speed := 0.0
var throttle_held := false
var brake_held := false
var max_speed := 32.0
var speed_label: Label
var cabin_view := false
var demo_mode := false
var demo_elapsed := 0.0
var demo_camera_switched := false

const ACCELERATION := 5.5
const BRAKING := 13.0
const ROLLING_DRAG := 0.65

func _ready() -> void:
	_build_world()
	_build_train()
	_build_cameras()
	_build_hud()
	demo_mode = OS.get_cmdline_user_args().has("--demo")

func _process(delta: float) -> void:
	if demo_mode:
		demo_elapsed += delta
		throttle_held = demo_elapsed > 1.0 and demo_elapsed < 8.0
		brake_held = demo_elapsed >= 8.0 and demo_elapsed < 9.5
		if demo_elapsed > 5.0 and not demo_camera_switched:
			_toggle_camera()
			demo_camera_switched = true
		elif demo_elapsed > 8.0 and demo_camera_switched:
			_toggle_camera()
			demo_camera_switched = false
	if throttle_held:
		speed = minf(speed + ACCELERATION * delta, max_speed)
	elif brake_held:
		speed = maxf(speed - BRAKING * delta, 0.0)
	else:
		speed = maxf(speed - ROLLING_DRAG * delta, 0.0)

	train.position.z -= speed * delta
	if speed_label:
		speed_label.text = "SPEED  %03d km/h" % int(speed * 3.6)
	if outside_camera and not cabin_view:
		outside_camera.global_position = train.global_position + Vector3(0, 6.5, 15)
		outside_camera.look_at(train.global_position + Vector3(0, 1.5, -5), Vector3.UP)

func _material(color: Color, metallic := 0.0) -> StandardMaterial3D:
	var m := StandardMaterial3D.new()
	m.albedo_color = color
	m.metallic = metallic
	m.roughness = 0.72
	return m

func _box(parent: Node3D, size: Vector3, pos: Vector3, mat: Material) -> MeshInstance3D:
	var node := MeshInstance3D.new()
	var mesh := BoxMesh.new()
	mesh.size = size
	node.mesh = mesh
	node.position = pos
	node.material_override = mat
	parent.add_child(node)
	return node

func _cylinder(parent: Node3D, radius: float, height: float, pos: Vector3, mat: Material) -> void:
	var node := MeshInstance3D.new()
	var mesh := CylinderMesh.new()
	mesh.top_radius = radius
	mesh.bottom_radius = radius
	mesh.height = height
	mesh.radial_segments = 16
	node.mesh = mesh
	node.position = pos
	node.rotation.z = PI / 2.0
	node.material_override = mat
	parent.add_child(node)

func _build_world() -> void:
	var sun := DirectionalLight3D.new()
	sun.rotation_degrees = Vector3(-48, -28, 0)
	sun.light_energy = 1.25
	add_child(sun)

	var ground := _material(Color(0.20, 0.39, 0.19))
	_box(self, Vector3(90, 0.25, 900), Vector3(0, -0.55, 0), ground)

	var sleeper_mat := _material(Color(0.28, 0.22, 0.16))
	var rail_mat := _material(Color(0.48, 0.52, 0.56), 0.7)
	for i in range(181):
		var z := 440.0 - float(i) * 5.0
		_box(self, Vector3(3.5, 0.22, 0.42), Vector3(0, -0.28, z), sleeper_mat)
	_box(self, Vector3(0.16, 0.18, 900), Vector3(-0.72, -0.12, 0), rail_mat)
	_box(self, Vector3(0.16, 0.18, 900), Vector3(0.72, -0.12, 0), rail_mat)

	var mast_mat := _material(Color(0.34, 0.36, 0.38), 0.45)
	var wire_mat := _material(Color(0.12, 0.12, 0.13), 0.35)
	for i in range(31):
		var z := 420.0 - float(i) * 28.0
		_box(self, Vector3(0.16, 8.0, 0.16), Vector3(-3.4, 3.45, z), mast_mat)
		_box(self, Vector3(6.8, 0.13, 0.13), Vector3(0, 7.35, z), mast_mat)
	_box(self, Vector3(0.055, 0.055, 900), Vector3(0, 7.15, 0), wire_mat)

func _build_train() -> void:
	train = Node3D.new()
	train.name = "WAP7_Locomotive"
	add_child(train)

	var blue := _material(Color(0.035, 0.16, 0.48))
	var light_blue := _material(Color(0.08, 0.34, 0.72))
	var cream := _material(Color(0.88, 0.86, 0.72))
	var glass := _material(Color(0.035, 0.10, 0.15), 0.25)
	var black := _material(Color(0.055, 0.06, 0.07))
	var steel := _material(Color(0.35, 0.37, 0.40), 0.65)
	var red := _material(Color(0.72, 0.045, 0.035))

	_box(train, Vector3(2.65, 2.7, 7.4), Vector3(0, 1.85, 0), blue)
	_box(train, Vector3(2.68, 0.48, 7.35), Vector3(0, 0.62, 0), cream)
	_box(train, Vector3(2.72, 0.16, 7.4), Vector3(0, 3.22, 0), red)
	_box(train, Vector3(2.42, 1.05, 1.0), Vector3(0, 2.55, -2.25), light_blue)
	_box(train, Vector3(2.15, 0.72, 0.12), Vector3(0, 2.62, -2.79), glass)
	_box(train, Vector3(0.08, 0.82, 0.08), Vector3(0, 2.63, -2.86), cream)
	_box(train, Vector3(2.35, 0.13, 0.12), Vector3(0, 1.65, -3.76), cream)
	_box(train, Vector3(2.25, 0.2, 0.12), Vector3(0, 0.95, -3.76), black)

	for side in [-1.0, 1.0]:
		_box(train, Vector3(0.08, 0.62, 1.2), Vector3(side * 1.34, 2.55, 0.5), glass)
		for z in [-2.2, 0.0, 2.2]:
			_cylinder(train, 0.62, 0.22, Vector3(side * 1.15, 0.68, z), black)
			_cylinder(train, 0.22, 0.24, Vector3(side * 1.16, 0.68, z), steel)

	for coach_index in range(2):
		var coach := Node3D.new()
		coach.position.z = 7.0 + float(coach_index) * 10.0
		train.add_child(coach)
		_box(coach, Vector3(2.7, 2.8, 9.0), Vector3(0, 1.85, 0), cream)
		_box(coach, Vector3(2.72, 0.55, 9.05), Vector3(0, 0.62, 0), blue)
		_box(coach, Vector3(2.74, 0.12, 9.05), Vector3(0, 3.27, 0), red)
		for z in [-3.2, -1.6, 0.0, 1.6, 3.2]:
			_box(coach, Vector3(0.08, 0.65, 0.9), Vector3(-1.37, 2.2, z), glass)
			_box(coach, Vector3(0.08, 0.65, 0.9), Vector3(1.37, 2.2, z), glass)
		for side in [-1.0, 1.0]:
			for z in [-3.0, 3.0]:
				_cylinder(coach, 0.48, 0.2, Vector3(side * 1.15, 0.55, z), black)

func _build_cameras() -> void:
	outside_camera = Camera3D.new()
	outside_camera.name = "OutsideCamera"
	outside_camera.current = true
	outside_camera.fov = 72
	add_child(outside_camera)
	outside_camera.global_position = Vector3(0, 6.5, 15)
	outside_camera.look_at(Vector3(0, 1.5, -5), Vector3.UP)

	cabin_camera = Camera3D.new()
	cabin_camera.name = "CabinCamera"
	cabin_camera.fov = 82
	train.add_child(cabin_camera)
	cabin_camera.position = Vector3(0, 2.55, -1.45)

func _build_hud() -> void:
	var layer := CanvasLayer.new()
	add_child(layer)
	var panel := PanelContainer.new()
	panel.position = Vector2(18, 18)
	panel.add_theme_stylebox_override("panel", _panel_style())
	layer.add_child(panel)

	speed_label = Label.new()
	speed_label.text = "SPEED  000 km/h"
	speed_label.add_theme_font_size_override("font_size", 24)
	speed_label.add_theme_color_override("font_color", Color.WHITE)
	panel.add_child(speed_label)

	var controls := HBoxContainer.new()
	controls.set_anchors_preset(Control.PRESET_BOTTOM_WIDE)
	controls.offset_left = 16
	controls.offset_right = -16
	controls.offset_top = -92
	controls.offset_bottom = -16
	controls.add_theme_constant_override("separation", 12)
	layer.add_child(controls)

	var throttle := _make_button("THROTTLE +", Color(0.08, 0.42, 0.18))
	controls.add_child(throttle)
	throttle.button_down.connect(func(): throttle_held = true; brake_held = false)
	throttle.button_up.connect(func(): throttle_held = false)

	var brake := _make_button("BRAKE", Color(0.62, 0.12, 0.08))
	controls.add_child(brake)
	brake.button_down.connect(func(): brake_held = true; throttle_held = false)
	brake.button_up.connect(func(): brake_held = false)

	var camera := _make_button("CAMERA", Color(0.12, 0.25, 0.55))
	controls.add_child(camera)
	camera.pressed.connect(_toggle_camera)

	var reset := _make_button("RESET", Color(0.28, 0.28, 0.30))
	controls.add_child(reset)
	reset.pressed.connect(_reset_train)

func _make_button(caption: String, color: Color) -> Button:
	var button := Button.new()
	button.text = caption
	button.custom_minimum_size = Vector2(0, 66)
	button.size_flags_horizontal = Control.SIZE_EXPAND_FILL
	button.add_theme_font_size_override("font_size", 18)
	var normal := StyleBoxFlat.new()
	normal.bg_color = color
	normal.corner_radius_top_left = 12
	normal.corner_radius_top_right = 12
	normal.corner_radius_bottom_left = 12
	normal.corner_radius_bottom_right = 12
	button.add_theme_stylebox_override("normal", normal)
	var pressed := normal.duplicate()
	pressed.bg_color = color.darkened(0.25)
	button.add_theme_stylebox_override("pressed", pressed)
	return button

func _panel_style() -> StyleBoxFlat:
	var style := StyleBoxFlat.new()
	style.bg_color = Color(0.025, 0.045, 0.075, 0.88)
	style.corner_radius_top_left = 10
	style.corner_radius_top_right = 10
	style.corner_radius_bottom_left = 10
	style.corner_radius_bottom_right = 10
	style.content_margin_left = 14
	style.content_margin_right = 14
	style.content_margin_top = 9
	style.content_margin_bottom = 9
	return style

func _toggle_camera() -> void:
	cabin_view = not cabin_view
	if cabin_view:
		outside_camera.current = false
		cabin_camera.current = true
	else:
		cabin_camera.current = false
		outside_camera.current = true

func _reset_train() -> void:
	speed = 0.0
	throttle_held = false
	brake_held = false
	train.position = Vector3.ZERO
