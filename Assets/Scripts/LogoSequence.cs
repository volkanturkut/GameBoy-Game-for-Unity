using System.Collections;
using UnityEngine;
using UnityEngine.UI;
using UnityEngine.SceneManagement;

/// <summary>
/// Scene_00_Logo sequence:
///   1. Black overlay visible (covers screen)
///   2. Overlay slides UP revealing logo
///   3. "Ding" SFX plays when slide finishes
///   4. Wait 2 seconds
///   5. Flash to white → load title screen
///
/// Setup:
///   - Canvas (Screen Space Overlay)
///     ├── Logo (Image — your logo sprite, centered)
///     └── Overlay (Image — full-screen black rect, anchor stretch-stretch)
///   - Empty GO → LogoSequence component
///   - Assign all references in Inspector
/// </summary>
public class LogoSequence : MonoBehaviour
{
    [Header("References")]
    [SerializeField] private RectTransform overlayRect;    // black panel that slides away
    [SerializeField] private Image         flashPanel;     // full-screen white panel (alpha 0 at start)
    [SerializeField] private AudioSource   audioSource;

    [Header("Audio")]
    [SerializeField] private AudioClip dingSFX;

    [Header("Timing")]
    [SerializeField] private float slideInWait   = 0.4f;  // pause before slide starts
    [SerializeField] private float slideDuration = 0.6f;  // how long the overlay slides off
    [SerializeField] private float holdDuration  = 2.0f;  // wait after ding before flash
    [SerializeField] private float flashDuration = 0.3f;  // flash to white

    [Header("Scene")]
    [SerializeField] private string nextScene = "Scene_01_Title_Screen";

    void Start() => StartCoroutine(PlaySequence());

    private IEnumerator PlaySequence()
    {
        // Ensure overlay covers screen and flash is invisible
        SetAlpha(flashPanel, 0f);
        overlayRect.anchoredPosition = Vector2.zero;

        yield return new WaitForSeconds(slideInWait);

        // ── Slide overlay UP off screen ───────────────────────────────────────
        float slideHeight = overlayRect.rect.height > 0
            ? overlayRect.rect.height
            : Screen.height;

        float elapsed = 0f;
        while (elapsed < slideDuration)
        {
            elapsed += Time.deltaTime;
            float t = Mathf.SmoothStep(0f, 1f, elapsed / slideDuration);
            overlayRect.anchoredPosition = new Vector2(0f, t * (slideHeight + 20f));
            yield return null;
        }
        overlayRect.anchoredPosition = new Vector2(0f, slideHeight + 20f);

        // ── Ding SFX ──────────────────────────────────────────────────────────
        if (dingSFX != null && audioSource != null)
            audioSource.PlayOneShot(dingSFX);

        // ── Hold ─────────────────────────────────────────────────────────────
        yield return new WaitForSeconds(holdDuration);

        // ── Flash to white → load next scene ─────────────────────────────────
        yield return StartCoroutine(Flash(flashPanel, flashDuration));
        SceneManager.LoadScene(nextScene);
    }

    // Fades flashPanel from transparent → white → and we load mid-white
    private IEnumerator Flash(Image panel, float duration)
    {
        float half = duration * 0.5f;
        float e = 0f;
        while (e < half) { e += Time.deltaTime; SetAlpha(panel, e / half); yield return null; }
        SetAlpha(panel, 1f);
        yield return new WaitForSeconds(0.05f);
    }

    private static void SetAlpha(Image img, float a)
    {
        if (img == null) return;
        var c = img.color; c.a = a; img.color = c;
    }
}
