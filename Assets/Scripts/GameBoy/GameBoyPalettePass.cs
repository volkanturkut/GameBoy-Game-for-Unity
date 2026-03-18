using System;
using UnityEngine;
using UnityEngine.Rendering;
using UnityEngine.Rendering.Universal;

/// <summary>
/// The actual render pass that blits the camera output through the
/// GameBoy palette shader.  Manages its own RTHandle and Material.
/// </summary>
public sealed class GameBoyPalettePass : ScriptableRenderPass, IDisposable
{
    // ── Shader property IDs (cached to avoid string allocations) ─────────────

    private static readonly int ID_Color0 = Shader.PropertyToID("_Color0");
    private static readonly int ID_Color1 = Shader.PropertyToID("_Color1");
    private static readonly int ID_Color2 = Shader.PropertyToID("_Color2");
    private static readonly int ID_Color3 = Shader.PropertyToID("_Color3");

    // ── State ─────────────────────────────────────────────────────────────────

    private readonly Material _material;
    private RTHandle           _tempRT;
    private bool               _disposed;

    // ── Constructor ───────────────────────────────────────────────────────────

    public GameBoyPalettePass(GameBoyPaletteFeature.Settings settings)
    {
        var shader = Shader.Find("Custom/GameBoyPalette");
        if (shader == null)
        {
            Debug.LogError("[GameBoyPalettePass] Shader 'Custom/GameBoyPalette' not found. " +
                           "Make sure Assets/Shaders/GameBoyPalette.shader is in the project.");
            return;
        }

        _material = CoreUtils.CreateEngineMaterial(shader);
        _material.SetColor(ID_Color0, settings.darkest);
        _material.SetColor(ID_Color1, settings.dark);
        _material.SetColor(ID_Color2, settings.light);
        _material.SetColor(ID_Color3, settings.lightest);
    }

    // ── ScriptableRenderPass API ──────────────────────────────────────────────

    public override void OnCameraSetup(CommandBuffer cmd, ref RenderingData renderingData)
    {
        // Match the camera target exactly (no depth buffer needed for a blit).
        var desc = renderingData.cameraData.cameraTargetDescriptor;
        desc.depthBufferBits = 0;

        RenderingUtils.ReAllocateIfNeeded(
            ref _tempRT,
            desc,
            FilterMode.Point,
            TextureWrapMode.Clamp,
            name: "_GameBoyPaletteTemp");
    }

    public override void Execute(ScriptableRenderContext context, ref RenderingData renderingData)
    {
        if (_material == null || _disposed) return;

        var cmd = CommandBufferPool.Get("GameBoy Palette");

        var cameraTarget = renderingData.cameraData.renderer.cameraColorTargetHandle;

        // 1. Blit camera → temp, applying the palette shader.
        Blitter.BlitCameraTexture(cmd, cameraTarget, _tempRT, _material, 0);

        // 2. Copy temp back to the camera target (unmodified, already palette-quantized).
        Blitter.BlitCameraTexture(cmd, _tempRT, cameraTarget);

        context.ExecuteCommandBuffer(cmd);
        CommandBufferPool.Release(cmd);
    }

    public override void OnCameraCleanup(CommandBuffer cmd)
    {
        // Nothing to release per-frame; _tempRT is reused across frames.
    }

    // ── IDisposable ────────────────────────────────────────────────────────────

    public void Dispose()
    {
        if (_disposed) return;
        _disposed = true;

        _tempRT?.Release();
        CoreUtils.Destroy(_material);
    }
}
