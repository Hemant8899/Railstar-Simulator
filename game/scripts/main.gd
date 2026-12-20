extends Node3D

# Railstar Simulator — Indian Railways visual upgrade.
# Native Godot 3D scene; no WebView and no external runtime assets.

var train: Node3D
var outside_camera: Camera3D
var cabin_camera: Camera3D
var speed := 0.0
var throttle_held := false
var brake_held := false
var max_speed := 55.0
var speed_label: Label
var info_label: Label
var cabin_view := false
var throttle_notch := 0
var brake_level := 0

const ACCELERATION := 2.0
const BRAKING := 5.8
const ROLLING_DRAG := 0.10
const COACH_LENGTH := 10.0

func _ready() -> void:
	# Start with a valid camera and visible boot HUD. If later scene generation
	# fails on a mobile device, the app should not remain a plain blue screen.
	_build_boot_camera()
	_build_hud()
	_build_world()
	_build_train()
	_build_cameras()
	var detail_builder = preload("res://scripts/railstar_detail_builder.gd").new()
	detail_builder.name = "WAP7_Mechanical_Detail_Pass"
	train.add_child(detail_builder)
	_build_realism()
	_build_cabin_details()

func _process(delta: float) -> void:
	if throttle_held:
		speed = minf(speed + ACCELERATION * delta, max_speed)
	elif brake_held:
		speed = maxf(speed - BRAKING * delta, 0.0)
	else:
		speed = maxf(speed - ROLLING_DRAG * delta, 0.0)
	if train:
		train.position.z -= speed * delta
	if speed_label:
		speed_label.text = "%03d km/h" % int(speed * 3.6)
	if info_label:
		info_label.text = "WAP-7  •  NOTCH %d  •  BRAKE %d" % [throttle_notch, brake_level]
	if outside_camera and train and not cabin_view:
		outside_camera.global_position = train.global_position + Vector3(0, 7.0, 17.0)
		outside_camera.look_at(train.global_position + Vector3(0, 1.6, -7), Vector3.UP)

func _material(color: Color, metallic := 0.0, roughness := 0.68) -> StandardMaterial3D:
	var m := StandardMaterial3D.new()
	m.albedo_color = color
	m.metallic = metallic
	m.roughness = roughness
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

func _cylinder(parent: Node3D, radius: float, height: float, pos: Vector3, mat: Material, radial := 24) -> MeshInstance3D:
	var node := MeshInstance3D.new()
	var mesh := CylinderMesh.new()
	mesh.top_radius = radius
	mesh.bottom_radius = radius
	mesh.height = height
	mesh.radial_segments = radial
	node.mesh = mesh
	node.position = pos
	node.rotation.z = PI / 2.0
	node.material_override = mat
	parent.add_child(node)
	return node

func _sphere(parent: Node3D, radius: float, pos: Vector3, mat: Material) -> void:
	var node := MeshInstance3D.new()
	var mesh := SphereMesh.new()
	mesh.radius = radius
	mesh.height = radius * 2.0
	node.mesh = mesh
	node.position = pos
	node.material_override = mat
	parent.add_child(node)

func _build_world() -> void:
	var env := WorldEnvironment.new()
	var world := Environment.new()
	world.background_mode = Environment.BG_SKY
	world.sky = Sky.new()
	world.sky.sky_material = ProceduralSkyMaterial.new()
	world.ambient_light_source = Environment.AMBIENT_SOURCE_SKY
	world.ambient_light_energy = 0.65
	world.tonemap_mode = Environment.TONE_MAPPER_FILMIC
	env.environment = world
	add_child(env)

	var sun := DirectionalLight3D.new()
	sun.rotation_degrees = Vector3(-42, -28, 0)
	sun.light_energy = 1.35
	sun.shadow_enabled = true
	add_child(sun)

	var ground := _material(Color(0.24, 0.31, 0.20))
	_box(self, Vector3(180, 0.35, 1200), Vector3(0, -0.72, 0), ground)
	var ballast := _material(Color(0.34, 0.32, 0.29))
	_box(self, Vector3(5.2, 0.22, 1200), Vector3(0, -0.39, 0), ballast)
	var sleeper_mat := _material(Color(0.22, 0.20, 0.17))
	var rail_mat := _material(Color(0.54, 0.57, 0.59), 0.82, 0.28)
	var sleeper_positions: Array[Vector3] = []
	for i in range(241):
		var z: float = 590.0 - float(i) * 5.0
		sleeper_positions.append(Vector3(0, -0.20, z))
	_add_box_multimesh(self, Vector3(3.2, 0.18, 0.34), sleeper_positions, sleeper_mat)
	_box(self, Vector3(0.15, 0.18, 1200), Vector3(-0.72, -0.10, 0), rail_mat)
	_box(self, Vector3(0.15, 0.18, 1200), Vector3(0.72, -0.10, 0), rail_mat)

	var mast_mat := _material(Color(0.30, 0.33, 0.35), 0.7, 0.35)
	var wire_mat := _material(Color(0.08, 0.09, 0.10), 0.5, 0.3)
	for i in range(43):
		var z: float = 560.0 - float(i) * 27.0
		_box(self, Vector3(0.14, 8.0, 0.14), Vector3(-3.4, 3.45, z), mast_mat)
		_box(self, Vector3(0.14, 8.0, 0.14), Vector3(3.4, 3.45, z), mast_mat)
		_box(self, Vector3(7.0, 0.12, 0.12), Vector3(0, 7.35, z), mast_mat)
		_box(self, Vector3(0.08, 0.08, 27.0), Vector3(0, 7.12, z - 13.5), wire_mat)
	_box(self, Vector3(0.045, 0.045, 1200), Vector3(0, 7.12, 0), wire_mat)

	# Rural Indian railway surroundings: trees, huts and distant terrain.
	var tree_green := _material(Color(0.13, 0.28, 0.12))
	var trunk_mat := _material(Color(0.27, 0.16, 0.09))
	var hut_wall := _material(Color(0.70, 0.53, 0.34))
	var hut_roof := _material(Color(0.35, 0.19, 0.12))
	for i in range(34):
		var z: float = 520.0 - float(i) * 31.0
		for side in [-1.0, 1.0]:
			var x: float = side * (10.0 + float((i * 7) % 9))
			_box(self, Vector3(0.42, 2.8, 0.42), Vector3(x, 0.65, z), trunk_mat)
			var crown := _sphere_node(tree_green)
			crown.position = Vector3(x, 2.45, z)
			add_child(crown)
			if i % 6 == 0:
				_box(self, Vector3(4.0, 2.0, 3.0), Vector3(side * 23.0, 0.65, z - 7.0), hut_wall)
				_box(self, Vector3(4.4, 0.35, 3.4), Vector3(side * 23.0, 1.82, z - 7.0), hut_roof)

	# Signal gantry and a red/green colour-light signal.
	_box(self, Vector3(0.18, 7.0, 0.18), Vector3(-5.0, 3.0, -105), mast_mat)
	_box(self, Vector3(3.0, 0.16, 0.16), Vector3(-3.5, 6.2, -105), mast_mat)
	_box(self, Vector3(0.85, 2.1, 0.5), Vector3(-5.0, 4.5, -105), _material(Color(0.08, 0.09, 0.10)))
	_sphere(self, 0.20, Vector3(-5.0, 5.1, -104.7), _material(Color(0.75, 0.04, 0.02), 0.1, 0.2))
	_sphere(self, 0.20, Vector3(-5.0, 4.45, -104.7), _material(Color(0.05, 0.55, 0.12), 0.1, 0.2))

func _add_box_multimesh(parent: Node3D, box_size: Vector3, positions: Array[Vector3], mat: Material) -> void:
	if positions.is_empty():
		return
	var mesh := BoxMesh.new()
	mesh.size = box_size
	var instances := MultiMesh.new()
	instances.transform_format = MultiMesh.TRANSFORM_3D
	instances.mesh = mesh
	instances.instance_count = positions.size()
	for i in range(positions.size()):
		instances.set_instance_transform(i, Transform3D(Basis.IDENTITY, positions[i]))
	var node := MultiMeshInstance3D.new()
	node.multimesh = instances
	node.material_override = mat
	parent.add_child(node)

func _sphere_node(mat: Material) -> MeshInstance3D:
	var node := MeshInstance3D.new()
	var mesh := SphereMesh.new()
	mesh.radius = 1.65
	mesh.height = 3.3
	node.mesh = mesh
	node.material_override = mat
	return node

func _build_train() -> void:
	train = Node3D.new()
	train.name = "WAP7_Locomotive"
	add_child(train)
	var blue := _material(Color(0.025, 0.12, 0.36))
	var light_blue := _material(Color(0.07, 0.27, 0.58))
	var cream := _material(Color(0.91, 0.87, 0.70))
	var glass := _material(Color(0.025, 0.09, 0.14), 0.25, 0.18)
	var black := _material(Color(0.035, 0.04, 0.045), 0.15)
	var steel := _material(Color(0.43, 0.46, 0.48), 0.78, 0.27)
	var red := _material(Color(0.70, 0.035, 0.025))
	var yellow := _material(Color(0.95, 0.70, 0.08))

	# WAP-7 body, cab nose, roof and lower pilot.
	_box(train, Vector3(2.72, 2.72, 7.8), Vector3(0, 1.82, 0), blue)
	_box(train, Vector3(2.76, 0.40, 7.75), Vector3(0, 0.58, 0), cream)
	_box(train, Vector3(2.78, 0.13, 7.85), Vector3(0, 3.22, 0), red)
	_box(train, Vector3(2.52, 1.12, 1.05), Vector3(0, 2.57, -2.85), light_blue)
	_box(train, Vector3(2.24, 0.70, 0.10), Vector3(0, 2.63, -3.40), glass)
	_box(train, Vector3(0.07, 0.74, 0.08), Vector3(0, 2.63, -3.46), cream)
	_box(train, Vector3(2.35, 0.14, 0.16), Vector3(0, 1.62, -3.94), cream)
	_box(train, Vector3(2.30, 0.30, 0.22), Vector3(0, 0.88, -3.96), black)
	_box(train, Vector3(2.0, 0.12, 0.28), Vector3(0, 0.45, -4.0), steel)
	for x in [-0.88, 0.88]:
		_box(train, Vector3(0.34, 0.28, 0.08), Vector3(x, 1.15, -4.02), yellow)
		_sphere(train, 0.13, Vector3(x, 1.15, -4.08), _material(Color(1.0, 0.88, 0.55), 0.1, 0.15))
		_box(train, Vector3(0.12, 0.55, 0.18), Vector3(x * 1.5, 0.75, -3.9), steel)

	# Side windows, ventilation grilles, doors, handrails and lettering panels.
	for side in [-1.0, 1.0]:
		_box(train, Vector3(0.08, 0.66, 1.28), Vector3(side * 1.39, 2.58, -2.0), glass)
		_box(train, Vector3(0.07, 0.75, 1.05), Vector3(side * 1.39, 2.5, 0.0), light_blue)
		for z in [-1.25, -0.95, -0.65, -0.35, 0.35, 0.65, 0.95, 1.25]:
			_box(train, Vector3(0.06, 0.035, 0.12), Vector3(side * 1.4, 1.65, z), steel)
		_box(train, Vector3(0.07, 1.15, 0.82), Vector3(side * 1.4, 2.45, 2.65), blue)
		_box(train, Vector3(0.08, 0.07, 0.8), Vector3(side * 1.45, 2.95, 2.65), yellow)
		for z in [-2.5, 0.0, 2.5]:
			_box(train, Vector3(0.15, 0.22, 0.72), Vector3(side * 1.22, 0.72, z), black)
			_cylinder(train, 0.57, 0.22, Vector3(side * 1.12, 0.68, z), black)
			_cylinder(train, 0.27, 0.24, Vector3(side * 1.14, 0.68, z), steel)
			_cylinder(train, 0.10, 0.25, Vector3(side * 1.15, 0.68, z), black)
		_box(train, Vector3(0.10, 0.12, 0.8), Vector3(side * 1.42, 1.10, -3.0), steel)

	# Roof equipment and pantograph.
	_box(train, Vector3(0.75, 0.18, 2.4), Vector3(0, 3.34, 0.7), black)
	_box(train, Vector3(0.10, 0.75, 0.10), Vector3(-0.42, 3.78, 0.0), steel)
	_box(train, Vector3(0.10, 0.75, 0.10), Vector3(0.42, 3.78, 0.0), steel)
	_box(train, Vector3(1.0, 0.10, 0.10), Vector3(0, 4.15, 0.0), steel)
	_box(train, Vector3(0.8, 0.10, 0.8), Vector3(0, 3.40, -2.0), black)

	# Six-wheel bogies with axle details.
	for bogie_z in [-2.55, 2.55]:
		_box(train, Vector3(2.45, 0.22, 1.55), Vector3(0, 0.43, bogie_z), black)
		for wheel_z in [bogie_z - 0.55, bogie_z, bogie_z + 0.55]:
			for side in [-1.0, 1.0]:
				_cylinder(train, 0.59, 0.24, Vector3(side * 1.18, 0.65, wheel_z), black, 32)
				_cylinder(train, 0.29, 0.26, Vector3(side * 1.20, 0.65, wheel_z), steel, 32)
				_cylinder(train, 0.10, 0.28, Vector3(side * 1.22, 0.65, wheel_z), black, 24)

	# Nine blue/cream passenger coaches, each with windows, doors and bogies.
	for coach_index in range(9):
		var coach := Node3D.new()
		coach.name = "PassengerCoach_%02d" % (coach_index + 1)
		coach.position.z = 7.2 + float(coach_index) * COACH_LENGTH
		train.add_child(coach)
		_box(coach, Vector3(2.82, 2.88, 9.25), Vector3(0, 1.85, 0), cream)
		_box(coach, Vector3(2.85, 0.58, 9.30), Vector3(0, 0.60, 0), blue)
		_box(coach, Vector3(2.86, 0.13, 9.32), Vector3(0, 3.30, 0), red)
		for z in [-3.65, -2.45, -1.25, 1.25, 2.45, 3.65]:
			for side in [-1.0, 1.0]:
				_box(coach, Vector3(0.07, 0.72, 0.78), Vector3(side * 1.44, 2.22, z), glass)
				_box(coach, Vector3(0.08, 0.05, 0.86), Vector3(side * 1.45, 2.61, z), steel)
		for side in [-1.0, 1.0]:
			_box(coach, Vector3(0.08, 1.9, 0.92), Vector3(side * 1.44, 1.85, 0), blue)
			_box(coach, Vector3(0.10, 0.08, 0.70), Vector3(side * 1.50, 2.75, 0), yellow)
			for z in [-3.1, 3.1]:
				_box(coach, Vector3(0.14, 0.24, 0.78), Vector3(side * 1.25, 0.58, z), black)
				_cylinder(coach, 0.48, 0.20, Vector3(side * 1.18, 0.56, z), black, 28)
				_cylinder(coach, 0.22, 0.22, Vector3(side * 1.20, 0.56, z), steel, 28)
		_box(coach, Vector3(0.8, 0.10, 0.22), Vector3(0, 0.35, -4.68), steel)

func _build_realism() -> void:
	# Add station platform scenery on the right side of the line.
	var platform_mat := _material(Color(0.53, 0.52, 0.47))
	var edge_mat := _material(Color(0.90, 0.78, 0.20))
	_box(self, Vector3(5.0, 0.45, 85.0), Vector3(7.2, -0.20, -185.0), platform_mat)
	_box(self, Vector3(0.18, 0.10, 85.0), Vector3(4.72, 0.08, -185.0), edge_mat)
	for i in range(5):
		var z: float = -150.0 - float(i) * 16.0
		_box(self, Vector3(0.16, 3.0, 0.16), Vector3(7.5, 1.6, z), _material(Color(0.25, 0.27, 0.28)))
		_box(self, Vector3(7.0, 0.12, 3.0), Vector3(7.5, 3.1, z), _material(Color(0.12, 0.20, 0.30)))
		_box(self, Vector3(6.8, 0.10, 0.10), Vector3(7.5, 2.8, z), _material(Color(0.75, 0.75, 0.72)))
	# Station nameboard.
	_box(self, Vector3(5.8, 1.35, 0.18), Vector3(8.0, 4.0, -218.0), _material(Color(0.03, 0.30, 0.16)))
	_box(self, Vector3(5.55, 0.08, 0.20), Vector3(8.0, 3.40, -217.85), _material(Color(0.95, 0.85, 0.18)))
	# Cabin dashboard and driving desk.
	var dash := _material(Color(0.10, 0.13, 0.15), 0.25)
	_box(train, Vector3(2.45, 0.18, 0.75), Vector3(0, 1.58, -1.65), dash)
	_box(train, Vector3(0.85, 0.32, 0.30), Vector3(0, 1.78, -1.72), _material(Color(0.025, 0.035, 0.04)))
	for x in [-0.72, -0.35, 0.35, 0.72]:
		_cylinder(train, 0.11, 0.10, Vector3(x, 1.74, -1.7), _material(Color(0.72, 0.72, 0.68)), 20)


func _build_cabin_details() -> void:
	# Driver's workspace: desk, control levers, gauges, seat and window framing.
	var dark := _material(Color(0.055, 0.075, 0.085), 0.18, 0.48)
	var rubber := _material(Color(0.018, 0.022, 0.025), 0.05, 0.82)
	var instrument := _material(Color(0.72, 0.76, 0.72), 0.1, 0.35)
	var red_lamp := _material(Color(0.72, 0.035, 0.02), 0.1, 0.2)
	var green_lamp := _material(Color(0.04, 0.62, 0.12), 0.1, 0.2)
	# Desk is placed behind the front windscreen, facing the driver.
	_box(train, Vector3(2.45, 0.16, 0.72), Vector3(0, 1.52, -2.45), dark)
	_box(train, Vector3(1.55, 0.52, 0.12), Vector3(0, 1.88, -2.72), rubber)
	for x in [-0.55, -0.18, 0.18, 0.55]:
		_cylinder(train, 0.13, 0.08, Vector3(x, 1.82, -2.60), instrument, 24)
		_sphere(train, 0.035, Vector3(x, 1.88, -2.60), green_lamp if x < 0.0 else red_lamp)
	# Power/brake handles and a driver's seat.
	_box(train, Vector3(0.12, 0.42, 0.12), Vector3(-0.82, 1.76, -2.22), dark)
	_box(train, Vector3(0.42, 0.12, 0.42), Vector3(-0.82, 1.99, -2.22), rubber)
	_box(train, Vector3(0.65, 0.14, 0.62), Vector3(0.0, 1.02, 0.25), dark)
	_box(train, Vector3(0.65, 0.85, 0.16), Vector3(0.0, 1.45, 0.53), dark)
	_box(train, Vector3(0.10, 0.78, 0.10), Vector3(-0.28, 1.38, 0.20), rubber)
	_box(train, Vector3(0.10, 0.78, 0.10), Vector3(0.28, 1.38, 0.20), rubber)
	# Front windscreen wiper arms and rear-view mirrors.
	for x in [-0.82, 0.82]:
		_box(train, Vector3(0.045, 0.62, 0.045), Vector3(x, 2.18, -3.49), rubber)
		_box(train, Vector3(0.48, 0.045, 0.045), Vector3(x * 0.72, 1.92, -3.49), rubber)
		_box(train, Vector3(0.10, 0.48, 0.10), Vector3(x * 1.55, 2.48, -2.25), dark)
		_box(train, Vector3(0.32, 0.42, 0.08), Vector3(x * 1.62, 2.72, -2.25), instrument)
	# Working headlight glow at the locomotive's leading end.
	var headlight := SpotLight3D.new()
	headlight.name = "WAP7_Headlight"
	headlight.position = Vector3(0, 1.45, -4.12)
	headlight.rotation.x = -0.08
	headlight.light_color = Color(1.0, 0.91, 0.72)
	headlight.light_energy = 2.2
	headlight.spot_range = 48.0
	headlight.spot_angle = 28.0
	headlight.shadow_enabled = false
	train.add_child(headlight)
	# Small red tail marker on the rear end of the locomotive.
	_sphere(train, 0.10, Vector3(-0.78, 1.1, 3.96), red_lamp)
	_sphere(train, 0.10, Vector3(0.78, 1.1, 3.96), red_lamp)

func _build_boot_camera() -> void:
	outside_camera = Camera3D.new()
	outside_camera.name = "BootCamera"
	outside_camera.current = true
	outside_camera.fov = 68
	add_child(outside_camera)
	outside_camera.position = Vector3(0, 7, 17)
	outside_camera.look_at(Vector3(0, 1.6, -7), Vector3.UP)

func _build_cameras() -> void:
	if outside_camera:
		outside_camera.name = "OutsideCamera"
		outside_camera.current = true
		outside_camera.fov = 68
	else:
		outside_camera = Camera3D.new()
		outside_camera.name = "OutsideCamera"
		outside_camera.current = true
		outside_camera.fov = 68
		add_child(outside_camera)
	outside_camera.global_position = Vector3(0, 7, 17)
	outside_camera.look_at(Vector3(0, 1.6, -7), Vector3.UP)
	cabin_camera = Camera3D.new()
	cabin_camera.name = "CabinCamera"
	cabin_camera.fov = 78
	train.add_child(cabin_camera)
	cabin_camera.position = Vector3(0, 2.48, -1.35)
	cabin_camera.rotation.y = 0.0

func _build_hud() -> void:
	var layer := CanvasLayer.new()
	add_child(layer)
	var panel := PanelContainer.new()
	panel.position = Vector2(18, 18)
	panel.add_theme_stylebox_override("panel", _panel_style())
	layer.add_child(panel)
	var vertical := VBoxContainer.new()
	vertical.add_theme_constant_override("separation", 2)
	panel.add_child(vertical)
	var title := Label.new()
	title.text = "RAILSTAR  |  INDIAN RAILWAYS"
	title.add_theme_font_size_override("font_size", 14)
	title.add_theme_color_override("font_color", Color(0.85, 0.88, 0.92))
	vertical.add_child(title)
	speed_label = Label.new()
	speed_label.text = "000 km/h"
	speed_label.add_theme_font_size_override("font_size", 32)
	speed_label.add_theme_color_override("font_color", Color.WHITE)
	vertical.add_child(speed_label)
	info_label = Label.new()
	info_label.text = "WAP-7  •  NOTCH 0  •  BRAKE 0"
	info_label.add_theme_font_size_override("font_size", 13)
	info_label.add_theme_color_override("font_color", Color(0.75, 0.83, 0.88))
	vertical.add_child(info_label)

	var controls := HBoxContainer.new()
	controls.set_anchors_preset(Control.PRESET_BOTTOM_WIDE)
	controls.offset_left = 14
	controls.offset_right = -14
	controls.offset_top = -88
	controls.offset_bottom = -12
	controls.add_theme_constant_override("separation", 10)
	layer.add_child(controls)
	var throttle := _make_button("POWER +", Color(0.06, 0.34, 0.18))
	controls.add_child(throttle)
	throttle.button_down.connect(func(): throttle_held = true; brake_held = false; throttle_notch = mini(throttle_notch + 1, 8); brake_level = 0)
	throttle.button_up.connect(func(): throttle_held = false)
	var brake := _make_button("BRAKE", Color(0.55, 0.10, 0.07))
	controls.add_child(brake)
	brake.button_down.connect(func(): brake_held = true; throttle_held = false; brake_level = mini(brake_level + 1, 8); throttle_notch = 0)
	brake.button_up.connect(func(): brake_held = false)
	var camera := _make_button("VIEW", Color(0.10, 0.22, 0.45))
	controls.add_child(camera)
	camera.pressed.connect(_toggle_camera)
	var reset := _make_button("RESET", Color(0.25, 0.27, 0.29))
	controls.add_child(reset)
	reset.pressed.connect(_reset_train)

func _make_button(caption: String, color: Color) -> Button:
	var button := Button.new()
	button.text = caption
	button.custom_minimum_size = Vector2(0, 62)
	button.size_flags_horizontal = Control.SIZE_EXPAND_FILL
	button.add_theme_font_size_override("font_size", 17)
	var normal := StyleBoxFlat.new()
	normal.bg_color = color
	normal.corner_radius_top_left = 8
	normal.corner_radius_top_right = 8
	normal.corner_radius_bottom_left = 8
	normal.corner_radius_bottom_right = 8
	normal.content_margin_left = 8
	normal.content_margin_right = 8
	button.add_theme_stylebox_override("normal", normal)
	var pressed := normal.duplicate()
	pressed.bg_color = color.darkened(0.25)
	button.add_theme_stylebox_override("pressed", pressed)
	return button

func _panel_style() -> StyleBoxFlat:
	var style := StyleBoxFlat.new()
	style.bg_color = Color(0.025, 0.045, 0.065, 0.88)
	style.corner_radius_top_left = 8
	style.corner_radius_top_right = 8
	style.corner_radius_bottom_left = 8
	style.corner_radius_bottom_right = 8
	style.content_margin_left = 14
	style.content_margin_right = 14
	style.content_margin_top = 9
	style.content_margin_bottom = 9
	return style

func _toggle_camera() -> void:
	cabin_view = not cabin_view
	outside_camera.current = not cabin_view
	cabin_camera.current = cabin_view

func _reset_train() -> void:
	speed = 0.0
	throttle_held = false
	brake_held = false
	throttle_notch = 0
	brake_level = 0
	train.position = Vector3.ZERO
