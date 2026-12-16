using UnityEngine;

public class ModePortal : MonoBehaviour
{
    [SerializeField] private GameModeManager.GameMode mode;
    private string portalLabel;

    public void SetLabel(string value) { portalLabel = value; }\n    public void SetMode(GameModeManager.GameMode value) { mode = value; }

    private void OnTriggerEnter(Collider other)
    {
        if (!other.CompareTag("Player")) return;
        var manager = FindFirstObjectByType<GameModeManager>();
        if (manager != null) manager.SetMode(mode);
        Debug.Log("Entered GILLA portal: " + portalLabel);
    }
}
