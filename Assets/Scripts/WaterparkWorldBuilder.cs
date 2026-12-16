using UnityEngine;

public class WaterparkWorldBuilder : MonoBehaviour
{
    [Header("World size")]
    [SerializeField] private float groundSize = 90f;
    [SerializeField] private Material groundMaterial;
    [SerializeField] private Material waterMaterial;
    [SerializeField] private Material wallMaterial;

    private void Start()
    {
        BuildWorld();
    }

    [ContextMenu("Build Waterpark")]
    public void BuildWorld()
    {
        if (transform.childCount > 0) return;

        MakeCube("Main Island", new Vector3(0, -0.5f, 0), new Vector3(groundSize, 1, groundSize), groundMaterial);
        MakeCube("North Boundary", new Vector3(0, 4, 46), new Vector3(groundSize, 9, 1), wallMaterial);
        MakeCube("South Boundary", new Vector3(0, 4, -46), new Vector3(groundSize, 9, 1), wallMaterial);
        MakeCube("East Boundary", new Vector3(46, 4, 0), new Vector3(1, 9, groundSize), wallMaterial);
        MakeCube("West Boundary", new Vector3(-46, 4, 0), new Vector3(1, 9, groundSize), wallMaterial);

        // Central abandoned wave pool
        MakeCube("Wave Pool Water", new Vector3(0, 0.05f, 5), new Vector3(25, 0.15f, 18), waterMaterial, true);
        MakeCube("Pool Deck North", new Vector3(0, 0.2f, 15), new Vector3(28, 0.4f, 2), null);
        MakeCube("Pool Deck South", new Vector3(0, 0.2f, -5), new Vector3(28, 0.4f, 2), null);
        MakeCube("Pool Deck East", new Vector3(13.5f, 0.2f, 5), new Vector3(2, 0.4f, 22), null);
        MakeCube("Pool Deck West", new Vector3(-13.5f, 0.2f, 5), new Vector3(2, 0.4f, 22), null);

        // Slides and lifeguard tower
        MakeRamp("Broken Slide A", new Vector3(-24, 5, 12), new Vector3(5, 1, 22), 18);
        MakeRamp("Broken Slide B", new Vector3(24, 7, 14), new Vector3(5, 1, 26), -22);
        MakeCube("Lifeguard Tower", new Vector3(-31, 3, -20), new Vector3(5, 6, 5), null);
        MakeCube("Tower Platform", new Vector3(-31, 6.3f, -20), new Vector3(9, 0.5f, 9), null);

        // Deep Mines entrance and tunnel
        MakeCube("Mine Entrance", new Vector3(0, 1, -30), new Vector3(12, 4, 2), wallMaterial);
        MakeCube("Mine Floor", new Vector3(0, -0.1f, -39), new Vector3(12, 0.5f, 20), null);
        MakeCube("Mine Left Wall", new Vector3(-6, 2, -39), new Vector3(1, 5, 20), wallMaterial);
        MakeCube("Mine Right Wall", new Vector3(6, 2, -39), new Vector3(1, 5, 20), wallMaterial);
        MakeCube("Mine Roof", new Vector3(0, 4.5f, -39), new Vector3(12, 1, 20), wallMaterial);

        // Mode markers
        MakeMarker("DONT SPLASH", new Vector3(-32, 1, 28), new Color(0.1f, 0.7f, 1f), GameModeManager.GameMode.DontSplash);
        MakeMarker("MONSTER HUNT", new Vector3(32, 1, 28), new Color(0.8f, 0.1f, 0.1f), GameModeManager.GameMode.MonsterHunt);
        MakeMarker("SANDBOX", new Vector3(32, 1, -25), new Color(0.2f, 0.9f, 0.3f), GameModeManager.GameMode.Sandbox);
        MakeMarker("DEEP MINES", new Vector3(0, 1, -28), new Color(0.5f, 0.4f, 0.3f), GameModeManager.GameMode.DeepMines);
    }

    private GameObject MakeCube(string objectName, Vector3 position, Vector3 scale, Material material, bool trigger = false)
    {
        var obj = GameObject.CreatePrimitive(PrimitiveType.Cube);
        obj.name = objectName;
        obj.transform.SetParent(transform);
        obj.transform.position = position;
        obj.transform.localScale = scale;
        if (material != null) obj.GetComponent<Renderer>().material = material;
        if (trigger)
        {
            var collider = obj.GetComponent<Collider>();
            collider.isTrigger = true;
            var hazard = obj.AddComponent<WaterHazard>();
        }
        return obj;
    }

    private void MakeRamp(string objectName, Vector3 position, Vector3 scale, float angle)
    {
        var ramp = MakeCube(objectName, position, scale, null);
        ramp.transform.rotation = Quaternion.Euler(angle, 0, 0);
    }

    private void MakeMarker(string label, Vector3 position, Color color, GameModeManager.GameMode mode)
    {
        var marker = GameObject.CreatePrimitive(PrimitiveType.Cylinder);
        marker.name = label + " Mode Marker";
        marker.transform.SetParent(transform);
        marker.transform.position = position;
        marker.transform.localScale = new Vector3(2.5f, 0.15f, 2.5f);
        marker.GetComponent<Renderer>().material.color = color;
        marker.GetComponent<Collider>().isTrigger = true;
        var portal = marker.AddComponent<ModePortal>();
        portal.SetLabel(label);\n        portal.SetMode(mode);
    }
}
