using UnityEditor;
using UnityEditor.SceneManagement;
using UnityEngine;

// One click: Maze Game > 4. Add Member 3 Features
public static class Member3Setup
{
    [MenuItem("Maze Game/4. Add Member 3 Features")]
    static void Add()
    {
        var player = Object.FindFirstObjectByType<PlayerController>();
        var goal = Object.FindFirstObjectByType<GoalTrigger>();
        var cam = Camera.main;
        if (player == null || goal == null || cam == null)
        {
            EditorUtility.DisplayDialog("Open Level1 first",
                "Open Assets/Scenes/Level1, then run this again.", "OK");
            return;
        }

        var orbit = cam.GetComponent<OrbitCamera>();
        if (orbit == null) orbit = cam.gameObject.AddComponent<OrbitCamera>();
        orbit.target = player.transform;
        cam.orthographic = false;
        EditorUtility.SetDirty(orbit);

        if (goal.GetComponent<TargetAnimation>() == null)
            goal.gameObject.AddComponent<TargetAnimation>();

        if (Object.FindFirstObjectByType<SlidingWall>() == null)
        {
            var wall = GameObject.CreatePrimitive(PrimitiveType.Cube);
            wall.name = "Sliding Wall";
            wall.transform.position = new Vector3(14f, 0.8f, -1.5f);
            wall.transform.localScale = new Vector3(0.6f, 1.6f, 1f);
            var mat = new Material(Shader.Find("Universal Render Pipeline/Lit"));
            mat.color = new Color(1f, 0.55f, 0.1f);
            AssetDatabase.CreateAsset(mat, "Assets/SlidingWall.mat");
            wall.GetComponent<Renderer>().sharedMaterial = mat;
            wall.AddComponent<SlidingWall>().moveOffset = new Vector3(0f, 0f, -1f);
        }

        EditorSceneManager.MarkSceneDirty(cam.gameObject.scene);
        EditorSceneManager.SaveOpenScenes();
        Debug.Log("Member 3 features added. Press Play.");
    }
}
