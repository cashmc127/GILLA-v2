using UnityEngine;

public class ModeBootstrap : MonoBehaviour
{
    private GameModeManager modes;

    private void Start()
    {
        modes = FindFirstObjectByType<GameModeManager>();
    }

    public void LaunchMonsterHunt()
    {
        if (modes != null) modes.MonsterHunt();
        if (FindFirstObjectByType<MonsterSpawner>() == null)
            new GameObject("Monster Spawner").AddComponent<MonsterSpawner>();
    }

    public void LaunchDontSplash()
    {
        if (modes != null) modes.DontSplash();
    }

    public void LaunchSandbox()
    {
        if (modes != null) modes.Sandbox();
    }

    public void LaunchDeepMines()
    {
        if (modes != null) modes.DeepMines();
    }
}
