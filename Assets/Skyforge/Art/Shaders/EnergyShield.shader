// A főellenség magját védő energiapajzs: fénylő peremű, áttetsző buborék.
Shader "Skyforge/Energy Shield"
{
    Properties
    {
        _BaseColor ("Szín", Color) = (0.4, 0.9, 1, 1)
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
                output.uv = uv * 2 - 1;
                return output;
            }

            half4 Frag(Varyings input) : SV_Target
            {
                float radius = length(input.uv);
                float rim = smoothstep(0.55, 0.92, radius);
                float ripple = 0.5 + 0.5 * sin(radius * 22 - _Time.y * 5);
                float body = 1 - smoothstep(0.93, 0.97, radius);
                return half4(_BaseColor.rgb * (0.8 + 0.4 * rim), body * (0.18 + 0.12 * ripple + 0.6 * rim) * _BaseColor.a);
            }
            ENDHLSL
        }
    }
}
