using System.Collections.Generic;
using UnityEngine;

/// <summary>
/// Lightweight objectives for the two round-based GILLA modes.
/// Players must have the Player tag and a collider for trigger objectives.
/// </summary>
public class ModeObjectiveController : MonoBehaviour
{
    [Header("Round settings")]
    [SerializeField] private float dontSplashDuration = 120f;
    [SerializeField] private int crystalsRequired = 8;

    private GameModeManager modes;
    private readonly List<GameObject> crystals = new List<GameObject>();
    private float roundEndsAt;
    private int crystalsCollected;
    private bool survivalComplete;
    private bool roundActive;

    private void Start()
    {
        modes = FindFirstObjectByType<GameModeManager>();
        if (modes != null)
        {
            modes.ModeChanged += OnModeChanged;
            OnModeChanged(modes.CurrentMode);
        }
    }

    private void OnDestroy()
    {
        if (modes != null) modes.ModeChanged -= OnModeChanged;
        ClearCrystals();
    }

    private void Update()
    {
        if (roundActive && modes != null && modes.CurrentMode == GameModeManager.GameMode.DontSplash &&
            !survivalComplete && Time.time >= roundEndsAt)
        {
            survivalComplete = true;
            Debug.Log("GILLA: Don't Splash round survived!");
        }
    }

    private void OnModeChanged(GameModeManager.GameMode mode)
    {
        ClearCrystals();
        roundActive = false;
        survivalComplete = false;
        crystalsCollected = 0;

        if (mode == GameModeManager.GameMode.DontSplash)
        {
            roundActive = true;
            roundEndsAt = Time.time + dontSplashDuration;
            Debug.Log("GILLA: Don't Splash! Survive for " + dontSplashDuration + " seconds.");
        }
        else if (mode == GameModeManager.GameMode.DeepMines)
        {
            SpawnCrystals();
            Debug.Log("GILLA: Deep Mines objective started. Find " + crystalsRequired + " crystals.");
        }
    }

    private void SpawnCrystals()
    {
        Vector3[] positions =
        {
            new Vector3(-3.5f, 1f, -33f), new Vector3(3.5f, 1f, -35f),
            new Vector3(-2.5f, 1f, -39f), new Vector3(2.5f, 1f, -42f),
            new Vector3(-3.5f, 1f, -45f), new Vector3(3.5f, 1f, -47f),
            new Vector3(0f, 1.5f, -50f), new Vector3(0f, 1f, -37f)
        };

        for (int i = 0; i < crystalsRequired; i++)
        {
            GameObject crystal = GameObject.CreatePrimitive(PrimitiveType.Octahedron);
            crystal.name = "Deep Mines Crystal " + (i + 1);
            crystal.transform.position = positions[i % positions.Length];
            crystal.transform.localScale = Vector3.one * 0.65f;
            Collider collider = crystal.GetComponent<Collider>();
            collider.isTrigger = true;

            Renderer renderer = crystal.GetComponent<Renderer>();
            Material material = new Material(Shader.Find("Standard"));
            material.color = new Color(0.15f, 0.8f, 1f);
            material.EnableKeyword("_EMISSION");
            material.SetColor("_EmissionColor", new Color(0.05f, 0.35f, 0.8f));
            renderer.material = material;

            crystal.AddComponent<DeepMineCrystal>().Initialize(this);
            crystals.Add(crystal);
        }
    }

    public void CollectCrystal(GameObject crystal)
    {
        if (crystal == null || !crystals.Contains(crystal)) return;
        crystals.Remove(crystal);
        Destroy(crystal);
        crystalsCollected++;
        Debug.Log("GILLA Deep Mines crystals: " + crystalsCollected + "/" + crystalsRequired);
        if (crystalsCollected >= crystalsRequired)
            Debug.Log("GILLA: Deep Mines objective complete!");
    }

    private void ClearCrystals()
    {
        foreach (GameObject crystal in crystals)
            if (crystal != null) Destroy(crystal);
        crystals.Clear();
    }

    private void OnGUI()
    {
        if (modes == null) return;
        string status = null;

        if (modes.CurrentMode == GameModeManager.GameMode.DontSplash)
        {
            float remaining = survivalComplete ? 0f : Mathf.Max(0f, roundEndsAt - Time.time);
            status = survivalComplete ? "ROUND SURVIVED!" : "SURVIVE: " + Mathf.CeilToInt(remaining) + "s";
        }
        else if (modes.CurrentMode == GameModeManager.GameMode.DeepMines)
        {
            status = "CRYSTALS: " + crystalsCollected + "/" + crystalsRequired;
            if (crystalsCollected >= crystalsRequired) status += "  COMPLETE!";
        }

        if (!string.IsNullOrEmpty(status))
        {
            GUIStyle style = new GUIStyle(GUI.skin.label);
            style.fontSize = 24;
            style.fontStyle = FontStyle.Bold;
            style.normal.textColor = Color.white;
            GUI.Label(new Rect(20, 65, 500, 40), status, style);
        }
    }
}

public class DeepMineCrystal : MonoBehaviour
{
    private ModeObjectiveController owner;

    public void Initialize(ModeObjectiveController controller)
    {
        owner = controller;
    }

    private void Update()
    {
        transform.Rotate(0f, 70f * Time.deltaTime, 0f, Space.World);
    }

    private void OnTriggerEnter(Collider other)
    {
        if (other.CompareTag("Player") || other.GetComponentInParent<PlayerHealth>() != null)
            owner?.CollectCrystal(gameObject);
    }
}