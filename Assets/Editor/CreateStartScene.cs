using System.IO;
using GLR.Immersive;
using UnityEditor;
using UnityEditor.SceneManagement;
using UnityEngine;

// Builds Assets/Scenes/Start.unity on first open of the template project.
[InitializeOnLoad]
public static class CreateStartScene
{
    const string ScenePath = "Assets/Scenes/Start.unity";
    const string MapPath = "Assets/Data/NfcTagMap.asset";

    static CreateStartScene()
    {
        // Wait until the editor is ready before touching assets.
        EditorApplication.delayCall += Build;
    }

    static void Build()
    {
        if (File.Exists(ScenePath)) return;
        if (EditorApplication.isPlayingOrWillChangePlaymode) return;

        var scene = EditorSceneManager.NewScene(NewSceneSetup.EmptyScene, NewSceneMode.Single);

        if (!AssetDatabase.IsValidFolder("Assets/Data")) AssetDatabase.CreateFolder("Assets", "Data");
        var map = AssetDatabase.LoadAssetAtPath<NfcTagMap>(MapPath);
        if (map == null)
        {
            map = ScriptableObject.CreateInstance<NfcTagMap>();
            FillMap(map);
            AssetDatabase.CreateAsset(map, MapPath);
            AssetDatabase.SaveAssets();
        }

        var floor = GameObject.CreatePrimitive(PrimitiveType.Plane);
        floor.name = "Vloer";
        floor.transform.localScale = new Vector3(2, 1, 2);

        var camGo = new GameObject("Main Camera") { tag = "MainCamera" };
        camGo.AddComponent<Camera>();
        camGo.AddComponent<AudioListener>();
        camGo.transform.position = new Vector3(0, 1.5f, -6);

        var head = new GameObject("HeadTracker").AddComponent<HeadTracker>();
        head.fakeMode = true;

        var parallax = camGo.AddComponent<MirrorParallaxCamera>();
        parallax.head = head;
        parallax.lookTarget = floor.transform;

        var light = new GameObject("Licht").AddComponent<Light>();
        light.type = LightType.Directional;
        light.transform.rotation = Quaternion.Euler(50, -30, 0);

        new GameObject("NfcReader").AddComponent<NfcReader>();

        var spawnerGo = new GameObject("NfcSpawner");
        spawnerGo.transform.position = new Vector3(0, 1, 0);
        var spawner = spawnerGo.AddComponent<NfcSpawner>();
        spawner.map = map;
        spawnerGo.AddComponent<NfcFake>();

        Directory.CreateDirectory("Assets/Scenes");
        EditorSceneManager.SaveScene(scene, ScenePath);
        EditorBuildSettings.scenes = new[] { new EditorBuildSettingsScene(ScenePath, true) };
        AssetDatabase.SaveAssets();
    }

    // Makes FAKE1..FAKE9 prefabs (simple shapes, own colour) so keys 1-9 work at once.
    static void FillMap(NfcTagMap map)
    {
        if (!AssetDatabase.IsValidFolder("Assets/Prefabs")) AssetDatabase.CreateFolder("Assets", "Prefabs");
        var shapes = new[] { PrimitiveType.Cube, PrimitiveType.Sphere, PrimitiveType.Capsule, PrimitiveType.Cylinder };
        var colors = new[] { Color.red, Color.green, Color.blue, Color.yellow, Color.cyan, Color.magenta, new Color(1f, 0.5f, 0f), Color.white, Color.gray };
        var shader = Shader.Find("Universal Render Pipeline/Lit") ?? Shader.Find("Standard");
        for (int i = 0; i < 9; i++)
        {
            string name = "Vorm" + (i + 1);
            var mat = new Material(shader) { color = colors[i] };
            if (mat.HasProperty("_BaseColor")) mat.SetColor("_BaseColor", colors[i]);
            AssetDatabase.CreateAsset(mat, "Assets/Prefabs/" + name + ".mat");

            var go = GameObject.CreatePrimitive(shapes[i % shapes.Length]);
            go.name = name;
            go.transform.localScale = Vector3.one * 0.5f;
            go.GetComponent<Renderer>().sharedMaterial = mat;
            var prefab = PrefabUtility.SaveAsPrefabAsset(go, "Assets/Prefabs/" + name + ".prefab");
            Object.DestroyImmediate(go);

            map.entries.Add(new NfcTagMap.Entry { tagId = "FAKE" + (i + 1), displayName = name, prefab = prefab });
        }
    }
}
