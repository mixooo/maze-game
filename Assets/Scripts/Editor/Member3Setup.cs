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

        // The moving walls come from Member 2's Maze prefab (SlidingWall script).

        EditorSceneManager.MarkSceneDirty(cam.gameObject.scene);
        EditorSceneManager.SaveOpenScenes();
        Debug.Log("Member 3 features added. Press Play.");
    }
}
