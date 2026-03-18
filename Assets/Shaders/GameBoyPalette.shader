Shader "Custom/GameBoyPalette"
{
    Properties
    {
        // _BlitTexture is bound automatically by URP's Blitter API
        _Color0 ("Darkest",  Color) = (0.125, 0.157, 0.314, 1)  // #202850
        _Color1 ("Dark",     Color) = (0.314, 0.596, 0.471, 1)  // #509878
        _Color2 ("Light",    Color) = (0.690, 0.941, 0.533, 1)  // #B0F088
        _Color3 ("Lightest", Color) = (0.910, 0.973, 0.878, 1)  // #E8F8E0
    }

    SubShader
    {
        Tags { "RenderType" = "Opaque" "RenderPipeline" = "UniversalPipeline" }

        Pass
        {
            Name "GameBoy Palette"
            ZWrite Off
            ZTest Always
            Cull Off
            Blend Off

            HLSLPROGRAM
            #pragma vertex Vert
            #pragma fragment Frag

            #include "Packages/com.unity.render-pipelines.universal/ShaderLibrary/Core.hlsl"
            #include "Packages/com.unity.render-pipelines.core/Runtime/Utilities/Blit.hlsl"

            float4 _Color0;
            float4 _Color1;
            float4 _Color2;
            float4 _Color3;

            // Rec. 601 luminance — renamed to avoid collision with URP Core.hlsl's Luminance().
            float GB_Luminance(float3 c)
            {
                return dot(c, float3(0.299, 0.587, 0.114));
            }

            float4 Frag(Varyings input) : SV_Target
            {
                UNITY_SETUP_STEREO_EYE_INDEX_POST_VERTEX(input);

                float4 col = SAMPLE_TEXTURE2D_X(_BlitTexture, sampler_LinearClamp, input.texcoord);

                // Convert linear luminance → perceptual (gamma) space so that
                // thresholds match what the eye sees. Without this, URP's linear
                // rendering makes most colours fall into the darkest bucket.
                float lum = GB_Luminance(col.rgb);
                float perceivedLum = pow(max(lum, 0.0001), 1.0 / 2.2);

                // Hard-quantize to four shades — the authentic DMG look.
                float4 result;
                if      (perceivedLum < 0.25) result = _Color0;
                else if (perceivedLum < 0.50) result = _Color1;
                else if (perceivedLum < 0.75) result = _Color2;
                else                          result = _Color3;

                return result;
            }
            ENDHLSL
        }
    }
}
