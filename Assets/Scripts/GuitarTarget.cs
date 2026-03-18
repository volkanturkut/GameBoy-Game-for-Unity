using UnityEngine;
using UnityEngine.Events;

/// <summary>
/// Attach to any object that reacts to being hit by a Music Note (B button).
///
/// Examples:
///   - Glass Jar (Scene 1): shatters → opens door
///   - Generator (Scene 3): powers up → OvenFixed = true
///   - Cat Bush (Scene 5): stuns cat
/// </summary>
public class GuitarTarget : MonoBehaviour
{
    [Header("On Hit")]
    public UnityEvent onHitByNote;         // wire up in Inspector per scene

    [Header("Destroy on Hit?")]
    public bool destroySelf = false;

    [Header("Set Game State Flag")]
    [Tooltip("Which GameState flag to set true on hit. Leave empty for none.")]
    public string setFlagOnHit = "";       // e.g. "OvenFixed"

    // Called by MusicNoteProjectile when it hits this object
    public void OnHitByNote()
    {
        // Set game state flag if specified
        if (!string.IsNullOrEmpty(setFlagOnHit) && GameState.Instance != null)
        {
            switch (setFlagOnHit)
            {
                case "OvenPower": GameState.Instance.OvenPower = true; break;
                case "HasPizza":  GameState.Instance.HasPizza  = true; break;
                case "HasPick":   GameState.Instance.HasPick   = true; break;
            }
        }

        onHitByNote.Invoke();

        if (destroySelf)
            Destroy(gameObject);
    }

    void OnDrawGizmos()
    {
        Gizmos.color = Color.cyan;
        Gizmos.DrawWireSphere(transform.position, 0.3f);
    }
}
