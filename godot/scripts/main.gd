extends Node3D

const PORT := 7777
const MAX_PLAYERS := 8
var cars: Dictionary = {}
var local_car: Node3D
var camera: Camera3D
var steering := 0.0
var throttle := 0.0
var brake := 0.0
var status_label: Label
var ip_edit: LineEdit

func _ready() -> void:
    _build_world()
    _build_hud()
    _spawn_player(multiplayer.get_unique_id())
    multiplayer.peer_connected.connect(_on_peer_connected)
    multiplayer.peer_disconnected.connect(_on_peer_disconnected)

func _physics_process(delta: float) -> void:
    if local_car:
        _drive_car(delta)
        _update_camera(delta)
        if multiplayer.multiplayer_peer != null and multiplayer.multiplayer_peer.get_connection_status() == MultiplayerPeer.CONNECTION_CONNECTED:
            _sync_car.rpc_unreliable(multiplayer.get_unique_id(), local_car.global_transform)

func _build_world() -> void:
    var world := WorldEnvironment.new()
    var env := Environment.new()
    env.background_mode = Environment.BG_SKY
    env.ambient_light_source = Environment.AMBIENT_SOURCE_COLOR
    env.ambient_light_color = Color(0.68, 0.73, 0.78)
    env.ambient_light_energy = 0.8
    world.environment = env
    add_child(world)
    var sun := DirectionalLight3D.new()
    sun.rotation_degrees = Vector3(-48, -32, 0)
    sun.light_energy = 1.25
    sun.shadow_enabled = true
    add_child(sun)
    _add_box("Terrain", Vector3(0, -0.7, 0), Vector3(180, 1, 180), Color(0.22, 0.34, 0.20))
    _add_box("Road North", Vector3(0, -0.12, -42), Vector3(90, 0.2, 12), Color(0.13, 0.14, 0.15))
    _add_box("Road South", Vector3(0, -0.12, 42), Vector3(90, 0.2, 12), Color(0.13, 0.14, 0.15))
    _add_box("Road East", Vector3(42, -0.12, 0), Vector3(12, 0.2, 90), Color(0.13, 0.14, 0.15))
    _add_box("Road West", Vector3(-42, -0.12, 0), Vector3(12, 0.2, 90), Color(0.13, 0.14, 0.15))
    for i in range(16):
        var a := TAU * float(i) / 16.0
        var barrier := _add_box("Barrier", Vector3(cos(a) * 62, 0, sin(a) * 62), Vector3(4, 1, 1), Color(0.88, 0.28, 0.08))
        barrier.rotation.y = -a
    camera = Camera3D.new()
    camera.position = Vector3(0, 6, 12)
    camera.current = true
    add_child(camera)

func _add_box(label: String, pos: Vector3, size: Vector3, color: Color) -> MeshInstance3D:
    var mesh := BoxMesh.new()
    mesh.size = size
    var node := MeshInstance3D.new()
    node.name = label
    node.mesh = mesh
    node.position = pos
    var mat := StandardMaterial3D.new()
    mat.albedo_color = color
    mat.roughness = 0.82
    node.material_override = mat
    add_child(node)
    return node

func _car_box(parent: Node3D, pos: Vector3, size: Vector3, color: Color) -> void:
    var mesh := BoxMesh.new()
    mesh.size = size
    var node := MeshInstance3D.new()
    node.mesh = mesh
    node.position = pos
    var mat := StandardMaterial3D.new()
    mat.albedo_color = color
    mat.metallic = 0.2
    mat.roughness = 0.4
    node.material_override = mat
    parent.add_child(node)

func _make_car(peer_id: int) -> Node3D:
    var car := Node3D.new()
    car.name = "Racer_%s" % peer_id
    _car_box(car, Vector3(0, 0.65, 0), Vector3(1.8, 0.7, 3.5), Color(0.85, 0.12 + float(peer_id % 4) * 0.12, 0.05))
    _car_box(car, Vector3(0, 1.15, -0.25), Vector3(1.35, 0.55, 1.65), Color(0.12, 0.19, 0.24))
    for x in [-0.95, 0.95]:
        for z in [-1.1, 1.1]:
            _car_box(car, Vector3(x, 0.35, z), Vector3(0.35, 0.65, 0.75), Color(0.03, 0.03, 0.04))
    add_child(car)
    return car

func _spawn_player(peer_id: int) -> void:
    if cars.has(peer_id):
        return
    var car := _make_car(peer_id)
    var slot := cars.size()
    car.position = Vector3(float(slot % 4) * 3.0 - 4.5, 0, float(slot / 4) * 4.0)
    cars[peer_id] = car
    if peer_id == multiplayer.get_unique_id():
        local_car = car

func _drive_car(delta: float) -> void:
    var speed := float(local_car.get_meta("speed", 0.0))
    var accel := throttle
    var stopping := brake
    var turn := steering
    if Input.is_action_pressed("ui_up"): accel = 1.0
    if Input.is_action_pressed("ui_down"): stopping = 1.0
    if Input.is_action_pressed("ui_left"): turn = -1.0
    elif Input.is_action_pressed("ui_right"): turn = 1.0
    speed = clampf(speed + accel * 22.0 * delta - (stopping * 35.0 + 5.0) * delta, 0.0, 48.0)
    local_car.set_meta("speed", speed)
    local_car.rotate_y(-turn * delta * (0.7 + speed * 0.025))
    local_car.translate(Vector3.FORWARD * speed * delta)

func _update_camera(delta: float) -> void:
    var target := local_car.global_position + local_car.global_basis * Vector3(0, 5.5, 10.5)
    camera.global_position = camera.global_position.lerp(target, 1.0 - exp(-4.5 * delta))
    camera.look_at(local_car.global_position + Vector3(0, 1, 0), Vector3.UP)

func _build_hud() -> void:
    var layer := CanvasLayer.new()
    add_child(layer)
    var panel := PanelContainer.new()
    panel.position = Vector2(16, 16)
    panel.custom_minimum_size = Vector2(320, 0)
    layer.add_child(panel)
    var box := VBoxContainer.new()
    panel.add_child(box)
    var title := Label.new()
    title.text = "LEFT! LEFT! LEFT! | RALLY LAN"
    box.add_child(title)
    status_label = Label.new()
    status_label.text = "جاهز — أنشئ غرفة أو انضم"
    box.add_child(status_label)
    ip_edit = LineEdit.new()
    ip_edit.placeholder_text = "عنوان IP للهاتف المضيف"
    ip_edit.text = "192.168.1.2"
    box.add_child(ip_edit)
    var host_btn := Button.new()
    host_btn.text = "إنشاء غرفة (HOST)"
    host_btn.pressed.connect(start_host)
    box.add_child(host_btn)
    var join_btn := Button.new()
    join_btn.text = "انضمام (CLIENT)"
    join_btn.pressed.connect(start_client)
    box.add_child(join_btn)
    var controls := HBoxContainer.new()
    controls.position = Vector2(16, 610)
    layer.add_child(controls)
    _add_hold_button(controls, "◀", "left")
    _add_hold_button(controls, "▶", "right")
    _add_hold_button(controls, "فرامل", "brake")
    _add_hold_button(controls, "دوس", "throttle")

func _add_hold_button(parent: HBoxContainer, caption: String, action: String) -> void:
    var btn := Button.new()
    btn.text = caption
    btn.custom_minimum_size = Vector2(105, 72)
    btn.button_down.connect(func(): _set_control(action, 1.0))
    btn.button_up.connect(func(): _set_control(action, 0.0))
    parent.add_child(btn)

func _set_control(action: String, value: float) -> void:
    match action:
        "left": steering = -value
        "right": steering = value
        "brake": brake = value
        "throttle": throttle = value

func start_host() -> void:
    var peer := ENetMultiplayerPeer.new()
    var err := peer.create_server(PORT, MAX_PLAYERS)
    if err != OK:
        status_label.text = "تعذر إنشاء الغرفة: %s" % err
        return
    multiplayer.multiplayer_peer = peer
    status_label.text = "المضيف جاهز | المنفذ %d | IP: %s" % [PORT, _local_ip()]

func start_client() -> void:
    var address := ip_edit.text.strip_edges()
    if address.is_empty():
        status_label.text = "أدخل IP المضيف"
        return
    var peer := ENetMultiplayerPeer.new()
    var err := peer.create_client(address, PORT)
    if err != OK:
        status_label.text = "تعذر الاتصال: %s" % err
        return
    multiplayer.multiplayer_peer = peer
    status_label.text = "جارٍ الاتصال بـ " + address

func _local_ip() -> String:
    for address in IP.get_local_addresses():
        if address.begins_with("192.168.") or address.begins_with("10.") or address.begins_with("172."):
            return address
    return "تحقق من إعدادات Wi-Fi"

func _on_peer_connected(id: int) -> void:
    _spawn_player(id)
    _spawn_remote.rpc(id)
    for old_id in cars.keys():
        if int(old_id) != id:
            _send_spawn.rpc_id(id, int(old_id))
    status_label.text = "انضم لاعب: %d" % id

func _on_peer_disconnected(id: int) -> void:
    if cars.has(id):
        cars[id].queue_free()
        cars.erase(id)

@rpc("authority", "call_remote", "reliable")
func _spawn_remote(peer_id: int) -> void:
    _spawn_player(peer_id)

@rpc("authority", "call_remote", "reliable")
func _send_spawn(peer_id: int) -> void:
    _spawn_player(peer_id)

@rpc("any_peer", "call_remote", "unreliable")
func _sync_car(peer_id: int, pose: Transform3D) -> void:
    # Relay client transforms through the host to all other connected phones.
    if multiplayer.is_server():
        _sync_car.rpc(peer_id, pose)
    if not cars.has(peer_id):
        _spawn_player(peer_id)
    if peer_id != multiplayer.get_unique_id() and cars.has(peer_id):
        cars[peer_id].global_transform = pose
