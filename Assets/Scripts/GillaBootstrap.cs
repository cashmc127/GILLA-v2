using UnityEngine;

public static class GillaBootstrap
{
    [RuntimeInitializeOnLoadMethod(RuntimeInitializeLoadType.AfterSceneLoad)]
    private static void CreateRuntimeWorld()
    {
        if (Object.FindFirstObjectByType<WaterparkWorldBuilder>() != null) return;

        GameObject world = new GameObject("GILLA Abandoned Waterpark");
        world.AddComponent<WaterparkWorldBuilder>();

        GameObject systems = new GameObject("GILLA Game Systems");
        systems.AddComponent<GameModeManager>();
        systems.AddComponent<ModeBootstrap>();
        systems.AddComponent<NetworkSessionController>();
        systems.AddComponent<GillaLiveEvent>();

        if (Camera.main == null)
        {
            GameObject cameraObject = new GameObject("Main Camera");
            cameraObject.tag = "MainCamera";
            cameraObject.transform.position = new Vector3(0f, 2f, -12f);
            cameraObject.transform.rotation = Quaternion.Euler(8f, 0f, 0f);
            cameraObject.AddComponent<Camera>();
            cameraObject.AddComponent<AudioListener>();
        }

        if (Object.FindFirstObjectByType<Light>() == null)
        {
            GameObject sun = new GameObject("Waterpark Sun");
            sun.transform.rotation = Quaternion.Euler(50f, -30f, 0f);
            Light light = sun.AddComponent<Light>();
            light.type = LightType.Directional;
            light.intensity = 1.1f;
        }
    }
}