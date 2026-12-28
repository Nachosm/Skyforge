// Gravitációs hullám: lefelé haladó, áttetsző nyílhegyek a harctér fölött.
Shader "Skyforge/Gravity Wave"
{
    Properties
    {
        _BaseColor ("Szín", Color) = (0.75, 0.35, 1, 0.2)
        _Columns ("Nyilak vízszintesen", Float) = 16
        _Rows ("Nyilak függőlegesen", Float) = 4
        _Speed ("Sebesség", Float) = 1.6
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
                float _Columns;
                float _Rows;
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
                float side = abs(frac(input.uv.x * _Columns) - 0.5);
                float phase = frac(input.uv.y * _Rows + _Time.y * _Speed - side);
                float arrow = step(phase, 0.22) * step(side, 0.36);
                return half4(_BaseColor.rgb, _BaseColor.a * (0.35 + arrow));
            }
            ENDHLSL
        }
    }
}
