using UnityEngine;

/// <summary>
/// Code-driven frame animation for Cagla.
/// Attach alongside PlayerController on the Player GameObject.
/// 
/// Setup:
///   1. Select player.png → Sprite Mode: Multiple → Sprite Editor
///   2. Slice by pixel size (e.g. 16x16 or 16x32)
///   3. Apply → drag the individual sliced sprites into the arrays below
///   4. Left is automatically flipped from the Side arrays
/// </summary>
[RequireComponent(typeof(SpriteRenderer))]
[RequireComponent(typeof(PlayerController))]
public class PlayerAnimator : MonoBehaviour
{
    [Header("Walk Down  (2-4 frames)")]
    public Sprite[] walkDown;

    [Header("Walk Up    (2-4 frames)")]
    public Sprite[] walkUp;

    [Header("Walk Side/Right  (2-4 frames — left is auto-flipped)")]
    public Sprite[] walkSide;

    [Header("Animation Speed")]
    [SerializeField] private float fps = 6f;

    // ── Cached idle arrays (first frame of each walk) ─────────────────────────
    private Sprite[] _idleDown;
    private Sprite[] _idleUp;
    private Sprite[] _idleSide;

    // ── State ─────────────────────────────────────────────────────────────────
    private SpriteRenderer   _sr;
    private PlayerController _pc;
    private Sprite[]         _currentAnim;
    private int              _frame;
    private float            _timer;

    // ── Lifecycle ─────────────────────────────────────────────────────────────

    void Awake()
    {
        _sr = GetComponent<SpriteRenderer>();
        _pc = GetComponent<PlayerController>();

        // Build single-frame idle arrays from first walk frame
        _idleDown = FirstFrame(walkDown);
        _idleUp   = FirstFrame(walkUp);
        _idleSide = FirstFrame(walkSide);
    }

    void Update()
    {
        Sprite[] target = ChooseAnimation();

        // Reset frame counter when animation changes
        if (target != _currentAnim)
        {
            _currentAnim = target;
            _frame = 0;
            _timer = 0f;
        }

        if (_currentAnim == null || _currentAnim.Length == 0) return;

        // Advance frame timer
        _timer += Time.deltaTime;
        float frameDuration = 1f / Mathf.Max(fps, 1f);
        if (_timer >= frameDuration)
        {
            _timer -= frameDuration;
            _frame  = (_frame + 1) % _currentAnim.Length;
        }

        _sr.sprite = _currentAnim[_frame];

        // Flip sprite horizontally when moving/facing left
        _sr.flipX = (_pc.Facing.x < -0.01f);
    }

    // ── Animation Selection ───────────────────────────────────────────────────

    private Sprite[] ChooseAnimation()
    {
        Vector2 facing  = _pc.Facing;
        bool    moving  = _pc.IsMoving;

        if (facing.y < -0.01f)  // facing DOWN
            return moving ? walkDown : _idleDown;

        if (facing.y >  0.01f)  // facing UP
            return moving ? walkUp   : _idleUp;

        // facing LEFT or RIGHT
        return moving ? walkSide : _idleSide;
    }

    // ── Helpers ───────────────────────────────────────────────────────────────

    private static Sprite[] FirstFrame(Sprite[] arr)
    {
        if (arr == null || arr.Length == 0) return arr;
        return new Sprite[] { arr[0] };
    }
}
