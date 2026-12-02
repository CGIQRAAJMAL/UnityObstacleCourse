using UnityEditor;
using UnityEditor.SceneManagement;
using UnityEngine;
using UnityEngine.SceneManagement;

// Builds the Week 1 obstacle course scene (Tools > Build Obstacle Course).
public static class ObstacleCourseBuilder
{
    const string ScenePath = "Assets/Scenes/ObstacleCourse.unity";
    const string PrefabPath = "Assets/Prefabs/ObstacleWall.prefab";

    [MenuItem("Tools/Build Obstacle Course")]
    public static void Build()
    {
        EnsureFolder("Assets", "Scenes");
        EnsureFolder("Assets", "Prefabs");
        EnsureFolder("Assets", "Materials");

        // Materials (URP Lit)
        Material groundMat   = MakeMat("Ground_Mat",   new Color(0.35f, 0.38f, 0.42f));
        Material startMat    = MakeMat("Start_Mat",    new Color(0.15f, 0.75f, 0.25f));
        Material finishMat   = MakeMat("Finish_Mat",   new Color(0.85f, 0.15f, 0.15f));
        Material obstacleMat = MakeMat("Obstacle_Mat", new Color(1.00f, 0.55f, 0.05f));
        Material pillarMat   = MakeMat("Pillar_Mat",   new Color(0.20f, 0.45f, 0.95f));

        // New scene with Main Camera (Audio Listener) + Directional Light
        Scene scene = EditorSceneManager.NewScene(NewSceneSetup.DefaultGameObjects, NewSceneMode.Single);

        // Ground: 20 x 50 units
        GameObject ground = Prim(PrimitiveType.Plane, "Ground", Vector3.zero, Vector3.zero, new Vector3(2f, 1f, 5f), groundMat);

        // Start and finish pads
        Prim(PrimitiveType.Cube, "StartPad",  new Vector3(0f, 0.1f, -21f), Vector3.zero, new Vector3(8f, 0.2f, 5f), startMat);
        Prim(PrimitiveType.Cube, "FinishPad", new Vector3(0f, 0.1f,  21f), Vector3.zero, new Vector3(8f, 0.2f, 5f), finishMat);
        Prim(PrimitiveType.Cube, "FinishPost_Left",  new Vector3(-4.5f, 1.5f, 21f), Vector3.zero, new Vector3(0.5f, 3f, 0.5f), finishMat);
        Prim(PrimitiveType.Cube, "FinishPost_Right", new Vector3( 4.5f, 1.5f, 21f), Vector3.zero, new Vector3(0.5f, 3f, 0.5f), finishMat);

        // Obstacle prefab (cube wall with Mesh Filter, Mesh Renderer, Box Collider)
        GameObject wallTemplate = Prim(PrimitiveType.Cube, "ObstacleWall", new Vector3(0f, 1f, 0f), Vector3.zero, new Vector3(6f, 2f, 1f), obstacleMat);
        BoxCollider bc = wallTemplate.GetComponent<BoxCollider>();
        bc.center = Vector3.zero; bc.size = Vector3.one; bc.enabled = true;
        GameObject prefab = PrefabUtility.SaveAsPrefabAsset(wallTemplate, PrefabPath);
        Object.DestroyImmediate(wallTemplate);

        // Obstacle 1 & 2: prefab instances, different positions (route weaves left/right)
        GameObject wall1 = (GameObject)PrefabUtility.InstantiatePrefab(prefab, scene);
        wall1.name = "Obstacle1_Wall";
        wall1.transform.position = new Vector3(-3.5f, 1f, -10f);

        GameObject wall2 = (GameObject)PrefabUtility.InstantiatePrefab(prefab, scene);
        wall2.name = "Obstacle3_Wall";
        wall2.transform.position = new Vector3(3.5f, 1f, 10f);
        wall2.transform.rotation = Quaternion.Euler(0f, -20f, 0f);   // customized instance

        // Obstacle 2: customized pillar in the middle
        Prim(PrimitiveType.Cylinder, "Obstacle2_Pillar", new Vector3(1.5f, 1.5f, 0f), Vector3.zero, new Vector3(2.5f, 1.5f, 2.5f), pillarMat);

        // Lighting
        Light sun = GameObject.Find("Directional Light").GetComponent<Light>();
        sun.transform.rotation = Quaternion.Euler(45f, -35f, 0f);
        sun.intensity = 1.3f;
        sun.shadows = LightShadows.Soft;

        // Camera framing (Audio Listener stays on Main Camera)
        Camera cam = Camera.main;
        cam.transform.position = new Vector3(0f, 30f, -38f);
        cam.transform.LookAt(new Vector3(0f, 0f, 1f));
        cam.fieldOfView = 50f;
        if (cam.GetComponent<AudioListener>() == null) cam.gameObject.AddComponent<AudioListener>();

        EditorSceneManager.SaveScene(scene, ScenePath);
        EditorBuildSettings.scenes = new[] { new EditorBuildSettingsScene(ScenePath, true) };
        AssetDatabase.SaveAssets();
        Selection.activeGameObject = wall1;
        Debug.Log("Obstacle course built and saved to " + ScenePath);
    }

    static GameObject Prim(PrimitiveType t, string name, Vector3 pos, Vector3 euler, Vector3 scale, Material m)
    {
        GameObject g = GameObject.CreatePrimitive(t);
        g.name = name;
        g.transform.position = pos;
        g.transform.rotation = Quaternion.Euler(euler);
        g.transform.localScale = scale;
        g.GetComponent<MeshRenderer>().sharedMaterial = m;
        return g;
    }

    static Material MakeMat(string name, Color c)
    {
        string path = "Assets/Materials/" + name + ".mat";
        Material m = AssetDatabase.LoadAssetAtPath<Material>(path);
        if (m == null)
        {
            m = new Material(Shader.Find("Universal Render Pipeline/Lit"));
            AssetDatabase.CreateAsset(m, path);
        }
        m.SetColor("_BaseColor", c);
        m.color = c;
        EditorUtility.SetDirty(m);
        return m;
    }

    static void EnsureFolder(string parent, string child)
    {
        if (!AssetDatabase.IsValidFolder(parent + "/" + child))
            AssetDatabase.CreateFolder(parent, child);
    }
}
