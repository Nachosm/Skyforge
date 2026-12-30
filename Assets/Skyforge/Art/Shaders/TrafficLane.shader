// A gyorsforgalmi sáv: áttetsző folyosó, benne jobbra száguldó kocsik két sorban.
Shader "Skyforge/Traffic Lane"
{
    Properties
    {
        _BaseColor ("Folyosó", Color) = (0.25, 0.85, 1, 0.13)
        _Length ("Hossz mezőben", Float) = 32
        _Speed ("Sebesség", Float) = 7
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
                float _Length;
                float _Speed;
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

            float Hash(float2 p)
            {
                return frac(sin(dot(p, float2(41.3, 289.1))) * 45758.5);
            }

            half4 Frag(Varyings input) : SV_Target
            {
                float row = floor(input.uv.y * 2);
                float x = input.uv.x * _Length - _Time.y * _Speed * (1 + 0.25 * row);
                float cell = floor(x / 5);
                float2 p = float2(frac(x / 5) * 5 - 1.2 - 2.4 * Hash(float2(cell, row)), frac(input.uv.y * 2) - 0.5);
                float isCar = step(0.35, Hash(float2(cell, row + 9)));

                // Lekerekített karosszéria, fölötte a fülke, elöl fehér, hátul piros fény csíkkal.
                float body = 1 - smoothstep(0.12, 0.14, length(max(abs(p) - float2(0.42, 0.02), 0)));
                float cabin = 1 - smoothstep(0.08, 0.1, length(max(abs(p - float2(-0.04, 0.17)) - float2(0.18, 0.04), 0)));
                float tail = saturate(1 + (p.x + 0.55) / 1.4) * step(p.x, -0.5) * (1 - smoothstep(0.02, 0.07, abs(p.y)));
                float head = (1 - smoothstep(0.02, 0.06, length(p - float2(0.5, 0))));
                half3 paint = lerp(half3(1, 0.74, 0.16), half3(0.75, 0.82, 0.92), step(0.6, Hash(float2(cell, row + 4))));

                float edge = 1 - smoothstep(0.015, 0.03, min(input.uv.y, 1 - input.uv.y));
                float dash = step(0.5, frac(input.uv.x * _Length / 2 - _Time.y * 1.5)) * (1 - smoothstep(0.01, 0.02, abs(input.uv.y - 0.5)));
                half4 color = half4(_BaseColor.rgb, _BaseColor.a + 0.55 * edge + 0.35 * dash);
                color = lerp(color, half4(1, 0.25, 0.15, 0.55), tail * isCar);
                color = lerp(color, half4(0.7, 0.95, 1, 0.6), cabin * isCar);
                color = lerp(color, half4(paint, 0.62), body * isCar);
                color = lerp(color, half4(1, 1, 0.85, 0.9), head * isCar);
                return color;
            }
            ENDHLSL
        }
    }
}
