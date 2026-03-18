using System.Collections;
using UnityEngine;
using TMPro;
using UnityEngine.InputSystem;

/// <summary>
/// A simple, global dialogue box for GameBoy style text.
/// 
/// Setup:
/// 1. Create a Canvas (Screen Space - Overlay) if you don't have one in the scene.
/// 2. Inside the Canvas, create an empty GameObject named "DialogueManager".
/// 3. Attach this script to it.
/// 4. Create a Panel inside DialogueManager (this is the box background).
///    - Anchor it to the bottom of the screen.
///    - Use your frame.png 9-slice sprite for the background.
/// 5. Inside the Panel, add a TextMeshPro - Text object for the dialogue text.
/// 6. Assign the Panel and Text references in this script's Inspector.
/// </summary>
public class DialogueUI : MonoBehaviour
{
    public static DialogueUI Instance { get; private set; }

    [Header("UI References")]
    [SerializeField] private GameObject dialoguePanel;
    [SerializeField] private TMP_Text dialogueText;

    [Header("Settings")]
    [SerializeField] private float charsPerSecond = 30f;

    [Header("Audio (Optional)")]
    [SerializeField] private AudioSource audioSource;
    [SerializeField] private AudioClip textBlipSFX;

    public bool IsDisplaying => _isDisplaying;

    private GameBoyControls _controls;
    private bool _isDisplaying = false;
    private bool _isTyping = false;
    private string _currentText = "";

    void Awake()
    {
        if (Instance != null && Instance != this)
        {
            Destroy(gameObject);
            return;
        }
        Instance = this;
        
        // Setup direct input controls so dialogue works even if Player is disabled
        _controls = new GameBoyControls();
        _controls.Gameplay.A.performed += ctx => Advance();
        _controls.Gameplay.B.performed += ctx => Advance();
        
        // Hide panel at start
        if (dialoguePanel != null)
        {
            dialoguePanel.SetActive(false);
        }
    }

    void OnEnable()  => _controls?.Gameplay.Enable();
    void OnDestroy()
    {
        _controls?.Gameplay.Disable();
        if (Instance == this) Instance = null;
    }

    /// <summary>
    /// Static helper to show dialogue from anywhere in the game.
    /// Example: DialogueUI.Show("I got the guitar!");
    /// </summary>
    public static void Show(string text)
    {
        if (Instance != null)
        {
            Instance.StartDialogue(text);
        }
        else
        {
            Debug.LogWarning("DialogueUI Instance is missing! Console fallback: " + text);
        }
    }

    public void StartDialogue(string text)
    {
        if (dialoguePanel == null || dialogueText == null) return;

        StopAllCoroutines(); // prevent gibberish from double-calls

        _currentText = text;
        _isDisplaying = true;
        dialoguePanel.SetActive(true);
        
        // Freeze player movement 
        Time.timeScale = 0f; 

        StartCoroutine(TypeText(text));
    }

    private IEnumerator TypeText(string text)
    {
        _isTyping = true;
        dialogueText.text = "";

        // Type out character by character
        float delay = 1f / charsPerSecond;
        foreach (char c in text.ToCharArray())
        {
            dialogueText.text += c;
            if (textBlipSFX != null && audioSource != null)
            {
                audioSource.PlayOneShot(textBlipSFX, 0.5f);
            }
            yield return new WaitForSecondsRealtime(delay); // Realtime because timeScale is 0
        }

        _isTyping = false;
    }

    // Called by PlayerController when A or B is pressed
    public void Advance()
    {
        if (!_isDisplaying) return;

        if (_isTyping)
        {
            // Skip typing, show full text immediately
            StopAllCoroutines();
            dialogueText.text = _currentText;
            _isTyping = false;
        }
        else
        {
            // Close dialogue
            CloseDialogue();
        }
    }

    private void CloseDialogue()
    {
        StartCoroutine(CloseDialogueRoutine());
    }

    private IEnumerator CloseDialogueRoutine()
    {
        dialoguePanel.SetActive(false);
        Time.timeScale = 1f;
        
        // Wait until the end of the frame to prevent PlayerController 
        // from re-triggering interaction on the exact same button press
        yield return new WaitForEndOfFrame();
        
        _isDisplaying = false;
    }
}
