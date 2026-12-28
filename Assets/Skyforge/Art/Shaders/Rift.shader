// Nyíló hasadék: áttetsző szélű örvény. A forgatását és a méretét a játék állítja.
Shader "Skyforge/Rift"
{
    Properties
    {
        _BaseColor ("Örvény", Color) = (1, 0.35, 0.85, 1)
        _CoreColor ("Közép", Color) = (0.05, 0, 0.12, 1)
    }
    SubShader
    {
        Tags { "RenderPipeline" = "UniversalPipeline" "RenderType" = "Transparent" "Queue" = "Transparent" }
        Pass
        {
            Tags { "LightMode" = "SRPDefaultUnlit" }
            Blend SrcAlpha OneMinusSrcAlpha
            ZWrite Off
            Cull Off

            HLSLPROGRAM
            #pragma vertex Vert
            #pragma fragment Frag
            #include "Packages/com.unity.render-pipelines.universal/ShaderLibrary/Core.hlsl"

            CBUFFER_START(UnityPerMaterial)
                half4 _BaseColor;
                half4 _CoreColor;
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

            half4 Frag(Varyings input) : SV_Target
            {
                float radius = length(input.uv);
                float angle = atan2(input.uv.y, input.uv.x);
                float arms = 0.5 + 0.5 * sin(3 * angle + 9 * radius);
                float body = smoothstep(0.25, 0.55, radius);
                half3 color = lerp(_CoreColor.rgb, _BaseColor.rgb * (0.5 + 0.9 * arms), body);
                half alpha = (1 - smoothstep(0.65 + 0.3 * arms, 0.7 + 0.3 * arms, radius));
                return half4(color, alpha * _BaseColor.a);
            }
            ENDHLSL
        }
    }
}
