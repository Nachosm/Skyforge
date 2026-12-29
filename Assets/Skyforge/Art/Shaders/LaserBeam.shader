// Lézerkapu sugara: fehéren izzó közép, kifelé halványuló, hullámzó fény.
Shader "Skyforge/Laser Beam"
{
    Properties
    {
        _BaseColor ("Szín", Color) = (1, 0.25, 0.3, 1)
        _Jag ("Cikkcakk", Range(0, 0.5)) = 0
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
                float _Jag;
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
                float wave = 0.06 * sin(input.uv.y * 18 + _Time.y * 30);
                float zigzag = abs(frac(input.uv.y * 2.5 + floor(_Time.y * 12) * 0.37) * 2 - 1) * 2 - 1;
                wave += _Jag * zigzag;
                float side = abs(input.uv.x + wave);
                float core = 1 - smoothstep(0.08, 0.3, side);
                float glow = pow(saturate(1 - side), 2);
                return half4(lerp(_BaseColor.rgb, half3(1, 1, 1), core), saturate(core + glow * 0.75) * _BaseColor.a);
            }
            ENDHLSL
        }
    }
}
