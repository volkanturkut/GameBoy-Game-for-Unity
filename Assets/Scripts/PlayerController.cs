using UnityEngine;
using UnityEngine.InputSystem;

[RequireComponent(typeof(Rigidbody2D))]
public class PlayerController : MonoBehaviour
{
    [Header("Movement")]
    [SerializeField] private float moveSpeed = 4f;

    [Header("Guitar")]
    [SerializeField] private GameObject musicNotePrefab;
    [SerializeField] private float      shootCooldown = 0.3f;

    [Header("Interaction")]
    [SerializeField] private float interactRange = 1.0f;

    // Exposed for PlayerAnimator
    public Vector2 Facing   => _facing;
    public bool    IsMoving => _moveInput != Vector2.zero || _forcedMoving;

    // For scripts that take control (cutscenes, map screen)
    public void SetFacing(Vector2 f) { _facing = f; }
    public void SetForcedMoving(bool m) { _forcedMoving = m; }

    private Rigidbody2D     _rb;
    private GameBoyControls _controls;

    private Vector2 _moveInput = Vector2.zero;
    private Vector2 _facing    = Vector2.down;
    private float   _shootTimer;
    private bool    _forcedMoving = false;

    // Per-direction press timestamps + previous held state
    private bool  _prevUp,    _prevDown,  _prevLeft,  _prevRight;
    private float _upTime    = -1f;
    private float _downTime  = -1f;
    private float _leftTime  = -1f;
    private float _rightTime = -1f;

    void Awake()
    {
        _rb       = GetComponent<Rigidbody2D>();
        _controls = new GameBoyControls();
        _controls.Gameplay.A.performed += ctx => TryInteract();
        _controls.Gameplay.B.performed += ctx => TryShoot();
    }

    void OnEnable()  => _controls.Gameplay.Enable();
    void OnDisable() => _controls.Gameplay.Disable();

    void Update()
    {
        if (DialogueUI.Instance != null && DialogueUI.Instance.IsDisplaying)
        {
            _moveInput = Vector2.zero;
            return; // Don't process movement input while talking
        }

        if (_shootTimer > 0f) _shootTimer -= Time.deltaTime;

        //  Read keyboard 
        var kb      = Keyboard.current;
        bool kbUp    = kb != null && (kb.wKey.isPressed    || kb.upArrowKey.isPressed);
        bool kbDown  = kb != null && (kb.sKey.isPressed    || kb.downArrowKey.isPressed);
        bool kbLeft  = kb != null && (kb.aKey.isPressed    || kb.leftArrowKey.isPressed);
        bool kbRight = kb != null && (kb.dKey.isPressed    || kb.rightArrowKey.isPressed);

        // Record timestamps on first press
        if (kbUp    && !_prevUp)    _upTime    = Time.time;
        if (kbDown  && !_prevDown)  _downTime  = Time.time;
        if (kbLeft  && !_prevLeft)  _leftTime  = Time.time;
        if (kbRight && !_prevRight) _rightTime = Time.time;
        _prevUp = kbUp; _prevDown = kbDown; _prevLeft = kbLeft; _prevRight = kbRight;

        //  Last-pressed-wins: pick the most recently pressed key still held 
        _moveInput = Vector2.zero;
        float latest = float.NegativeInfinity;
        if (kbUp    && _upTime    > latest) { latest = _upTime;    _moveInput = Vector2.up;    }
        if (kbDown  && _downTime  > latest) { latest = _downTime;  _moveInput = Vector2.down;  }
        if (kbLeft  && _leftTime  > latest) { latest = _leftTime;  _moveInput = Vector2.left;  }
        if (kbRight && _rightTime > latest) { latest = _rightTime; _moveInput = Vector2.right; }

        //  Gamepad fallback 
        if (_moveInput == Vector2.zero)
        {
            var gp = Gamepad.current;
            if (gp != null)
            {
                var stick = gp.leftStick.ReadValue();
                if (stick.magnitude < 0.3f) stick = gp.dpad.ReadValue();

                if (Mathf.Abs(stick.x) > Mathf.Abs(stick.y) && Mathf.Abs(stick.x) > 0.3f)
                    _moveInput = stick.x > 0 ? Vector2.right : Vector2.left;
                else if (Mathf.Abs(stick.y) > 0.3f)
                    _moveInput = stick.y > 0 ? Vector2.up : Vector2.down;
            }
        }

        if (_moveInput != Vector2.zero) _facing = _moveInput;
    }

    void FixedUpdate()
    {
        _rb.MovePosition(_rb.position + _moveInput * moveSpeed * Time.fixedDeltaTime);
    }

    private void TryInteract()
    {
        if (DialogueUI.Instance != null && DialogueUI.Instance.IsDisplaying)
        {
            DialogueUI.Instance.Advance();
            return;
        }

        // Cast a short overlap in the direction Cagla is facing
        Vector2 origin = (Vector2)transform.position + _facing * 0.5f;
        Collider2D[] hits = Physics2D.OverlapCircleAll(origin, interactRange * 0.5f);
        
        foreach (var hit in hits)
        {
            // Ignore ourselves just in case
            if (hit.gameObject == gameObject) continue;

            var interactable = hit.GetComponent<Interactable>();
            if (interactable != null) 
            { 
                interactable.Interact(); 
                return; // Stop after interacting with the first valid object
            }
        }
    }

    private void TryShoot()
    {
        if (DialogueUI.Instance != null && DialogueUI.Instance.IsDisplaying)
        {
            DialogueUI.Instance.Advance();
            return;
        }

        if (GameState.Instance == null || !GameState.Instance.HasGuitar)
        {
            DialogueUI.Show("I need my guitar first!");
            return;
        }
        if (_shootTimer > 0f) return;
        _shootTimer = shootCooldown;
        if (musicNotePrefab == null) { Debug.LogWarning("MusicNote prefab not assigned!"); return; }
        var go = Instantiate(musicNotePrefab,
                             (Vector2)transform.position + _facing * 0.4f,
                             Quaternion.identity);
        go.GetComponent<MusicNoteProjectile>()?.Launch(_facing);
    }

    void OnDrawGizmos()
    {
        Gizmos.color = Color.green;
        Gizmos.DrawRay(transform.position, (Vector3)_facing * interactRange);
    }
}
