using UnityEngine;
using UnityEngine.Events;

/// <summary>
/// Attach to any object Cagla can interact with via the A button.
/// The player must be adjacent and facing the object.
///
/// Examples: Guitar Stand, Generator, Writer's Block, Chef, Boyfriend, Desk tablet.
/// </summary>
public class Interactable : MonoBehaviour
{
    [Header("Dialogue / Description")]
    [TextArea] public string dialogue = "...";

    [Header("Condition (optional)")]
    [Tooltip("Leave empty for no condition.")]
    public string requiredFlag = "";   // e.g. "HasGuitar", "HasPizza"

    [TextArea]
    public string lockedDialogue = "I'm not ready for this yet.";

    [Header("On Interact")]
    public UnityEvent onInteract;      // wire up in Inspector
    [Tooltip("If true, this GameObject will be disabled after a successful interaction.")]
    public bool disableOnInteract = false;

    // Called by PlayerController when A is pressed facing this object
    public void Interact()
    {
        if (!string.IsNullOrEmpty(requiredFlag) && !GetFlag(requiredFlag))
        {
            DialogueUI.Show(lockedDialogue);
            return;
        }

        DialogueUI.Show(dialogue);
        onInteract.Invoke();

        if (disableOnInteract)
        {
            gameObject.SetActive(false);
        }
    }

    private bool GetFlag(string flag)
    {
        if (GameState.Instance == null) return false;
        return flag switch
        {
            "HasGuitar" => GameState.Instance.HasGuitar,
            "OvenPower" => GameState.Instance.OvenPower,
            "HasPizza"  => GameState.Instance.HasPizza,
            "HasPick"   => GameState.Instance.HasPick,
            _           => false
        };
    }

    // Draw a small indicator gizmo so we can see the object in the editor
    void OnDrawGizmos()
    {
        Gizmos.color = Color.yellow;
        Gizmos.DrawWireCube(transform.position, Vector3.one * 0.5f);
    }
}
