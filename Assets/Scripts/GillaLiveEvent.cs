using System;
using UnityEngine;

/// <summary>
/// GILLA limited-time launch event. Schedule is stored in UTC so every player
/// receives the same event window. Device clock is used until online time is added.
/// </summary>
public class GillaLiveEvent : MonoBehaviour
{
    public static readonly DateTime EventStartUtc = new DateTime(2027, 1, 16, 20, 0, 0, DateTimeKind.Utc);
    public static readonly DateTime EventEndUtc = EventStartUtc.AddHours(2);

    public static GillaLiveEvent Instance { get; private set; }
    public bool IsLive { get; private set; }
    public TimeSpan TimeUntilStart => EventStartUtc - DateTime.UtcNow;

    private GameObject eventBeacon;
    private GameObject eventBoss;

    private void Awake()
    {
        if (Instance != null && Instance != this) { Destroy(gameObject); return; }
        Instance = this;
        DontDestroyOnLoad(gameObject);
    }

    private void Update()
    {
        DateTime now = DateTime.UtcNow;
        bool shouldBeLive = now >= EventStartUtc && now < EventEndUtc;
        if (shouldBeLive && !IsLive) BeginEvent();
        else if (!shouldBeLive && IsLive) EndEvent();

        if (eventBeacon == null && !IsLive) CreateBeacon();
    }

    private void CreateBeacon()
    {
        eventBeacon = GameObject.CreatePrimitive(PrimitiveType.Cylinder);
        eventBeacon.name = "WATERPARK AFTER DARK Event Beacon";
        eventBeacon.transform.position = new Vector3(0, 1.5f, 22);
        eventBeacon.transform.localScale = new Vector3(3, 1.5f, 3);
        var renderer = eventBeacon.GetComponent<Renderer>();
        var material = new Material(Shader.Find("Standard"));
        material.color = new Color(0.08f, 0.55f, 0.8f);
        renderer.material = material;
        var lightObject = new GameObject("Event Beacon Glow");
        lightObject.transform.SetParent(eventBeacon.transform, false);
        var light = lightObject.AddComponent<Light>();
        light.type = LightType.Point;
        light.range = 14;
        light.intensity = 3;
        light.color = new Color(0.1f, 0.7f, 1f);
    }

    private void BeginEvent()
    {
        IsLive = true;
        if (eventBeacon != null) Destroy(eventBeacon);
        eventBoss = GameObject.CreatePrimitive(PrimitiveType.Sphere);
        eventBoss.name = "AFTER DARK Water Monster";
        eventBoss.transform.position = new Vector3(0, 2, 8);
        eventBoss.transform.localScale = new Vector3(3.5f, 4f, 3.5f);
        var renderer = eventBoss.GetComponent<Renderer>();
        var material = new Material(Shader.Find("Standard"));
        material.color = new Color(0.12f, 0.025f, 0.18f);
        material.EnableKeyword("_EMISSION");
        material.SetColor("_EmissionColor", new Color(0.15f, 0.02f, 0.3f));
        renderer.material = material;
        Debug.Log("GILLA EVENT LIVE: WATERPARK AFTER DARK");
    }

    private void EndEvent()
    {
        IsLive = false;
        if (eventBoss != null) Destroy(eventBoss);
        eventBoss = null;
        Debug.Log("GILLA EVENT ENDED: WATERPARK AFTER DARK");
    }

    private void OnGUI()
    {
        string message;
        if (IsLive) message = "WATERPARK AFTER DARK IS LIVE";
        else if (DateTime.UtcNow < EventStartUtc)
        {
            TimeSpan left = EventStartUtc - DateTime.UtcNow;
            message = $"WATERPARK AFTER DARK  {left.Days}d {left.Hours}h {left.Minutes}m";
        }
        else message = "WATERPARK AFTER DARK EVENT COMPLETE";

        GUIStyle style = new GUIStyle(GUI.skin.label);
        style.fontSize = 22;
        style.fontStyle = FontStyle.Bold;
        style.normal.textColor = Color.white;
        GUI.Label(new Rect(20, 20, 650, 40), message, style);
    }
}
