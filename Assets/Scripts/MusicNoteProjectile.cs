using UnityEngine;

/// <summary>
/// The Music Note projectile fired when Cagla presses B.
/// Travels in the direction Cagla was facing, auto-destroys on hit or range.
///
/// Setup:
///   1. Create a small sprite GameObject, add this component.
///   2. Add a Trigger Collider2D (set Is Trigger = true).
///   3. Save as a Prefab in Assets/Prefabs/MusicNote.prefab.
///   4. Assign the prefab to PlayerController.musicNotePrefab.
/// </summary>
[RequireComponent(typeof(Rigidbody2D))]
[RequireComponent(typeof(Collider2D))]
public class MusicNoteProjectile : MonoBehaviour
{
    [SerializeField] private float speed     = 6f;
    [SerializeField] private float maxRange  = 4f;   // Unity units (≈ 32 pixels at PPU 8)

    [Header("Rotation Angles")]
    [Tooltip("Change these if your sprite faces a different default direction")]
    [SerializeField] private float rightAngle = 0f;
    [SerializeField] private float upAngle    = 90f;
    [SerializeField] private float leftAngle  = 180f;
    [SerializeField] private float downAngle  = 270f;

    private Vector2 _direction;
    private Vector2 _origin;

    /// <summary>Called by PlayerController right after Instantiate.</summary>
    public void Launch(Vector2 direction)
    {
        _direction = direction.normalized;
        _origin    = transform.position;

        var rb = GetComponent<Rigidbody2D>();
        rb.gravityScale = 0;
        rb.velocity = _direction * speed;

        // Rotate sprite based on direction
        float angle = rightAngle;
        if (direction.y > 0.5f)       angle = upAngle;
        else if (direction.y < -0.5f) angle = downAngle;
        else if (direction.x < -0.5f) angle = leftAngle;

        transform.rotation = Quaternion.Euler(0, 0, angle);
    }

    void Update()
    {
        if (Vector2.Distance(_origin, transform.position) >= maxRange)
            Destroy(gameObject);
    }

    void OnTriggerEnter2D(Collider2D other)
    {
        // Notify any GuitarTarget on the hit object
        var target = other.GetComponent<GuitarTarget>();
        if (target != null)
        {
            target.OnHitByNote();
            Destroy(gameObject);
            return;
        }

        // Destroy on any solid collision (walls etc.) — ignore the player layer
        if (!other.isTrigger && !other.CompareTag("Player"))
            Destroy(gameObject);
    }
}
