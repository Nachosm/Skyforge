// A féreglyuk belseje: a torok felé örvénylő, befelé haladó gyűrűk. A kép felső része
// sötétebb, hogy az építőrács és a feliratok jól látsszanak.
Shader "Skyforge/Wormhole"
{
    Properties
    {
        _DeepColor ("Mélység", Color) = (0.03, 0.01, 0.10, 1)
        _BandColor ("Sávok", Color) = (0.30, 0.12, 0.62, 1)
        _GlowColor ("Torok", Color) = (0.25, 0.85, 0.95, 1)
        _Tint ("A pálya színe", Color) = (1, 1, 1, 1)
        _Center ("A torok helye (uv)", Vector) = (0.6, 0.34, 0, 0)
        _Aspect ("Szélesség / magasság", Float) = 1.8
        _Speed ("Sebesség", Float) = 0.35
    }
    SubShader
    {
        Tags { "RenderPipeline" = "UniversalPipeline" "RenderType" = "Opaque" "Queue" = "Geometry" }
        Pass
        {
            Tags { "LightMode" = "SRPDefaultUnlit" }

            HLSLPROGRAM
            #pragma vertex Vert
            #pragma fragment Frag
            #include "Packages/com.unity.render-pipelines.universal/ShaderLibrary/Core.hlsl"

            CBUFFER_START(UnityPerMaterial)
                half4 _DeepColor;
                half4 _BandColor;
                half4 _GlowColor;
                half4 _Tint;
                float4 _Center;
                float _Aspect;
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

            half4 Frag(Varyings input) : SV_Target
            {
                float2 offset = (input.uv - _Center.xy) * float2(_Aspect, 1);
                float radius = max(length(offset), 0.001);
                float angle = atan2(offset.y, offset.x);

                // A logaritmikus mélység miatt a gyűrűk a torok felé sűrűsödnek.
                float depth = log(radius);
                float swirl = 0.5 + 0.5 * sin(3 * angle + 7 * depth + _Time.y * _Speed * 6);
                float rings = 0.5 + 0.5 * sin(16 * depth + 2 * sin(angle * 2 + _Time.y * _Speed) + _Time.y * _Speed * 9);
                float bands = pow(swirl, 3) * (0.55 + 0.45 * rings);

                half3 color = lerp(_DeepColor.rgb, _BandColor.rgb, bands * saturate(0.25 + radius));
                color += _GlowColor.rgb * (0.03 / (radius + 0.05)) * (0.7 + 0.3 * swirl);
                color *= lerp(1, 0.35, smoothstep(0.42, 0.62, input.uv.y));
                return half4(color * _Tint.rgb, 1);
            }
            ENDHLSL
        }
    }
}
