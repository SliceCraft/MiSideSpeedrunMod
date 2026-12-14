using BepInEx.Unity.IL2CPP;
using Il2CppInterop.Runtime;
using UnityEngine;
using UnityEngine.Playables;
using UnityEngine.SceneManagement;
using UnityEngine.UI;

namespace SpeedrunMod.Utils;

public class VersionTextInLoadingScene
{
    public static void OnSceneLoad(Scene scene)
    {
        if (scene.name != "SceneLoading")
        {
            return;
        }

        Plugin.Log.LogInfo("Loading version text");

        var rootObjects = Resources.FindObjectsOfTypeAll(Il2CppType.Of<SceneLoading_Preloading>());
        GameObject canvasObject = null;
        foreach (var root in rootObjects)
        {
            var sceneLoading = root.TryCast<SceneLoading_Preloading>();
            if (sceneLoading && sceneLoading.gameObject.scene.IsValid())
            {
                canvasObject = sceneLoading.gameObject;
                break;
            }
        }

        if (canvasObject == null)
        {
            Plugin.Log.LogError("Unable to find canvas, can't add version text to loading screen");
            return;
        }

        GameObject loadingObject = canvasObject.transform.Find("Loading")?.gameObject;
        GameObject loadingText = loadingObject?.transform.Find("TextLoading")?.gameObject;

        if (loadingText == null)
        {
            Plugin.Log.LogError("Unable to find loading text, can't add version text to loading screen");
            return;
        }

        GameObject textClone = Object.Instantiate(loadingText, loadingObject.transform);
        Object.Destroy(textClone.GetComponent<Localization_UIText>());
        textClone.GetComponent<Text>().text = $"SPEEDRUN MOD VERSION {VersionChecker.CurrentVersion}";
        Vector3 position = textClone.transform.position;
        position.y += 30;
        textClone.transform.position = position;
    }
}