// Editor-only helper. It is not part of the game and is never built.
//
// A fresh download opens on an empty "Untitled" scene. This script opens the
// Peggle scene instead, once per Unity session, but only when nothing else is
// open: no saved scene, no unsaved changes. A scene you opened yourself is
// never replaced.

using UnityEditor;
using UnityEditor.SceneManagement;
using UnityEngine;
using UnityEngine.SceneManagement;

[InitializeOnLoad]
static class OpenGameSceneOnFirstLoad
{
    const string GameScenePath = "Assets/Scenes/Peggle_Prototype_01.unity";
    const string CheckedThisSessionKey = "PeggleTemplate.OpenGameSceneChecked";

    static OpenGameSceneOnFirstLoad()
    {
        if (SessionState.GetBool(CheckedThisSessionKey, false)) return;
        EditorApplication.delayCall += OpenGameSceneIfUntitled;
    }

    static void OpenGameSceneIfUntitled()
    {
        if (Application.isBatchMode || EditorApplication.isPlayingOrWillChangePlaymode) return;

        // The scene may still be importing on the very first open. Try again after the next reload.
        if (AssetDatabase.LoadAssetAtPath<SceneAsset>(GameScenePath) == null) return;

        SessionState.SetBool(CheckedThisSessionKey, true);

        if (SceneManager.sceneCount != 1) return;
        Scene activeScene = SceneManager.GetActiveScene();
        bool sceneIsUntitledAndUntouched = string.IsNullOrEmpty(activeScene.path) && !activeScene.isDirty;
        if (!sceneIsUntitledAndUntouched) return;

        EditorSceneManager.OpenScene(GameScenePath);
    }
}
