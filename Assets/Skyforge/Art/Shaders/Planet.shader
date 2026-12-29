// Bolygó a pályaválasztóban: rajzolt gömb három színnel, felhőkkel és légkörrel, áttetsző háttéren.
Shader "Skyforge/Planet"
{
    Properties
    {
        _LowColor ("Mélyföld vagy tenger", Color) = (0.12, 0.22, 0.45, 1)
        _MidColor ("Szárazföld", Color) = (0.45, 0.30, 0.55, 1)
        _HighColor ("Magaslat", Color) = (0.95, 0.60, 0.30, 1)
        _GlowColor ("Légkör", Color) = (0.40, 0.75, 1, 1)
        _Scale ("Foltok sűrűsége", Float) = 2.2
        _Bands ("Sávosság", Range(0, 1)) = 0
        _Clouds ("Felhők", Range(0, 1)) = 0.4
        _Seed ("Változat", Float) = 1
        _Speed ("Forgás", Float) = 0.05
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
                half4 _LowColor;
                half4 _MidColor;
                half4 _HighColor;
                half4 _GlowColor;
                float _Scale;
                float _Bands;
                float _Clouds;
                float _Seed;
                float _Speed;
                float _Brightness;
            CBUFFER_END

            static const float Radius = 0.82;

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

            float Hash(float3 p)
            {
                p = frac(p * 0.3183 + 0.1);
                p *= 17;
                return frac(p.x * p.y * p.z * (p.x + p.y + p.z));
            }

            float Noise(float3 p)
            {
                float3 i = floor(p);
                float3 f = frac(p);
                f = f * f * (3 - 2 * f);
                float4 a = float4(Hash(i), Hash(i + float3(1, 0, 0)), Hash(i + float3(0, 1, 0)), Hash(i + float3(1, 1, 0)));
                float4 b = float4(Hash(i + float3(0, 0, 1)), Hash(i + float3(1, 0, 1)), Hash(i + float3(0, 1, 1)), Hash(i + 1));
                float4 c = lerp(a, b, f.z);
                float2 d = lerp(c.xz, c.yw, f.x);
                return lerp(d.x, d.y, f.y);
            }

            float Fractal(float3 p)
            {
                return Noise(p) * 0.55 + Noise(p * 2.1) * 0.28 + Noise(p * 4.3) * 0.17;
            }

            half4 Frag(Varyings input) : SV_Target
            {
                float distance = length(input.uv);
                float edge = fwidth(distance);
                float glow = pow(saturate(1 - (distance - Radius) / (1 - Radius)), 3) * 0.55;
                float2 disc = input.uv / Radius;
                float depth = sqrt(saturate(1 - dot(disc, disc)));
                float3 normal = float3(disc, -depth);

                // A felszín a saját, enyhén döntött tengelye körül forog.
                float tilt = 0.35;
                float3 local = float3(normal.x * cos(tilt) + normal.y * sin(tilt), normal.y * cos(tilt) - normal.x * sin(tilt), normal.z);
                float turn = _Time.y * _Speed;
                local.xz = float2(local.x * cos(turn) - local.z * sin(turn), local.x * sin(turn) + local.z * cos(turn));

                float3 position = local * _Scale + _Seed * 7.3 + 20;
                float land = Fractal(position);
                float band = 0.5 + 0.5 * sin(local.y * 13 + land * 5);
                float height = lerp(land, band, _Bands);
                half3 color = lerp(_LowColor.rgb, _MidColor.rgb, smoothstep(0.47, 0.50, height));
                color = lerp(color, _HighColor.rgb, smoothstep(0.61, 0.64, height));
                float cloud = Fractal(position * float3(0.9, 2, 0.9) + float3(turn * 2, 40, 0));
                color = lerp(color, half3(1, 1, 1), smoothstep(0.56, 0.60, cloud) * _Clouds);

                // Lépcsős árnyékolás, a játék többi rajzolt modelljéhez illően.
                float light = dot(normal, normalize(float3(-0.55, 0.5, -0.65)));
                float shade = 0.22 + 0.42 * smoothstep(-0.05, 0.02, light) + 0.36 * smoothstep(0.42, 0.50, light);
                color *= shade;
                color += _GlowColor.rgb * pow(1 - depth, 3) * 0.7 * saturate(light + 0.5);

                float body = 1 - smoothstep(Radius - edge, Radius, distance);
                half3 result = lerp(_GlowColor.rgb, color, body);
                return half4(result * _Brightness, max(body, glow * _Brightness));
            }
            ENDHLSL
        }
    }
}
