// Place this script in Assets/Editor; keep the OBJ and MTL in Assets/FEAST/Qazvin.
using UnityEditor;
using UnityEditor.SceneManagement;
using UnityEngine;

public static class CreateQazvinScene
{
    [MenuItem("FEAST/Create Qazvin Blockout Scene")]
    public static void CreateScene()
    {
        const string modelPath = "Assets/FEAST/Qazvin/Qazvin_Street_Blockout.obj";
        const string scenePath = "Assets/FEAST/Qazvin/Qazvin_Street_Blockout.unity";
        var prefab = AssetDatabase.LoadAssetAtPath<GameObject>(modelPath);
        if (prefab == null)
        {
            EditorUtility.DisplayDialog("Qazvin Blockout",
                "Copy the OBJ and MTL into Assets/FEAST/Qazvin first.", "OK");
            return;
        }

        var scene = EditorSceneManager.NewScene(NewSceneSetup.EmptyScene, NewSceneMode.Single);
        var instance = (GameObject)PrefabUtility.InstantiatePrefab(prefab);
        instance.name = "Qazvin Street | process blockout";
        instance.transform.position = Vector3.zero;

        var lightObject = new GameObject("Afternoon sun");
        var sun = lightObject.AddComponent<Light>();
        sun.type = LightType.Directional;
        sun.intensity = 1.25f;
        lightObject.transform.rotation = Quaternion.Euler(42f, -38f, 0f);
        RenderSettings.sun = sun;
        RenderSettings.ambientLight = new Color(.56f, .59f, .62f);

        var cameraObject = new GameObject("Main Camera");
        cameraObject.tag = "MainCamera";
        var camera = cameraObject.AddComponent<Camera>();
        camera.fieldOfView = 68f;
        camera.farClipPlane = 250f;
        cameraObject.transform.position = new Vector3(-.5f, 1.7f, -57f);
        cameraObject.transform.LookAt(new Vector3(0f, 3.2f, 60f));

        var start = new GameObject("Player start | 1.75 m scale");
        start.transform.position = new Vector3(0f, 0f, -57f);

        EditorSceneManager.SaveScene(scene, scenePath);
        Selection.activeGameObject = instance;
        // Open at a useful process-review angle in the Editor's Scene view.
        var sceneView = SceneView.lastActiveSceneView;
        if (sceneView != null)
        {
            sceneView.orthographic = false;
            sceneView.LookAt(new Vector3(0f, 3f, 8f),
                Quaternion.Euler(28f, 180f, 0f), 70f);
            sceneView.Repaint();
        }
        Debug.Log("Saved " + scenePath + ". Inspect materials and camera in your render pipeline.");
    }
}
