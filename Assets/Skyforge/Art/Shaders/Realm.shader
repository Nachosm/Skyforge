// Varázsgömb a pályaválasztóban: benne alkony, hold, dombok és egy kastély körvonala.
Shader "Skyforge/Realm"
{
    Properties
    {
        _SkyColor ("Ég", Color) = (0.30, 0.16, 0.50, 1)
        _HorizonColor ("Horizont", Color) = (0.98, 0.55, 0.50, 1)
        _LandColor ("Föld és kastély", Color) = (0.16, 0.10, 0.28, 1)
        _GlowColor ("Derengés", Color) = (0.85, 0.6, 1, 1)
        _Towers ("Tornyok", Range(1, 5)) = 3
        _Roofs ("Csúcsos tetők", Range(0, 1)) = 1
        _Snow ("Hullámzás", Float) = 1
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
                float _Roofs;
                float _Snow;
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

            half4 Frag(Varyings input) : SV_Target
            {
                float2 p = input.uv * 2 - 1;
                float distance = length(p);
                float edge = fwidth(distance) + 0.001;
                half3 color = lerp(_HorizonColor.rgb, _SkyColor.rgb, smoothstep(-0.25, 0.5, p.y));
                float moon = length(p - float2(0.32, 0.38));
                color = lerp(color, half3(1, 0.95, 0.82), 1 - smoothstep(0.13, 0.14, moon));

                // Tornyok a dombon: váltakozó magasság, csúcsos vagy lapos tetővel.
                float hill = -0.32 + 0.07 * sin(p.x * 4 + 1) + 0.04 * sin(p.x * 9);
                float index = floor((p.x + 0.5) * _Towers);
                float center = (index + 0.5) / _Towers - 0.5;
                float inside = step(abs(p.x), 0.5);
                float tall = 0.02 + 0.24 * frac(sin(index * 12.7 + _Towers) * 43.7);
                float width = 0.34 / _Towers;
                float side = abs(p.x - center);
                float body = step(side, width) * step(p.y, tall) * inside;
                float roof = step(side, max(0, (tall + 0.26 - p.y) * 0.62)) * step(tall, p.y) * _Roofs * inside;
                float wall = step(p.y, -0.14 + 0.03 * step(0.5, frac(p.x * 11))) * step(abs(p.x), 0.44);
                float land = max(step(p.y, hill), max(wall, max(body, roof)));
                color = lerp(color, _LandColor.rgb, land);
                float window = step(abs(p.x - center), 0.022) * step(abs(p.y - tall + 0.12), 0.035) * body;
                color = lerp(color, half3(1, 0.82, 0.4), window);

                float cloud = -0.5 + 0.06 * abs(sin(p.x * 7 + _Time.y * 0.4 * _Snow)) + 0.04 * abs(sin(p.x * 13 - _Time.y * 0.3));
                color = lerp(color, half3(0.94, 0.88, 1), step(p.y, cloud) * 0.92);
                color += _GlowColor.rgb * pow(saturate(distance / Radius), 6) * 0.55;
                float shine = 1 - smoothstep(0.02, 0.09, abs(length(p - float2(0.12, -0.14)) - 0.8)) ;
                color += shine * saturate(-p.x) * saturate(p.y) * 0.6;

                float orb = 1 - smoothstep(Radius - edge, Radius + edge, distance);
                float glow = pow(saturate(1 - (distance - Radius) / (1 - Radius)), 3) * 0.6;
                half3 result = lerp(_GlowColor.rgb, color, orb);
                return half4(result * _Brightness, max(orb, glow * _Brightness));
            }
            ENDHLSL
        }
    }
}
