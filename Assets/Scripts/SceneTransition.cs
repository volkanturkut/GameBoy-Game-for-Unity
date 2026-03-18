using UnityEngine;
using UnityEngine.SceneManagement;
using System.Collections;
using UnityEngine.UI;

/// <summary>
/// Attach to a Trigger Collider2D (e.g. at a Door).
/// When the Player walks into it, it fades the screen and loads the next scene.
/// </summary>
public class SceneTransition : MonoBehaviour
{
    [Header("Scene Loader")]
    [SerializeField] private string targetScene;
    [Tooltip("If true, requires pressing 'A' to enter. If false, happens automatically on touch.")]
    [SerializeField] private bool requireButtonPress = false;

    [Header("Optional Polish")]
    [Tooltip("Drop a full-screen white Image here if you want to flash the screen before loading.")]
    [SerializeField] private Image flashImage;
    [SerializeField] private float flashDuration = 0.3f;
    [SerializeField] private AudioSource sfxSource;
    [SerializeField] private AudioClip doorOpenSFX;

    private bool _inRange = false;
    private bool _loading = false;
    private GameBoyControls _controls;

    void Awake()
    {
        _controls = new GameBoyControls();
        _controls.Gameplay.A.performed += ctx => TryTransition();
    }

    void OnEnable()  => _controls?.Gameplay.Enable();
    void OnDisable() => _controls?.Gameplay.Disable();

    void OnTriggerEnter2D(Collider2D other)
    {
        if (_loading) return;

        if (other.CompareTag("Player"))
        {
            _inRange = true;
            if (!requireButtonPress)
            {
                StartCoroutine(TransitionRoutine());
            }
        }
    }

    void OnTriggerExit2D(Collider2D other)
    {
        if (other.CompareTag("Player"))
        {
            _inRange = false;
        }
    }

    private void TryTransition()
    {
        // If they press A while standing on the door trigger and requireButtonPress is true
        if (_inRange && requireButtonPress && !_loading)
        {
            StartCoroutine(TransitionRoutine());
        }
    }

    private IEnumerator TransitionRoutine()
    {
        _loading = true;

        if (sfxSource != null && doorOpenSFX != null)
        {
            sfxSource.PlayOneShot(doorOpenSFX);
        }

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
            yield return new WaitForSeconds(0.05f); // hold flash for a tiny moment
        }

        SceneManager.LoadScene(targetScene);
    }

    private void SetAlpha(Image img, float a)
    {
        if (img == null) return;
        var c = img.color;
        c.a = a;
        img.color = c;
    }
}
