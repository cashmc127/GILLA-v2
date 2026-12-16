using System;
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

    public event Action<GameMode> ModeChanged;

    private void Awake()
    {
        CurrentMode = startingMode;
    }

    private void Start()
    {
        ModeChanged?.Invoke(CurrentMode);
    }

    public void SetMode(GameMode mode)
    {
        if (CurrentMode == mode) return;
        CurrentMode = mode;
        Debug.Log("GILLA mode: " + CurrentMode);
        ModeChanged?.Invoke(CurrentMode);
    }

    public void DontSplash() => SetMode(GameMode.DontSplash);
    public void MonsterHunt() => SetMode(GameMode.MonsterHunt);
    public void Sandbox() => SetMode(GameMode.Sandbox);
    public void DeepMines() => SetMode(GameMode.DeepMines);
}