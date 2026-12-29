// Altató bűbáj: lassan kavargó, áttetsző fátyol a harctér fölött.
Shader "Skyforge/Sleep Mist"
{
    Properties
    {
        _BaseColor ("Szín", Color) = (0.45, 0.95, 0.8, 0.3)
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
                float2 p = input.uv * float2(9, 3);
                float time = _Time.y * 0.6;
                float wave = sin(p.x * 1.7 + time + 2 * sin(p.y * 2.1 - time)) * sin(p.y * 2.6 + time * 1.3 + sin(p.x));
                float ribbon = 1 - smoothstep(0.05, 0.2, abs(wave - 0.25));
                return half4(_BaseColor.rgb * (0.7 + 0.5 * ribbon), _BaseColor.a * (0.45 + 0.35 * wave + 0.6 * ribbon));
            }
            ENDHLSL
        }
    }
}
