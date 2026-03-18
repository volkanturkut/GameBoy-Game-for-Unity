using UnityEngine;
using UnityEngine.Rendering.Universal;

/// <summary>
/// URP Renderer Feature that applies a 4-colour GameBoy palette effect
/// as a fullscreen post-process pass.
///
/// Setup:
///   1. Open Assets/Settings/Renderer2D.asset in the Inspector.
///   2. Click "Add Renderer Feature" → GameBoy Palette Feature.
///   3. Optionally adjust the four palette colours in the Inspector.
/// </summary>
[System.Serializable]
public class GameBoyPaletteFeature : ScriptableRendererFeature
{
    // ── Inspector-exposed settings ────────────────────────────────────────────

    [System.Serializable]
    public class Settings
    {
        [Header("Palette (dark → light)")]
        public Color darkest  = new Color32( 32,  40,  80, 255); // #202850
        public Color dark     = new Color32( 80, 152, 120, 255); // #509878
        public Color light    = new Color32(176, 240, 136, 255); // #B0F088
        public Color lightest = new Color32(232, 248, 224, 255); // #E8F8E0

        [Header("Timing")]
        public RenderPassEvent passEvent = RenderPassEvent.AfterRenderingPostProcessing;
    }

    public Settings settings = new Settings();

    // ── Internal state ────────────────────────────────────────────────────────

    private GameBoyPalettePass _pass;

    // ── ScriptableRendererFeature API ─────────────────────────────────────────

    public override void Create()
    {
        _pass = new GameBoyPalettePass(settings)
        {
            renderPassEvent = settings.passEvent
        };
    }

    public override void AddRenderPasses(ScriptableRenderer renderer, ref RenderingData renderingData)
    {
        // Skip non-game cameras (scene view, preview, etc.)
        if (renderingData.cameraData.cameraType != CameraType.Game)
            return;

        renderer.EnqueuePass(_pass);
    }

    protected override void Dispose(bool disposing)
    {
        _pass?.Dispose();
    }
}
