// Körvonal: a modell kifelé tolt hátlapjai, egyszínűen. Az eltolás a tárgy közepétől
// mutat kifelé, így a szögletes low-poly alakok sarkainál sem szakad meg.
Shader "Skyforge/Outline"
{
    Properties
    {
        _BaseColor ("Szín", Color) = (0.03, 0.03, 0.08, 1)
        _Width ("Vastagság (mező)", Range(0, 0.1)) = 0.03
    }
    SubShader
    {
        Tags { "RenderPipeline" = "UniversalPipeline" "RenderType" = "Opaque" "Queue" = "Geometry" }
        Pass
        {
            Tags { "LightMode" = "SRPDefaultUnlit" }
            Cull Front

            HLSLPROGRAM
            #pragma vertex Vert
            #pragma fragment Frag
            #include "Packages/com.unity.render-pipelines.universal/ShaderLibrary/Core.hlsl"

            CBUFFER_START(UnityPerMaterial)
                half4 _BaseColor;
                float _Width;
            CBUFFER_END

            float4 Vert(float4 positionOS : POSITION) : SV_POSITION
            {
                float3 position = TransformObjectToWorld(positionOS.xyz);
                float3 center = TransformObjectToWorld(float3(0, 0, 0));
                position += SafeNormalize(position - center) * _Width;
                return TransformWorldToHClip(position);
            }

            half4 Frag() : SV_Target
            {
                return _BaseColor;
            }
            ENDHLSL
        }
    }
}
