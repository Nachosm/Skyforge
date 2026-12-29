// Féreglyuk a pályaválasztóban: kerek, örvénylő kapu fénylő peremmel, áttetsző háttéren.
Shader "Skyforge/Portal"
{
    Properties
    {
        _DeepColor ("Mélység", Color) = (0.03, 0.01, 0.12, 1)
        _BandColor ("Sávok", Color) = (0.45, 0.2, 0.9, 1)
        _GlowColor ("Torok és perem", Color) = (0.35, 0.95, 1, 1)
        _Arms ("Karok", Float) = 3
        _Speed ("Forgás", Float) = 0.5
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
                half4 _DeepColor;
                half4 _BandColor;
                half4 _GlowColor;
                float _Arms;
                float _Speed;
                float _Brightness;
            CBUFFER_END

            static const float Radius = 0.80;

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

            half4 Frag(Varyings input) : SV_Target
            {
                float radius = max(length(input.uv), 0.001);
                float angle = atan2(input.uv.y, input.uv.x);
                float depth = log(radius);

                // A perem hullámzik, mintha a kapu éppen nyílna.
                float rim = Radius + 0.035 * sin(5 * angle + _Time.y * 1.7) + 0.02 * sin(9 * angle - _Time.y * 2.3);
                float swirl = 0.5 + 0.5 * sin(_Arms * angle + 6 * depth + _Time.y * _Speed * 6);
                float rings = 0.5 + 0.5 * sin(14 * depth + _Time.y * _Speed * 9);
                half3 color = lerp(_DeepColor.rgb, _BandColor.rgb, smoothstep(0.35, 0.8, swirl) * (0.6 + 0.4 * rings));
                color += _GlowColor.rgb * (0.05 / (radius + 0.05)) * (0.6 + 0.4 * swirl);
                color = lerp(color, _GlowColor.rgb, smoothstep(rim - 0.09, rim - 0.02, radius));

                float body = 1 - smoothstep(rim - 0.01, rim, radius);
                float glow = pow(saturate(1 - (radius - rim) / (1 - rim)), 3) * 0.6;
                half3 result = lerp(_GlowColor.rgb, color, body);
                return half4(result * _Brightness, max(body, glow * _Brightness));
            }
            ENDHLSL
        }
    }
}
