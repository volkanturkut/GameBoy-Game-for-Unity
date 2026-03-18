using System.Collections;
using UnityEngine;
using UnityEngine.UI;
using UnityEngine.SceneManagement;
using TMPro;

/// <summary>
/// Title screen: fade in from white, blink prompt, open menu, navigate, confirm.
///
/// Canvas hierarchy:
///   FlashPanel       (Image, full-screen WHITE, alpha=1)
///   PressAnyButton   (TMP_Text)
///   MenuPanel        (Image with frame.png 9-slice, inactive)
///     CursorImage    (Image with cursor.png)
///     NewGameText    (TMP_Text)
///     ContinueText   (TMP_Text)
/// </summary>
public class TitleScreen : MonoBehaviour
{
    [Header("Audio")]
    [SerializeField] private AudioSource musicSource;

    [Header("UI")]
    [SerializeField] private Image      flashPanel;
    [SerializeField] private GameObject pressAnyButton;
    [SerializeField] private GameObject menuPanel;
    [SerializeField] private TMP_Text   newGameText;
    [SerializeField] private TMP_Text   continueText;
    [SerializeField] private RectTransform cursorRect;  // cursor.png Image

    [Header("Cursor Positions (Y)")]
    [SerializeField] private float cursorNewGameY  =  10f;
    [SerializeField] private float cursorContinueY = -10f;

    [Header("Timing")]
    [SerializeField] private float blinkRate     = 0.5f;
    [SerializeField] private float flashDuration = 0.3f;

    [Header("Scene")]
    [SerializeField] private string newGameScene  = "Scene_02_Top_House";

    [Header("Save")]
    [Tooltip("PlayerPrefs key written by SaveSystem when the player saves.")]
    [SerializeField] private string saveSceneKey = "SaveScene";

    private GameBoyControls _controls;
    private bool  _menuOpen, _loading;
    private int   _selection;
    private float _blinkTimer;
    private bool  _blinkOn = true;

    void Awake()
    {
        _controls = new GameBoyControls();
        _controls.Gameplay.A.performed      += ctx => OnButton();
        _controls.Gameplay.B.performed      += ctx => OnButton();
        _controls.Gameplay.Start.performed  += ctx => OnButton();
        _controls.Gameplay.Select.performed += ctx => OnButton();
        _controls.Gameplay.Move.performed   += ctx => OnNav(ctx.ReadValue<Vector2>());
    }

    void OnEnable()  => _controls.Gameplay.Enable();
    void OnDestroy() => _controls.Gameplay.Disable();

    void Start()
    {
        if (musicSource && !musicSource.isPlaying) musicSource.Play();
        if (menuPanel) menuPanel.SetActive(false);
        if (pressAnyButton) pressAnyButton.SetActive(true);
        StartCoroutine(FadeIn());
    }

    void Update()
    {
        if (_loading || _menuOpen) return;
        _blinkTimer += Time.deltaTime;
        if (_blinkTimer >= blinkRate)
        {
            _blinkTimer = 0f;
            _blinkOn = !_blinkOn;
            if (pressAnyButton) pressAnyButton.SetActive(_blinkOn);
        }
    }

    private void OnButton()
    {
        if (_loading) return;
        if (!_menuOpen) { OpenMenu(); return; }

        if (_selection == 0)
        {
            // NEW GAME — hide menu then flash to scene
            _loading = true;
            if (menuPanel) menuPanel.SetActive(false);
            StartCoroutine(FlashAndLoad(newGameScene));
        }
        else
        {
            // CONTINUE — check for existing save
            if (PlayerPrefs.HasKey(saveSceneKey))
            {
                string savedScene = PlayerPrefs.GetString(saveSceneKey);
                _loading = true;
                if (menuPanel) menuPanel.SetActive(false);
                StartCoroutine(FlashAndLoad(savedScene));
            }
            else
            {
                StartCoroutine(ShowNoSaveMessage());
            }
        }
    }

    private IEnumerator ShowNoSaveMessage()
    {
        if (continueText) continueText.text = "No Save Data";
        yield return new WaitForSeconds(2f);
        if (continueText) continueText.text = "Continue";
    }

    private void OnNav(Vector2 dir)
    {
        if (!_menuOpen || _loading) return;
        if (dir.y > 0.5f)  _selection = 0;
        if (dir.y < -0.5f) _selection = 1;
        MoveCursor();
    }

    private void OpenMenu()
    {
        _menuOpen = true;
        if (pressAnyButton) pressAnyButton.SetActive(false);
        if (menuPanel) menuPanel.SetActive(true);
        _selection = 0;
        MoveCursor();
    }

    private void MoveCursor()
    {
        if (cursorRect == null) return;
        float y = _selection == 0 ? cursorNewGameY : cursorContinueY;
        cursorRect.anchoredPosition = new Vector2(cursorRect.anchoredPosition.x, y);
    }

    private IEnumerator FadeIn()
    {
        SetAlpha(flashPanel, 1f);
        float e = 0f;
        while (e < flashDuration) { e += Time.deltaTime; SetAlpha(flashPanel, 1f - e / flashDuration); yield return null; }
        SetAlpha(flashPanel, 0f);
    }

    private IEnumerator FlashAndLoad(string scene)
    {
        float e = 0f;
        while (e < flashDuration) { e += Time.deltaTime; SetAlpha(flashPanel, e / flashDuration); yield return null; }
        SetAlpha(flashPanel, 1f);
        yield return new WaitForSeconds(0.05f);
        SceneManager.LoadScene(scene);
    }

    private static void SetAlpha(Image img, float a)
    {
        if (!img) return;
        var c = img.color; c.a = a; img.color = c;
    }
}
