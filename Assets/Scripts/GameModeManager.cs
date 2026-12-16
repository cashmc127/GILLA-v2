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

    [SerializeField] private GameMode startingMode = GameMode.DontSplash;
    public GameMode CurrentMode { get; private set; }

    private void Awake()
    {
        SetMode(startingMode);
    }

    public void SetMode(GameMode mode)
    {
        CurrentMode = mode;
        Debug.Log("GILLA mode: " + CurrentMode);
    }

    public void DontSplash() => SetMode(GameMode.DontSplash);
    public void MonsterHunt() => SetMode(GameMode.MonsterHunt);
    public void Sandbox() => SetMode(GameMode.Sandbox);
    public void DeepMines() => SetMode(GameMode.DeepMines);
}
