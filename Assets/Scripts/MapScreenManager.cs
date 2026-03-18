using System.Collections;
using UnityEngine;
using UnityEngine.SceneManagement;

/// <summary>
/// Handles the Scene 2 Hub Map logic.
/// Cagla waits at the bottom. The player uses Left/Right/Up to select a destination,
/// which makes a corresponding "Sign" GameObject bop up and down.
/// Pressing 'A' makes Cagla walk to the center intersection, turn towards the destination,
/// walk offscreen, and finally load the chosen scene.
/// </summary>
public class MapScreenManager : MonoBehaviour
{
    private enum MapDirection { Left, Up, Right }

    [Header("Player Tracking")]
    [SerializeField] private PlayerController player;
    [SerializeField] private PlayerAnimator playerAnim;
    [SerializeField] private Transform centerIntersection;

    [Header("Destinations (Transforms where Cagla walks off-screen)")]
    [SerializeField] private Transform leftExit;
    [SerializeField] private Transform upExit;
    [SerializeField] private Transform rightExit;

    [Header("Scenes to Load")]
    [SerializeField] private string leftScene = "Scene_05_Park";
    [SerializeField] private string upScene = "Scene_04_Studio";
    [SerializeField] private string rightScene = "Scene_03_Pizza";

    [Header("Signs (Visual Feedback)")]
    [SerializeField] private Transform leftSign;
    [SerializeField] private Transform upSign;
    [SerializeField] private Transform rightSign;
    [SerializeField] private float bopHeight = 0.2f;
    [SerializeField] private float bopSpeed = 5f;

    [Header("Selection Cursor")]
    [Tooltip("A sprite (e.g., arrow) that points to the currently selected sign.")]
    [SerializeField] private Transform cursorTransform;
    [Tooltip("Offset for the cursor relative to the sign for each direction")]
    [SerializeField] private Vector3 leftCursorOffset = new Vector3(0, 1f, 0);
    [SerializeField] private Vector3 upCursorOffset = new Vector3(0, 1f, 0);
    [SerializeField] private Vector3 rightCursorOffset = new Vector3(0, 1f, 0);
    [Tooltip("Rotation for the cursor (Z axis) for each direction")]
    [SerializeField] private float leftCursorRot = 90f;
    [SerializeField] private float upCursorRot = 0f;
    [SerializeField] private float rightCursorRot = -90f;
    [Tooltip("Flip the cursor vertically (Y axis) for each direction")]
    [SerializeField] private bool leftCursorFlipY = false;
    [SerializeField] private bool upCursorFlipY = false;
    [SerializeField] private bool rightCursorFlipY = false;

    [Header("Locked Paths & Dialogue")]
    [TextArea] [SerializeField] private string[] startDialogues = new string[] { 
        "I need to get to the Park...", 
        "but Writer's Block is in the way." 
    };
    [TextArea] [SerializeField] private string lockedUpDialogue = "The Comic Studio is locked. They're on a deadline!";
    [TextArea] [SerializeField] private string lockedLeftDialogue = "Writer's Block is in the way. I need to bribe him with cheese.";

    [Header("Settings")]
    [SerializeField] private float walkSpeed = 3f;

    [Header("Transitions")]
    [Tooltip("Drop a full-screen white UI Image here to flash the screen before loading.")]
    [SerializeField] private UnityEngine.UI.Image flashImage;
    [SerializeField] private float flashDuration = 0.3f;

    private MapDirection _currentSelection = MapDirection.Up;
    private GameBoyControls _controls;
    private bool _isActive = true;

    // Original sign positions to reset their bobbing
    private Vector3 _leftSignBase;
    private Vector3 _upSignBase;
    private Vector3 _rightSignBase;

    void Awake()
    {
        _controls = new GameBoyControls();
        
        // Navigation
        _controls.Gameplay.Move.performed += ctx => OnNavigate(ctx.ReadValue<Vector2>());
        
        // Confirm
        _controls.Gameplay.A.performed += ctx => OnConfirm();
    }

    void OnEnable()  => _controls.Gameplay.Enable();
    void OnDisable() => _controls.Gameplay.Disable();

    IEnumerator Start()
    {
        // Store base positions for the signs
        if (leftSign != null)  _leftSignBase  = leftSign.position;
        if (upSign != null)    _upSignBase    = upSign.position;
        if (rightSign != null) _rightSignBase = rightSign.position;

        // Disable standard player movement during map screen
        if (player != null) player.enabled = false;
        
        // Ensure player is standing still visually
        if (player != null) player.SetFacing(Vector2.up);

        // Wait a frame before showing dialogue so UI systems are ready
        yield return null;
        if (startDialogues != null && startDialogues.Length > 0)
        {
            foreach (string sentence in startDialogues)
            {
                if (!string.IsNullOrEmpty(sentence))
                {
                    DialogueUI.Show(sentence);
                    yield return new WaitWhile(() => DialogueUI.Instance != null && DialogueUI.Instance.IsDisplaying);
                }
            }
        }
    }

    void Update()
    {
        if (!_isActive) return;

        // Animate the currently selected sign and move cursor
        AnimateSign(leftSign,  _leftSignBase,  _currentSelection == MapDirection.Left);
        AnimateSign(upSign,    _upSignBase,    _currentSelection == MapDirection.Up);
        AnimateSign(rightSign, _rightSignBase, _currentSelection == MapDirection.Right);

        UpdateCursorPosition();
    }

    private void UpdateCursorPosition()
    {
        if (cursorTransform == null) return;

        Vector3 targetBase = _upSignBase;
        float targetRot = upCursorRot;
        Vector3 targetOffset = upCursorOffset;
        bool targetFlipY = upCursorFlipY;
        
        if (_currentSelection == MapDirection.Left)
        {
            targetBase = _leftSignBase;
            targetRot = leftCursorRot;
            targetOffset = leftCursorOffset;
            targetFlipY = leftCursorFlipY;
        }
        else if (_currentSelection == MapDirection.Right)
        {
            targetBase = _rightSignBase;
            targetRot = rightCursorRot;
            targetOffset = rightCursorOffset;
            targetFlipY = rightCursorFlipY;
        }

        cursorTransform.position = targetBase + targetOffset;
        cursorTransform.rotation = Quaternion.Euler(0, 0, targetRot);
        
        // Apply flipping by changing the local Y scale
        Vector3 scale = cursorTransform.localScale;
        scale.y = targetFlipY ? -Mathf.Abs(scale.y) : Mathf.Abs(scale.y);
        cursorTransform.localScale = scale;
    }

    private void AnimateSign(Transform sign, Vector3 basePos, bool isSelected)
    {
        if (sign == null) return;
        
        if (isSelected)
        {
            // Bop up and down using sine wave
            float offset = Mathf.Sin(Time.time * bopSpeed) * bopHeight;
            // Ensure it only bops upwards, not below the base line
            if (offset < 0) offset = 0; 
            sign.position = basePos + new Vector3(0, offset, 0);
        }
        else
        {
            // Lock back to original position
            sign.position = basePos;
        }
    }

    private void OnNavigate(Vector2 dir)
    {
        if (!_isActive) return;
        if (DialogueUI.Instance != null && DialogueUI.Instance.IsDisplaying) return; // Freeze selection while talking

        if (dir.x < -0.5f) _currentSelection = MapDirection.Left;
        if (dir.x >  0.5f) _currentSelection = MapDirection.Right;
        if (dir.y >  0.5f) _currentSelection = MapDirection.Up;
    }

    private void OnConfirm()
    {
        if (!_isActive) return;
        if (DialogueUI.Instance != null && DialogueUI.Instance.IsDisplaying) return; // Don't trigger if talking

        // Handle locked paths
        if (_currentSelection == MapDirection.Up)
        {
            DialogueUI.Show(lockedUpDialogue);
            return;
        }
        if (_currentSelection == MapDirection.Left)
        {
            if (GameState.Instance == null || !GameState.Instance.HasPizza)
            {
                DialogueUI.Show(lockedLeftDialogue);
                return;
            }
        }

        _isActive = false;

        // Optional: Ensure all signs lock back to base position
        AnimateSign(leftSign, _leftSignBase, false);
        AnimateSign(upSign, _upSignBase, false);
        AnimateSign(rightSign, _rightSignBase, false);
        
        if (cursorTransform != null) cursorTransform.gameObject.SetActive(false);

        StartCoroutine(TravelSequence());
    }

    private IEnumerator TravelSequence()
    {
        Transform targetExit = null;
        string sceneToLoad = "";

        switch (_currentSelection)
        {
            case MapDirection.Left:
                targetExit = leftExit;
                sceneToLoad = leftScene;
                break;
            case MapDirection.Up:
                targetExit = upExit;
                sceneToLoad = upScene;
                break;
            case MapDirection.Right:
                targetExit = rightExit;
                sceneToLoad = rightScene;
                break;
        }

        // 1. Walk to the center intersection (going UP)
        if (player != null) player.SetFacing(Vector2.up);
        yield return StartCoroutine(WalkTo(centerIntersection.position));

        // 2. Turn towards the exit
        Vector2 finalDir = (targetExit.position - player.transform.position).normalized;
        if (player != null)
        {
            // Snap the facing direction mostly to Up, Left, or Right based on finalDir
            if (Mathf.Abs(finalDir.x) > Mathf.Abs(finalDir.y))
                player.SetFacing(finalDir.x < 0 ? Vector2.left : Vector2.right);
            else
                player.SetFacing(finalDir.y > 0 ? Vector2.up : Vector2.down);
        }

        // 3. Walk to the exit
        yield return StartCoroutine(WalkTo(targetExit.position));

        // 4. Flash and Load the scene
        if (flashImage != null)
        {
            float e = 0f;
            while (e < flashDuration)
            {
                e += Time.deltaTime;
                SetAlpha(flashImage, e / flashDuration);
                yield return null;
            }
            SetAlpha(flashImage, 1f);
            yield return new WaitForSeconds(0.05f); // tiny pause on full white
        }

        SceneManager.LoadScene(sceneToLoad);
    }

    private IEnumerator WalkTo(Vector3 destination)
    {
        if (player != null) player.SetForcedMoving(true);
        
        while (Vector3.Distance(player.transform.position, destination) > 0.05f)
        {
            float step = walkSpeed * Time.deltaTime;
            player.transform.position = Vector3.MoveTowards(player.transform.position, destination, step);
            yield return null;
        }
        player.transform.position = destination;
        
        if (player != null) player.SetForcedMoving(false);
    }

    private void SetAlpha(UnityEngine.UI.Image img, float a)
    {
        if (img == null) return;
        var c = img.color;
        c.a = a;
        img.color = c;
    }
}
