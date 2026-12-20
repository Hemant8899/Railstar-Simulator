extends Node3D
## Secondary geometry pass for the WAP-7 locomotive.
## Adds railway-specific mechanical detail over the base proportions without replacing the train.

var steel: StandardMaterial3D
var dark_steel: StandardMaterial3D
var rubber: StandardMaterial3D
var safety_yellow: StandardMaterial3D
var glass: StandardMaterial3D
var blue: StandardMaterial3D
var grille: StandardMaterial3D

func _ready() -> void:
	steel = _mat(Color(0.48, 0.52, 0.55), 0.82, 0.28)
	dark_steel = _mat(Color(0.075, 0.085, 0.095), 0.55, 0.42)
	rubber = _mat(Color(0.018, 0.021, 0.024), 0.05, 0.88)
	safety_yellow = _mat(Color(0.92, 0.66, 0.08), 0.22, 0.38)
	glass = _mat(Color(0.012, 0.035, 0.052), 0.45, 0.12)
	blue = _mat(Color(0.018, 0.085, 0.25), 0.24, 0.42)
	grille = _mat(Color(0.12, 0.14, 0.16), 0.72, 0.36)
	_build_bogie_mechanics()
	_build_side_equipment()
	_build_roof_equipment()
	_build_front_end()
	_build_coach_underframes()

func _mat(color: Color, metal: float, rough: float) -> StandardMaterial3D:
	var m := StandardMaterial3D.new()
	m.albedo_color = color
	m.metallic = metal
	m.roughness = rough
	return m

func _box(parent: Node3D, size: Vector3, pos: Vector3, mat: Material, bevel_hint := false) -> void:
	var n := MeshInstance3D.new()
	var mesh := BoxMesh.new()
	mesh.size = size
	n.mesh = mesh
	n.position = pos
	n.material_override = mat
	parent.add_child(n)

func _cyl(parent: Node3D, radius: float, height: float, pos: Vector3, mat: Material, radial := 24) -> MeshInstance3D:
	var n := MeshInstance3D.new()
	var mesh := CylinderMesh.new()
	mesh.top_radius = radius
	mesh.bottom_radius = radius
	mesh.height = height
	mesh.radial_segments = radial
	n.mesh = mesh
	n.position = pos
	n.rotation.z = PI * 0.5
	n.material_override = mat
	parent.add_child(n)
	return n

func _rod(parent: Node3D, a: Vector3, b: Vector3, radius: float, mat: Material) -> void:
	var n := MeshInstance3D.new()
	var mesh := CylinderMesh.new()
	var length: float = a.distance_to(b)
	mesh.top_radius = radius
	mesh.bottom_radius = radius
	mesh.height = length
	mesh.radial_segments = 12
	n.mesh = mesh
	n.position = (a + b) * 0.5
	n.look_at_from_position(n.position, b, Vector3.UP)
	n.rotate_object_local(Vector3.RIGHT, PI * 0.5)
	n.material_override = mat
	parent.add_child(n)

func _build_bogie_mechanics() -> void:
	# Detailed Co-Co running gear: side frames, axle boxes, dampers and brake rigging.
	for zc in [-2.55, 2.55]:
		for side in [-1.0, 1.0]:
			var x: float = side * 1.30
			_box(self, Vector3(0.18, 0.34, 1.72), Vector3(x, 0.47, zc), dark_steel)
			_box(self, Vector3(0.24, 0.46, 0.34), Vector3(side * 1.31, 0.66, zc - 0.55), steel)
			_box(self, Vector3(0.24, 0.46, 0.34), Vector3(side * 1.31, 0.66, zc + 0.55), steel)
			for dz in [-0.55, 0.0, 0.55]:
				var wz: float = zc + dz
				_cyl(self, 0.17, 0.28, Vector3(side * 1.34, 0.66, wz), steel, 32)
				_cyl(self, 0.09, 0.30, Vector3(side * 1.36, 0.66, wz), dark_steel, 24)
				# Axle bearing cap and retaining bolts.
				_cyl(self, 0.20, 0.07, Vector3(side * 1.47, 0.66, wz), dark_steel, 32)
				for angle in range(6):
					var a: float = TAU * float(angle) / 6.0
					var bolt := MeshInstance3D.new()
					var bm := SphereMesh.new()
					bm.radius = 0.025
					bm.height = 0.05
					bolt.mesh = bm
					bolt.position = Vector3(side * 1.515, 0.66 + cos(a) * 0.13, wz + sin(a) * 0.13)
					bolt.material_override = safety_yellow
					add_child(bolt)
			# Traction motor housings and brake cylinders.
			_box(self, Vector3(0.62, 0.48, 0.70), Vector3(side * 0.83, 0.40, zc), dark_steel)
			_cyl(self, 0.22, 0.38, Vector3(side * 1.08, 0.36, zc), steel, 24)
			_rod(self, Vector3(side * 1.38, 0.28, zc - 0.72), Vector3(side * 1.38, 0.28, zc + 0.72), 0.045, steel)
			for dz in [-0.42, 0.42]:
				_rod(self, Vector3(side * 1.34, 0.32, zc + dz), Vector3(side * 1.34, 0.86, zc + dz * 0.72), 0.055, steel)

func _build_side_equipment() -> void:
	for side in [-1.0, 1.0]:
		# Full-length handrails, steps and access-panel seams.
		_rod(self, Vector3(side * 1.43, 1.18, -2.55), Vector3(side * 1.43, 1.18, 2.95), 0.035, steel)
		for z in [-2.4, -1.5, -0.6, 0.3, 1.2, 2.1, 2.8]:
			_rod(self, Vector3(side * 1.43, 0.82, z), Vector3(side * 1.43, 1.18, z), 0.03, steel)
		# Louver banks and access doors.
		for bank_z in [-1.55, -0.25, 1.10]:
			_box(self, Vector3(0.035, 0.72, 0.88), Vector3(side * 1.405, 2.05, bank_z), grille)
			for row in range(8):
				var y: float = 1.78 + float(row) * 0.075
				_box(self, Vector3(0.045, 0.025, 0.82), Vector3(side * 1.43, y, bank_z), steel)
		_box(self, Vector3(0.045, 0.92, 0.76), Vector3(side * 1.42, 2.18, 2.62), blue)
		_box(self, Vector3(0.06, 0.10, 0.82), Vector3(side * 1.46, 1.62, 2.62), safety_yellow)
		# Sand boxes, underframe reservoirs and pipes.
		for z in [-1.9, 1.85]:
			_box(self, Vector3(0.42, 0.42, 0.58), Vector3(side * 1.05, 0.38, z), dark_steel)
			_cyl(self, 0.12, 0.42, Vector3(side * 1.12, 0.22, z + 0.35), steel, 16)
		_rod(self, Vector3(side * 1.18, 0.24, -1.8), Vector3(side * 1.18, 0.24, 1.8), 0.035, steel)

func _build_roof_equipment() -> void:
	# Insulators, bus bars, roof resistors and a more substantial pantograph frame.
	var ceramic := _mat(Color(0.72, 0.70, 0.62), 0.08, 0.32)
	for z in [-2.2, -1.55, 1.25, 2.0]:
		for x in [-0.42, 0.42]:
			_cyl(self, 0.095, 0.24, Vector3(x, 3.48, z), ceramic, 20)
			_cyl(self, 0.13, 0.045, Vector3(x, 3.37, z), steel, 20)
	_rod(self, Vector3(-0.42, 3.63, -2.2), Vector3(-0.42, 3.63, 2.0), 0.035, steel)
	_rod(self, Vector3(0.42, 3.63, -2.2), Vector3(0.42, 3.63, 2.0), 0.035, steel)
	# Pantograph lower arms and articulated upper arms.
	for side in [-1.0, 1.0]:
		_rod(self, Vector3(side * 0.42, 3.48, 0.15), Vector3(side * 0.18, 4.02, 0.15), 0.055, safety_yellow)
		_rod(self, Vector3(side * 0.18, 4.02, 0.15), Vector3(side * 0.42, 4.36, 0.15), 0.045, steel)
	_rod(self, Vector3(-0.48, 4.36, 0.15), Vector3(0.48, 4.36, 0.15), 0.035, steel)
	_box(self, Vector3(1.10, 0.055, 0.12), Vector3(0, 4.40, 0.15), dark_steel)
	# Roof cooling banks with repeated fins.
	for bank_z in [-1.1, 1.1]:
		_box(self, Vector3(1.55, 0.22, 0.85), Vector3(0, 3.53, bank_z), dark_steel)
		for i in range(9):
			var x: float = -0.68 + float(i) * 0.17
			_box(self, Vector3(0.045, 0.24, 0.72), Vector3(x, 3.69, bank_z), steel)

func _build_front_end() -> void:
	# Cab-end glazing frame, grab handles, buffer plates and central coupler details.
	for side in [-1.0, 1.0]:
		_box(self, Vector3(0.09, 0.82, 0.12), Vector3(side * 1.08, 2.60, -3.48), steel)
		_box(self, Vector3(0.12, 0.10, 0.18), Vector3(side * 1.08, 3.02, -3.48), safety_yellow)
		_cyl(self, 0.16, 0.22, Vector3(side * 0.88, 0.68, -4.03), steel, 32)
		_cyl(self, 0.13, 0.24, Vector3(side * 0.88, 0.68, -4.16), rubber, 32)
		_box(self, Vector3(0.18, 0.28, 0.16), Vector3(side * 0.88, 0.38, -4.0), dark_steel)
	# Draw gear, coupler shank and hoses.
	_box(self, Vector3(0.46, 0.30, 0.62), Vector3(0, 0.42, -4.05), dark_steel)
	_box(self, Vector3(0.20, 0.18, 0.62), Vector3(0, 0.38, -4.52), steel)
	_box(self, Vector3(0.32, 0.18, 0.18), Vector3(0, 0.40, -4.78), dark_steel)
	for x in [-0.48, 0.48]:
		_rod(self, Vector3(x, 0.45, -4.0), Vector3(x, 0.18, -4.45), 0.035, rubber)
	# Wiper blades and mirror stalks are separate mechanical pieces.
	for x in [-0.72, 0.72]:
		_rod(self, Vector3(x, 2.12, -3.49), Vector3(x + 0.30, 2.36, -3.49), 0.025, steel)

func _build_coach_underframes() -> void:
	# Coach bogie cross-members and underfloor equipment; each coach has two 2-axle bogies.
	for coach_index in range(9):
		var cz: float = 7.2 + float(coach_index) * 10.0
		for bogie_z in [cz - 3.05, cz + 3.05]:
			_box(self, Vector3(2.35, 0.20, 1.48), Vector3(0, 0.34, bogie_z), dark_steel)
			for side in [-1.0, 1.0]:
				for axle_z in [bogie_z + (0.48 if bogie_z < cz else -0.48)]:
					_cyl(self, 0.17, 0.26, Vector3(side * 1.26, 0.57, axle_z), steel, 24)
					_cyl(self, 0.10, 0.28, Vector3(side * 1.28, 0.57, axle_z), dark_steel, 20)
				_box(self, Vector3(0.18, 0.38, 1.18), Vector3(side * 1.20, 0.43, bogie_z), steel)
		# Brake reservoir and battery boxes.
		_box(self, Vector3(0.82, 0.42, 1.05), Vector3(0, 0.38, cz), dark_steel)
		_cyl(self, 0.20, 1.25, Vector3(0, 0.38, cz + 1.0), steel, 20)
