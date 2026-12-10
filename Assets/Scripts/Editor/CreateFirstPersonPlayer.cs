#if UNITY_EDITOR
using UnityEditor;
using UnityEngine;

public static class CreateFirstPersonPlayer
{
    [MenuItem("Cafe/Create First Person Player")]
    public static void Create()
    {
        var player = new GameObject("FirstPersonPlayer");
        player.tag = "Player";
        var cc = player.AddComponent<CharacterController>();
        cc.height = 1.8f; cc.radius = 0.3f; cc.center = new Vector3(0, 0.9f, 0);
        cc.stepOffset = 0.3f; cc.skinWidth = 0.05f;

        var pivot = new GameObject("CameraPivot");
        pivot.transform.SetParent(player.transform, false);
        pivot.transform.localPosition = new Vector3(0, 1.6f, 0);

        var camGo = new GameObject("PlayerCamera");
        camGo.tag = "MainCamera";
        camGo.transform.SetParent(pivot.transform, false);
        camGo.AddComponent<Camera>().nearClipPlane = 0.05f;
        camGo.AddComponent<AudioListener>();

        var fpc = player.AddComponent<FirstPersonController>();
        fpc.cameraPivot = pivot.transform;

        // Disable any other main camera so only the player's is active
        foreach (var c in Object.FindObjectsByType<Camera>(FindObjectsSortMode.None))
            if (c.gameObject != camGo && c.CompareTag("MainCamera")) c.gameObject.SetActive(false);

        System.IO.Directory.CreateDirectory("Assets/Prefabs");
        var prefab = PrefabUtility.SaveAsPrefabAssetAndConnect(player, "Assets/Prefabs/FirstPersonPlayer.prefab", InteractionMode.UserAction);
        Selection.activeObject = prefab;
        Debug.Log("Created Assets/Prefabs/FirstPersonPlayer.prefab and placed it in the scene. Move it to a spawn point.");
    }
}
#endif
