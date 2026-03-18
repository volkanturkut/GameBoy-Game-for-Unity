using System.Collections;
using UnityEngine;

/// <summary>
/// A code-driven cutscene for "The Morning Heist" in Scene 1.
/// Attach this to an empty GameObject named "IntroCutscene".
/// </summary>
public class IntroCutscene : MonoBehaviour
{
    [Header("Actors (Assign in Inspector)")]
    [SerializeField] private PlayerController player;
    [SerializeField] private PlayerAnimator   playerAnim;
    [SerializeField] private GameObject       catGameObject;
    [SerializeField] private SpriteRenderer   catSpriteRenderer;

    [Header("Sprites")]
    [SerializeField] private Sprite caglaSleepingSprite;
    [SerializeField] private Sprite caglaShockedSprite;
    [SerializeField] private Sprite catIdleSprite;
    [SerializeField] private Sprite catRunSprite;

    [Header("Targets (Empty GameObjects in Scene)")]
    [SerializeField] private Transform guitarStandTarget;
    [SerializeField] private Transform jarTarget;         // The obstacle blocking the door
    [SerializeField] private Transform doorTarget;

    [Header("Emotes & Audio")]
    [SerializeField] private SpriteRenderer caglaEmoteRenderer;
    [SerializeField] private Sprite         shockEmoteSprite;
    [SerializeField] private AudioSource    audioSource;
    [SerializeField] private AudioClip      dingSFX;

    [Header("Settings")]
    [SerializeField] private bool playOnStart = true;
    [SerializeField] private float catSpeed = 3f;
    [Tooltip("If the Cat runs backwards when moving left, toggle this option.")]
    [SerializeField] private bool flipCatFaceWhenMovingRight = true;

    void Start()
    {
        if (playOnStart)
        {
            StartCoroutine(PlayMorningHeist());
        }
    }

    private IEnumerator PlayMorningHeist()
    {
        // 1. Setup Initial State
        // Disable player control and animation during cutscene
        player.enabled = false;
        playerAnim.enabled = false;
        
        // Ensure standard GameBoy sleeping sprite is shown
        player.GetComponent<SpriteRenderer>().sprite = caglaSleepingSprite;
        catSpriteRenderer.sprite = catIdleSprite;
        
        if (caglaEmoteRenderer != null) caglaEmoteRenderer.sprite = null;
        
        // Wait 1 second (let the scene fade in / settle)
        yield return new WaitForSeconds(1f);

        // 2. Cat Hops
        yield return StartCoroutine(Hop(catGameObject.transform));
        yield return new WaitForSeconds(0.2f);
        yield return StartCoroutine(Hop(catGameObject.transform));
        
        // 3. Cat runs to Guitar Stand
        catSpriteRenderer.sprite = catRunSprite;
        bool movingRight = guitarStandTarget.position.x > catGameObject.transform.position.x;
        catSpriteRenderer.flipX = movingRight ? flipCatFaceWhenMovingRight : !flipCatFaceWhenMovingRight;
        
        yield return StartCoroutine(MoveTo(catGameObject.transform, guitarStandTarget.position, catSpeed));
        catSpriteRenderer.sprite = catIdleSprite;

        // Sparkle effect could go here (Instantiate prefab)
        yield return new WaitForSeconds(0.5f);

        // 4. Cat steals pick dialogue
        DialogueUI.Show("Meow! (Yoink!)");
        yield return new WaitWhile(() => DialogueUI.Instance.IsDisplaying);

        // 5. Cagla Wakes Up
        player.GetComponent<SpriteRenderer>().sprite = caglaShockedSprite;
        
        // Show Shock Emote (!)
        if (caglaEmoteRenderer != null && shockEmoteSprite != null)
        {
            StartCoroutine(ShowEmote(caglaEmoteRenderer, shockEmoteSprite, 1.5f));
        }

        DialogueUI.Show("HEY! My lucky pick!");
        yield return new WaitWhile(() => DialogueUI.Instance.IsDisplaying);

        // 6. Cat runs to the Jar, hops over it, then finishes running to Door
        catSpriteRenderer.sprite = catRunSprite;
        bool movingRightToDoor = doorTarget.position.x > catGameObject.transform.position.x;
        catSpriteRenderer.flipX = movingRightToDoor ? flipCatFaceWhenMovingRight : !flipCatFaceWhenMovingRight;
        
        // Run to a spot right before the jar
        if (jarTarget != null)
        {
            Vector3 dirToDoor = (doorTarget.position - catGameObject.transform.position).normalized;
            Vector3 jumpStart = jarTarget.position - dirToDoor * 2f;
            
            // Run to the starting point of the jump
            yield return StartCoroutine(MoveTo(catGameObject.transform, jumpStart, catSpeed * 1.5f));
            
            // Hop over jar
            catSpriteRenderer.sprite = catIdleSprite; // look like a jump
            Vector3 landingSpot = jarTarget.position + dirToDoor * 2f;
            yield return StartCoroutine(HopTo(catGameObject.transform, landingSpot, 1.2f, 0.4f));
            
            // Resume running
            catSpriteRenderer.sprite = catRunSprite;
        }

        yield return StartCoroutine(MoveTo(catGameObject.transform, doorTarget.position, catSpeed * 1.5f));
        
        // Cat escapes
        catGameObject.SetActive(false);

        // 7. Cagla's Internal Monologue
        DialogueUI.Show("I can't play the gig...");
        yield return new WaitWhile(() => DialogueUI.Instance.IsDisplaying);

        DialogueUI.Show("or the date...\nwithout that pick.");
        yield return new WaitWhile(() => DialogueUI.Instance.IsDisplaying);

        // 8. Restore Player Control
        playerAnim.enabled = true;
        player.enabled = true;
        
        // Mark intro finished (you could save to PlayerPrefs if you don't want it repeating)
    }

    // --- Helper Coroutines ---

    private IEnumerator Hop(Transform target)
    {
        Vector3 startPos = target.position;
        float height = 0.5f;
        float duration = 0.2f;
        float elapsed = 0f;

        while (elapsed < duration)
        {
            elapsed += Time.deltaTime;
            float t = elapsed / duration;
            // Parabola: 4 * height * t * (1 - t)
            float yOffset = 4f * height * t * (1f - t);
            target.position = startPos + new Vector3(0, yOffset, 0);
            yield return null;
        }
        target.position = startPos;
    }

    private IEnumerator MoveTo(Transform target, Vector3 destination, float speed)
    {
        while (Vector3.Distance(target.position, destination) > 0.05f)
        {
            target.position = Vector3.MoveTowards(target.position, destination, speed * Time.deltaTime);
            yield return null;
        }
        target.position = destination;
    }

    private IEnumerator HopTo(Transform target, Vector3 destination, float height, float duration)
    {
        Vector3 startPos = target.position;
        float elapsed = 0f;

        while (elapsed < duration)
        {
            elapsed += Time.deltaTime;
            float t = elapsed / duration;
            
            // Linear horizontal move
            Vector3 currentPos = Vector3.Lerp(startPos, destination, t);
            
            // Parabola vertical arc
            float yOffset = 4f * height * t * (1f - t);
            currentPos.y += yOffset;
            
            target.position = currentPos;
            yield return null;
        }
        target.position = destination;
    }

    private IEnumerator ShowEmote(SpriteRenderer renderer, Sprite emoteSprite, float duration)
    {
        renderer.sprite = emoteSprite;
        if (audioSource != null && dingSFX != null)
        {
            audioSource.PlayOneShot(dingSFX);
        }
        yield return new WaitForSeconds(duration);
        renderer.sprite = null;
    }
}
