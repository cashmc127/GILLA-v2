using UnityEngine;

public class WaterparkWorldBuilder : MonoBehaviour
{
    [Header("World size")]
    [SerializeField] private float groundSize = 90f;
    [SerializeField] private Material groundMaterial;
    [SerializeField] private Material waterMaterial;
    [SerializeField] private Material wallMaterial;

    private Material concrete;
    private Material fadedBlue;
    private Material rust;
    private Material grass;

    private void Start() => BuildWorld();

    [ContextMenu("Build Waterpark")]
    public void BuildWorld()
    {
        if (transform.childCount > 0) return;

        concrete = MakeMaterial(new Color(0.34f, 0.36f, 0.32f));
        fadedBlue = MakeMaterial(new Color(0.10f, 0.38f, 0.48f));
        rust = MakeMaterial(new Color(0.32f, 0.17f, 0.11f));
        grass = MakeMaterial(new Color(0.20f, 0.28f, 0.13f));

        MakeCube("Main Island", new Vector3(0, -0.5f, 0), new Vector3(groundSize, 1, groundSize), groundMaterial != null ? groundMaterial : grass);
        MakeCube("North Boundary", new Vector3(0, 4, 46), new Vector3(groundSize, 9, 1), wallMaterial != null ? wallMaterial : concrete);
        MakeCube("South Boundary", new Vector3(0, 4, -46), new Vector3(groundSize, 9, 1), wallMaterial != null ? wallMaterial : concrete);
        MakeCube("East Boundary", new Vector3(46, 4, 0), new Vector3(1, 9, groundSize), wallMaterial != null ? wallMaterial : concrete);
        MakeCube("West Boundary", new Vector3(-46, 4, 0), new Vector3(1, 9, groundSize), wallMaterial != null ? wallMaterial : concrete);

        // Empty wave pool and cracked concrete deck.
        MakeCube("Wave Pool Water", new Vector3(0, 0.05f, 5), new Vector3(25, 0.15f, 18), waterMaterial != null ? waterMaterial : fadedBlue, true);
        MakeCube("Pool Deck North", new Vector3(0, 0.2f, 15), new Vector3(28, 0.4f, 2), concrete);
        MakeCube("Pool Deck South", new Vector3(0, 0.2f, -5), new Vector3(28, 0.4f, 2), concrete);
        MakeCube("Pool Deck East", new Vector3(13.5f, 0.2f, 5), new Vector3(2, 0.4f, 22), concrete);
        MakeCube("Pool Deck West", new Vector3(-13.5f, 0.2f, 5), new Vector3(2, 0.4f, 22), concrete);

        // Broken slides, tower and scattered abandoned structures.
        MakeRamp("Broken Slide A", new Vector3(-24, 5, 12), new Vector3(5, 1, 22), 18);
        MakeRamp("Broken Slide B", new Vector3(24, 7, 14), new Vector3(5, 1, 26), -22);
        MakeCube("Lifeguard Tower", new Vector3(-31, 3, -20), new Vector3(5, 6, 5), rust);
        MakeCube("Tower Platform", new Vector3(-31, 6.3f, -20), new Vector3(9, 0.5f, 9), concrete);
        MakeCube("Ticket Booth", new Vector3(0, 2, 34), new Vector3(9, 4, 5), rust);
        MakeCube("Collapsed Wall", new Vector3(18, 1, -12), new Vector3(12, 2, 1), concrete);
        MakeCube("Maintenance Shed", new Vector3(-33, 2, 4), new Vector3(8, 4, 7), rust);

        // Deep Mines entrance and tunnel.
        MakeCube("Mine Entrance", new Vector3(0, 1, -30), new Vector3(12, 4, 2), rust);
        MakeCube("Mine Floor", new Vector3(0, -0.1f, -39), new Vector3(12, 0.5f, 20), concrete);
        MakeCube("Mine Left Wall", new Vector3(-6, 2, -39), new Vector3(1, 5, 20), rust);
        MakeCube("Mine Right Wall", new Vector3(6, 2, -39), new Vector3(1, 5, 20), rust);
        MakeCube("Mine Roof", new Vector3(0, 4.5f, -39), new Vector3(12, 1, 20), rust);

        MakeMarker("DONT SPLASH", new Vector3(-32, 1, 28), new Color(0.1f, 0.7f, 1f), GameModeManager.GameMode.DontSplash);
        MakeMarker("MONSTER HUNT", new Vector3(32, 1, 28), new Color(0.8f, 0.1f, 0.1f), GameModeManager.GameMode.MonsterHunt);
        MakeMarker("SANDBOX", new Vector3(32, 1, -25), new Color(0.2f, 0.9f, 0.3f), GameModeManager.GameMode.Sandbox);
        MakeMarker("DEEP MINES", new Vector3(0, 1, -28), new Color(0.5f, 0.4f, 0.3f), GameModeManager.GameMode.DeepMines);
    }

    private Material MakeMaterial(Color color)
    {
        Shader shader = Shader.Find("Universal Render Pipeline/Lit");
        if (shader == null) shader = Shader.Find("Standard");
        var material = new Material(shader);
        material.color = color;
        return material;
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
            obj.GetComponent<Collider>().isTrigger = true;
            obj.AddComponent<WaterHazard>();
        }
        return obj;
    }

    private void MakeRamp(string objectName, Vector3 position, Vector3 scale, float angle)
    {
        var ramp = MakeCube(objectName, position, scale, fadedBlue);
        ramp.transform.rotation = Quaternion.Euler(angle, 0, 0);
    }

    private void MakeMarker(string label, Vector3 position, Color color, GameModeManager.GameMode mode)
    {
        var marker = GameObject.CreatePrimitive(PrimitiveType.Cylinder);
        marker.name = label + " Mode Marker";
        marker.transform.SetParent(transform);
        marker.transform.position = position;
        marker.transform.localScale = new Vector3(2.5f, 0.15f, 2.5f);
        marker.GetComponent<Renderer>().material = MakeMaterial(color);
        marker.GetComponent<Collider>().isTrigger = true;
        var portal = marker.AddComponent<ModePortal>();
        portal.SetLabel(label);
        portal.SetMode(mode);
    }
}