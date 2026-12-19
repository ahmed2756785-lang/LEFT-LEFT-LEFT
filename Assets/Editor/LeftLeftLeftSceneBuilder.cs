using LeftLeftLeft.CameraSystem;
using LeftLeftLeft.Vehicle;
using UnityEditor;
using UnityEditor.SceneManagement;
using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.SceneManagement;
using UnityEngine.UI;

namespace LeftLeftLeft.EditorTools
{
    public static class LeftLeftLeftSceneBuilder
    {
        private const string ScenePath = "Assets/Scenes/Main.unity";
        [MenuItem("LEFT LEFT LEFT/Build Prototype Scene")]
        public static void BuildScene()
        {
            if (!AssetDatabase.IsValidFolder("Assets/Scenes")) AssetDatabase.CreateFolder("Assets", "Scenes");
            var scene = EditorSceneManager.NewScene(NewSceneSetup.EmptyScene, NewSceneMode.Single);
            var ground = GameObject.CreatePrimitive(PrimitiveType.Plane);
            ground.name = "Rally Ground";
            ground.transform.localScale = new Vector3(12f, 1f, 12f);
            ground.GetComponent<Renderer>().sharedMaterial = MakeMaterial(new Color(0.12f, 0.14f, 0.16f));
            CreateTrack();
            var car = CreateCar();
            CreateCamera(car.transform);
            CreateLighting();
            CreateHud(car.GetComponent<MobileDriveInput>());
            EditorBuildSettings.scenes = new[] { new EditorBuildSettingsScene(ScenePath, true) };
            EditorSceneManager.SaveScene(scene, ScenePath);
            AssetDatabase.SaveAssets();
            Debug.Log("LEFT! LEFT! LEFT! prototype scene created at " + ScenePath);
        }
        private static GameObject CreateCar()
        {
            var root = new GameObject("Rally Car");
            root.transform.position = new Vector3(0f, 0.8f, -25f);
            var body = root.AddComponent<Rigidbody>();
            body.mass = 1250f; body.linearDamping = 0.08f; body.angularDamping = 1.8f;
            body.interpolation = RigidbodyInterpolation.Interpolate;
            root.AddComponent<BoxCollider>().size = new Vector3(1.8f, 0.7f, 3.7f);
            root.AddComponent<RallyVehicleController>();
            AddCarPart(root.transform, "Vehicle Body", new Vector3(0f, 0.25f, 0f), new Vector3(1.75f, 0.65f, 3.6f), new Color(0.72f, 0.08f, 0.045f));
            AddCarPart(root.transform, "Cabin", new Vector3(0f, 0.78f, -0.25f), new Vector3(1.35f, 0.65f, 1.65f), new Color(0.08f, 0.13f, 0.18f));
            for (int x = -1; x <= 1; x += 2)
                for (int z = -1; z <= 1; z += 2)
                {
                    var wheel = GameObject.CreatePrimitive(PrimitiveType.Cylinder);
                    wheel.name = "Rally Wheel"; wheel.transform.SetParent(root.transform, false);
                    wheel.transform.localPosition = new Vector3(x * 0.94f, -0.12f, z * 1.15f);
                    wheel.transform.localRotation = Quaternion.Euler(0f, 0f, 90f);
                    wheel.transform.localScale = new Vector3(0.72f, 0.22f, 0.72f);
                    Object.DestroyImmediate(wheel.GetComponent<Collider>());
                    wheel.GetComponent<Renderer>().sharedMaterial = MakeMaterial(new Color(0.025f, 0.025f, 0.03f));
                }
            var input = root.AddComponent<MobileDriveInput>();
            input.Configure(root.GetComponent<RallyVehicleController>());
            return root;
        }
        private static void AddCarPart(Transform parent, string name, Vector3 position, Vector3 scale, Color color)
        {
            var part = GameObject.CreatePrimitive(PrimitiveType.Cube);
            part.name = name; part.transform.SetParent(parent, false);
            part.transform.localPosition = position; part.transform.localScale = scale;
            Object.DestroyImmediate(part.GetComponent<Collider>());
            part.GetComponent<Renderer>().sharedMaterial = MakeMaterial(color);
        }
        private static void CreateTrack()
        {
            var road = GameObject.CreatePrimitive(PrimitiveType.Cube);
            road.name = "Rally Road"; road.transform.position = new Vector3(0f, 0.03f, 0f);
            road.transform.localScale = new Vector3(13f, 0.08f, 180f);
            road.GetComponent<Renderer>().sharedMaterial = MakeMaterial(new Color(0.19f, 0.2f, 0.21f));
            for (int z = -80; z <= 80; z += 20)
            {
                var marker = GameObject.CreatePrimitive(PrimitiveType.Cube);
                marker.name = "Road Center Marker"; marker.transform.position = new Vector3(0f, 0.09f, z);
                marker.transform.localScale = new Vector3(0.18f, 0.025f, 7f);
                Object.DestroyImmediate(marker.GetComponent<Collider>());
                marker.GetComponent<Renderer>().sharedMaterial = MakeMaterial(new Color(0.92f, 0.82f, 0.52f));
            }
            for (int z = -80; z <= 80; z += 10)
                for (int side = -1; side <= 1; side += 2)
                {
                    var barrier = GameObject.CreatePrimitive(PrimitiveType.Cube);
                    barrier.name = "Track Safety Barrier";
                    barrier.transform.position = new Vector3(side * 7.8f, 0.55f, z);
                    barrier.transform.localScale = new Vector3(0.45f, 1.1f, 8.5f);
                    barrier.GetComponent<Renderer>().sharedMaterial = MakeMaterial(side < 0 ? new Color(0.85f, 0.12f, 0.06f) : new Color(0.9f, 0.88f, 0.82f));
                }
        }
        private static void CreateCamera(Transform target)
        {
            var go = new GameObject("Main Camera"); go.tag = "MainCamera";
            go.transform.position = target.position + new Vector3(0f, 4f, -9f);
            var camera = go.AddComponent<Camera>(); camera.fieldOfView = 62f;
            go.AddComponent<AudioListener>();
            go.AddComponent<RallyCameraFollow>().SetTarget(target);
        }
        private static void CreateLighting()
        {
            var go = new GameObject("Sun"); var light = go.AddComponent<Light>();
            light.type = LightType.Directional; light.intensity = 1.25f;
            go.transform.rotation = Quaternion.Euler(48f, -32f, 0f);
            RenderSettings.ambientLight = new Color(0.48f, 0.5f, 0.55f);
        }
        private static void CreateHud(MobileDriveInput input)
        {
            var go = new GameObject("Mobile HUD", typeof(Canvas), typeof(CanvasScaler), typeof(GraphicRaycaster));
            go.GetComponent<Canvas>().renderMode = RenderMode.ScreenSpaceOverlay;
            var scaler = go.GetComponent<CanvasScaler>(); scaler.uiScaleMode = CanvasScaler.ScaleMode.ScaleWithScreenSize;
            scaler.referenceResolution = new Vector2(1080, 1920); scaler.matchWidthOrHeight = 0.5f;
            CreateButton(go.transform, input, "◀", HoldDriveButton.DriveAction.Left, new Vector2(0.08f, 0.12f), new Vector2(0.22f, 0.24f));
            CreateButton(go.transform, input, "▶", HoldDriveButton.DriveAction.Right, new Vector2(0.24f, 0.12f), new Vector2(0.38f, 0.24f));
            CreateButton(go.transform, input, "دوس", HoldDriveButton.DriveAction.Throttle, new Vector2(0.78f, 0.12f), new Vector2(0.96f, 0.28f));
            CreateButton(go.transform, input, "فرامل", HoldDriveButton.DriveAction.Brake, new Vector2(0.78f, 0.31f), new Vector2(0.94f, 0.43f));
            CreateButton(go.transform, input, "انجراف", HoldDriveButton.DriveAction.Handbrake, new Vector2(0.58f, 0.12f), new Vector2(0.74f, 0.23f));
            var title = new GameObject("Game Title", typeof(RectTransform), typeof(Text)); title.transform.SetParent(go.transform, false);
            var rect = title.GetComponent<RectTransform>(); rect.anchorMin = new Vector2(0.25f, 0.9f); rect.anchorMax = new Vector2(0.75f, 0.98f); rect.offsetMin = rect.offsetMax = Vector2.zero;
            var label = title.GetComponent<Text>(); label.text = "LEFT! LEFT! LEFT!  |  RALLY"; label.alignment = TextAnchor.MiddleCenter;
            label.font = Resources.GetBuiltinResource<Font>("Arial.ttf"); label.fontSize = 34; label.color = Color.white;
            if (Object.FindFirstObjectByType<EventSystem>() == null) new GameObject("EventSystem", typeof(EventSystem), typeof(StandaloneInputModule));
        }
        private static void CreateButton(Transform parent, MobileDriveInput input, string caption, HoldDriveButton.DriveAction action, Vector2 min, Vector2 max)
        {
            var go = new GameObject("Control " + caption, typeof(RectTransform), typeof(Image), typeof(Button), typeof(HoldDriveButton));
            go.transform.SetParent(parent, false);
            var rect = go.GetComponent<RectTransform>(); rect.anchorMin = min; rect.anchorMax = max; rect.offsetMin = rect.offsetMax = Vector2.zero;
            go.GetComponent<Image>().color = new Color(0.04f, 0.07f, 0.1f, 0.72f);
            go.GetComponent<HoldDriveButton>().Configure(input, action);
            var child = new GameObject("Label", typeof(RectTransform), typeof(Text)); child.transform.SetParent(go.transform, false);
            var cr = child.GetComponent<RectTransform>(); cr.anchorMin = Vector2.zero; cr.anchorMax = Vector2.one; cr.offsetMin = cr.offsetMax = Vector2.zero;
            var text = child.GetComponent<Text>(); text.text = caption; text.alignment = TextAnchor.MiddleCenter;
            text.font = Resources.GetBuiltinResource<Font>("Arial.ttf"); text.fontSize = 38; text.color = Color.white;
        }
        private static Material MakeMaterial(Color color)
        {
            var shader = Shader.Find("Universal Render Pipeline/Lit");
            if (shader == null) shader = Shader.Find("Standard");
            var material = new Material(shader); material.color = color; return material;
        }
    }
}