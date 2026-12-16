
using UnityEngine;

public class GameModeManager : MonoBehaviour
{
    public enum GameMode
    {
        DontSplash,
        MonsterHunt,
        Sandbox,
        DeepMines
    }

    public GameMode currentMode = GameMode.DontSplash;

    public void SetMode(GameMode mode)
    {
        currentMode = mode;
        Debug.Log("GILLA Mode: " + mode);
    }

    public void DontSplash()
    {
        SetMode(GameMode.DontSplash);
    }

    public void MonsterHunt()
    {
        SetMode(GameMode.MonsterHunt);
    }

    public void Sandbox()
    {
        SetMode(GameMode.Sandbox);
    }

    public void DeepMines()
    {
        SetMode(GameMode.DeepMines);
    }
}
