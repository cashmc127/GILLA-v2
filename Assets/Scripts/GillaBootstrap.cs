using UnityEngine;

public static class GillaBootstrap
{
    [RuntimeInitializeOnLoadMethod(RuntimeInitializeLoadType.AfterSceneLoad)]
    private static void CreateRuntimeWorld()
    {
        if (Object.FindFirstObjectByType<WaterparkWorldBuilder>() != null) return;

        var world = new GameObject("GILLA Abandoned Waterpark");
        world.AddComponent<WaterparkWorldBuilder>();

        var systems = new GameObject("GILLA Game Systems");
        systems.AddComponent<GameModeManager>();
        systems.AddComponent<NetworkSessionController>();

        if (Camera.main == null)
        {
            var cameraObject = new GameObject("Main Camera");
            cameraObject.tag = "MainCamera";
            cameraObject.transform.position = new Vector3(0, 2, -12);
            cameraObject.transform.rotation = Quaternion.Euler(8, 0, 0);
            cameraObject.AddComponent<Camera>();
            cameraObject.AddComponent<AudioListener>();
        }

        if (Object.FindFirstObjectByType<Light>() == null)
        {
            var sun = new GameObject("Waterpark Sun");
            sun.transform.rotation = Quaternion.Euler(50, -30, 0);
            sun.AddComponent<Light>().type = LightType.Directional;
        }
    }
}
