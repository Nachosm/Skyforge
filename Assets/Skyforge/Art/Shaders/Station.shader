// Űrállomás a pályaválasztóban: lassan forgó, rajzolt kerék, küllőkkel, ablakokkal és napelemekkel.
Shader "Skyforge/Station"
{
    Properties
    {
        _HullColor ("Burkolat", Color) = (0.45, 0.52, 0.72, 1)
        _DarkColor ("Árnyékos rész", Color) = (0.16, 0.20, 0.36, 1)
        _LightColor ("Ablakok és mag", Color) = (0.40, 0.95, 1, 1)
        _GlowColor ("Derengés", Color) = (0.35, 0.6, 1, 1)
        _Spokes ("Küllők", Float) = 4
        _RingRadius ("Gyűrű sugara", Range(0.3, 0.75)) = 0.62
        _InnerRing ("Belső gyűrű", Range(0, 1)) = 0
        _Panels ("Napelemek", Range(0, 1)) = 0
        _Speed ("Forgás", Float) = 0.12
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
                half4 _HullColor;
                half4 _DarkColor;
                half4 _LightColor;
                half4 _GlowColor;
                float _Spokes;
                float _RingRadius;
                float _InnerRing;
                float _Panels;
                float _Speed;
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
                output.uv = uv * 2 - 1;
                return output;
            }

            float Box(float2 p, float2 size)
            {
                float2 d = abs(p) - size;
                return length(max(d, 0)) + min(max(d.x, d.y), 0);
            }

            half4 Frag(Varyings input) : SV_Target
            {
                float turn = _Time.y * _Speed;
                float2 p = float2(input.uv.x * cos(turn) - input.uv.y * sin(turn), input.uv.x * sin(turn) + input.uv.y * cos(turn));
                float radius = length(p);
                float angle = atan2(p.y, p.x);

                // A küllők között egy szelet, a közepén a küllővel.
                float slice = 6.2831853 / _Spokes;
                float local = (frac(angle / slice + 0.5) - 0.5) * slice;
                float2 q = radius * float2(cos(local), sin(local));

                float ring = abs(radius - _RingRadius) - 0.085;
                float inner = _InnerRing > 0.5 ? abs(radius - _RingRadius * 0.55) - 0.045 : 1;
                float spoke = Box(q - float2(_RingRadius / 2, 0), float2(_RingRadius / 2, 0.035));
                float pod = Box(q - float2(_RingRadius, 0), float2(0.13, 0.12)) - 0.02;
                float hub = radius - 0.2;
                float panel = _Panels > 0.5 ? Box(q - float2(0.84, 0), float2(0.1, 0.2)) : 1;
                float hull = min(min(min(ring, inner), min(spoke, pod)), hub);
                float shape = min(hull, panel);

                float edge = fwidth(radius) + 0.002;
                float lit = saturate(0.5 + 0.55 * dot(normalize(input.uv + 0.0001), normalize(float2(-0.6, 0.7))));
                half3 color = lerp(_DarkColor.rgb, _HullColor.rgb, step(0.45, lit) * 0.5 + step(0.75, lit) * 0.3 + 0.2);
                color = lerp(color, _DarkColor.rgb * 0.7, smoothstep(-0.03, -0.012, hull) * step(hull, 0));

                float windows = step(0.5, frac(angle * 9.5493)) * step(abs(radius - _RingRadius), 0.022);
                color = lerp(color, _LightColor.rgb, windows);
                float grid = step(0.12, frac(q.x * 18)) * step(0.12, frac(q.y * 14 + 0.5));
                color = lerp(color, lerp(_HullColor.rgb, half3(0.12, 0.25, 0.62), grid), step(panel, 0) * step(0, hull));
                float core = 1 - smoothstep(0.08, 0.12, radius);
                color = lerp(color, _LightColor.rgb, core * (0.8 + 0.2 * sin(_Time.y * 3)));

                float body = 1 - smoothstep(-edge, edge, shape);
                float glow = pow(saturate(1 - shape * 5), 3) * 0.45 * smoothstep(1, 0.85, length(input.uv));
                half3 result = lerp(_GlowColor.rgb, color, body);
                return half4(result * _Brightness, max(body, glow * _Brightness));
            }
            ENDHLSL
        }
    }
}
