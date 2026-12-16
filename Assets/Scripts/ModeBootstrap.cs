using UnityEngine;

public class ModeBootstrap : MonoBehaviour
{
    private GameModeManager modes;
    private MonsterSpawner monsterSpawner;\n    private ModeObjectiveController objectives;

    private void Start()
    {
        modes = FindFirstObjectByType<GameModeManager>();
        if (modes == null) return;

        objectives = gameObject.AddComponent<ModeObjectiveController>();\n        modes.ModeChanged += ApplyMode;
        ApplyMode(modes.CurrentMode);
    }

    private void OnDestroy()
    {
        if (modes != null) modes.ModeChanged -= ApplyMode;
    }

    private void ApplyMode(GameModeManager.GameMode mode)
    {
        if (mode == GameModeManager.GameMode.MonsterHunt)
        {
            if (monsterSpawner == null)
                monsterSpawner = new GameObject("GILLA Monster Hunt Spawner").AddComponent<MonsterSpawner>();
            monsterSpawner.enabled = true;
        }
        else if (monsterSpawner != null)
        {
            monsterSpawner.ClearMonsters();
            monsterSpawner.enabled = false;
        }

        Debug.Log("GILLA gameplay mode active: " + mode);
    }

    public void LaunchMonsterHunt() => modes?.SetMode(GameModeManager.GameMode.MonsterHunt);
    public void LaunchDontSplash() => modes?.SetMode(GameModeManager.GameMode.DontSplash);
    public void LaunchSandbox() => modes?.SetMode(GameModeManager.GameMode.Sandbox);
    public void LaunchDeepMines() => modes?.SetMode(GameModeManager.GameMode.DeepMines);
}