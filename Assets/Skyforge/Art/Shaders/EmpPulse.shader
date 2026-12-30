// Elektromágneses impulzus: szétfutó, kék kisülések a harctér fölött.
Shader "Skyforge/Emp Pulse"
{
    Properties
    {
        _BaseColor ("Szín", Color) = (0.35, 0.65, 1, 0.3)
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
                float2 p = input.uv * float2(16, 4);
                float time = floor(_Time.y * 12) * 1.7;
                float arcs = 0;
                for (int i = 0; i < 2; i++)
                {
                    float jag = abs(frac(p.x * 0.9 + time + i * 0.37) - 0.5) + 0.6 * abs(frac(p.x * 2.3 - time * 1.3 + i) - 0.5);
                    arcs += 1 - smoothstep(0.01, 0.05, abs(p.y - i * 2 - 0.4 - jag));
                }

                float ring = 1 - smoothstep(0, 0.12, abs(frac(length(input.uv - float2(1, 0.5)) * 3 - _Time.y * 1.5) - 0.5));
                return half4(_BaseColor.rgb * (0.8 + arcs), saturate(_BaseColor.a * (0.35 + 0.5 * ring) + 0.35 * arcs));
            }
            ENDHLSL
        }
    }
}
