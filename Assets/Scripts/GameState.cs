using UnityEngine;

/// <summary>
/// Singleton that holds all global game state flags.
/// Access from anywhere via GameState.Instance.
/// </summary>
public class GameState : MonoBehaviour
{
    public static GameState Instance { get; private set; }

    [Header("Inventory / Progress")]
    public bool HasGuitar  = false;
    public bool OvenPower  = false;  // Generator charged in Pizza Shop
    public bool HasPizza   = false;
    public bool HasPick    = false;  // Recovered at end of Park

    [Header("Boss Fight")]
    public int  CatHits    = 0;      // Max 3 → triggers ending

    void Awake()
    {
        if (Instance != null && Instance != this) { Destroy(gameObject); return; }
        Instance = this;
        DontDestroyOnLoad(gameObject);
    }

    // ── Exposed methods for UnityEvents (Inspector) ──
    public void SetHasGuitar(bool value) { HasGuitar = value; }
    public void SetOvenPower(bool value) { OvenPower = value; }
    public void SetHasPizza(bool value)  { HasPizza = value; }
    public void SetHasPick(bool value)   { HasPick = value; }
    public void AddCatHit()              { CatHits++; }
}
