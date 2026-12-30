// A báró hologramja körül vibráló, csíkos fénykúp.
Shader "Skyforge/Hologram"
{
    Properties
    {
        _BaseColor ("Szín", Color) = (0.3, 0.95, 1, 0.45)
    }
    SubShader
    {
        Tags { "RenderPipeline" = "UniversalPipeline" "RenderType" = "Transparent" "Queue" = "Transparent" }
        Pass
        {
            Tags { "LightMode" = "SRPDefaultUnlit" }
            Blend SrcAlpha OneMinusSrcAlpha
            ZWrite Off

            HLSLPROGRAM
            #pragma vertex Vert
            #pragma fragment Frag
            #include "Packages/com.unity.render-pipelines.universal/ShaderLibrary/Core.hlsl"

            CBUFFER_START(UnityPerMaterial)
                half4 _BaseColor;
            CBUFFER_END

            struct Varyings
            {
                float4 positionCS : SV_POSITION;
                float2 uv : TEXCOORD0;
            };

            Varyings Vert(float4 positionOS : POSITION, float2 uv : TEXCOORD0)
            {
                Varyings output;
                output.positionCS = TransformObjectToHClip(positionOS.xyz);
                output.uv = uv;
                return output;
            }

            half4 Frag(Varyings input) : SV_Target
            {
                float2 p = input.uv * 2 - 1;
                float lines = 0.5 + 0.5 * sin(input.uv.y * 110 - _Time.y * 14);
                float glitch = step(0.9, frac(sin(floor(input.uv.y * 18) * 12.9 + floor(_Time.y * 11)) * 43758.5));
                float shape = 1 - smoothstep(0.75, 0.98, max(abs(p.x + 0.12 * glitch), abs(p.y)));
                return half4(_BaseColor.rgb, _BaseColor.a * shape * (0.25 + 0.55 * lines + 0.5 * glitch));
            }
            ENDHLSL
        }
    }
}
