// Nagyváros a pályaválasztóban: gömbbe zárt felhőkarcolók ablakokkal és légi forgalommal.
Shader "Skyforge/Metropolis"
{
    Properties
    {
        _SkyColor ("Ég", Color) = (0.30, 0.16, 0.50, 1)
        _HorizonColor ("Horizont", Color) = (0.98, 0.55, 0.50, 1)
        _LandColor ("Tornyok", Color) = (0.16, 0.10, 0.28, 1)
        _GlowColor ("Derengés", Color) = (0.85, 0.6, 1, 1)
        _Towers ("Tornyok száma", Range(4, 14)) = 8
        _Traffic ("Forgalom", Range(0, 1)) = 1
        _Seed ("Változat", Float) = 1
        _Brightness ("Fényerő", Range(0, 1)) = 1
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
                half4 _SkyColor;
                half4 _HorizonColor;
                half4 _LandColor;
                half4 _GlowColor;
                float _Towers;
                float _Traffic;
                float _Seed;
                float _Brightness;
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

            static const float Radius = 0.8;

            float Hash(float n)
            {
                return frac(sin(n * 12.7 + _Seed * 3.1) * 43758.5);
            }

            half4 Frag(Varyings input) : SV_Target
            {
                float2 p = input.uv * 2 - 1;
                float distance = length(p);
                float edge = fwidth(distance) + 0.001;
                half3 color = lerp(_HorizonColor.rgb, _SkyColor.rgb, smoothstep(-0.5, 0.45, p.y));

                // Két sor torony: a hátsó világosabb, az elülső sötét, kivilágított ablakokkal.
                for (int layer = 0; layer < 2; layer++)
                {
                    float count = _Towers * (layer == 0 ? 0.7 : 0.5);
                    float x = (p.x + 1) * count + layer * 0.4;
                    float index = floor(x) + layer * 31;
                    float tall = (layer == 0 ? 0.0 : -0.4) + 0.6 * Hash(index);
                    float inside = abs(frac(x) - 0.5);
                    float tower = step(p.y, tall) * step(inside, 0.42) + step(p.y, tall + 0.13) * step(inside, 0.05);
                    half3 wall = lerp(_LandColor.rgb, _HorizonColor.rgb, layer == 0 ? 0.32 : 0.0);
                    float2 pane = float2(frac(x) * 6, p.y * 19);
                    float lit = step(0.5, Hash(floor(pane.x) + floor(pane.y) * 7 + index * 13)) *
                        step(abs(frac(pane.x) - 0.5), 0.3) * step(abs(frac(pane.y) - 0.5), 0.3) * step(inside, 0.34) * step(p.y, tall - 0.05);
                    wall = lerp(wall, lerp(half3(1, 0.8, 0.4), _GlowColor.rgb, step(0.75, Hash(index + floor(pane.y)))), lit * 0.9);
                    color = lerp(color, wall, saturate(tower));
                }

                // A légi forgalom fénycsíkjai.
                for (int i = 0; i < 3; i++)
                {
                    float height = 0.34 - 0.3 * i;
                    float way = i % 2 == 0 ? 1 : -1;
                    float dash = step(0.62, frac(p.x * 3 - way * _Time.y * (0.35 + 0.1 * i) + i * 0.3));
                    color = lerp(color, i % 2 == 0 ? half3(1, 0.85, 0.35) : half3(1, 0.35, 0.3), dash * step(abs(p.y - height), 0.018) * _Traffic);
                }

                color = lerp(color, _HorizonColor.rgb, saturate((-0.42 - p.y) * 3) * 0.85);
                color += _GlowColor.rgb * pow(saturate(distance / Radius), 6) * 0.5;
                float orb = 1 - smoothstep(Radius - edge, Radius + edge, distance);
                float glow = pow(saturate(1 - (distance - Radius) / (1 - Radius)), 3) * 0.6;
                half3 result = lerp(_GlowColor.rgb, color, orb);
                return half4(result * _Brightness, max(orb, glow * _Brightness));
            }
            ENDHLSL
        }
    }
}
