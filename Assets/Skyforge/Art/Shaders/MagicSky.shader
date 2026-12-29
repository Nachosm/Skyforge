// A varázsvilág ege: alkonyi színátmenet holddal és pislákoló csillagokkal. A teteje sötét, hogy a feliratok látsszanak.
Shader "Skyforge/Magic Sky"
{
    Properties
    {
        _TopColor ("Fent", Color) = (0.07, 0.04, 0.18, 1)
        _MidColor ("Középen", Color) = (0.34, 0.15, 0.45, 1)
        _LowColor ("Lent", Color) = (0.93, 0.50, 0.52, 1)
        _Tint ("A pálya színe", Color) = (1, 1, 1, 1)
        _Moon ("A hold helye (uv) és sugara", Vector) = (0.66, 0.42, 0.045, 0)
        _Aspect ("Szélesség / magasság", Float) = 1.8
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
                half4 _TopColor;
                half4 _MidColor;
                half4 _LowColor;
                half4 _Tint;
                float4 _Moon;
                float _Aspect;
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

            float Hash(float2 p)
            {
                return frac(sin(dot(p, float2(41.3, 289.1))) * 45758.5);
            }

            half4 Frag(Varyings input) : SV_Target
            {
                float height = input.uv.y;
                half3 color = lerp(_LowColor.rgb, _MidColor.rgb, smoothstep(0.24, 0.42, height));
                color = lerp(color, _TopColor.rgb, smoothstep(0.38, 0.56, height));

                float2 grid = input.uv * float2(70, 70 / _Aspect);
                float2 cell = floor(grid);
                float2 offset = frac(grid) - 0.2 - 0.6 * float2(Hash(cell), Hash(cell + 7));
                float star = step(0.86, Hash(cell + 3)) * (1 - smoothstep(0.03, 0.09, length(offset)));
                color += star * (0.6 + 0.4 * sin(_Time.y * 2 + Hash(cell) * 40)) * smoothstep(0.36, 0.5, height);

                float2 moon = (input.uv - _Moon.xy) * float2(_Aspect, 1);
                float distance = length(moon);
                float disc = 1 - smoothstep(_Moon.z - 0.002, _Moon.z, distance);
                float crater = smoothstep(0.008, 0.011, length(moon - float2(0.012, 0.014))) * smoothstep(0.005, 0.008, length(moon + float2(0.017, 0.006)));
                color += half3(1, 0.86, 0.7) * 0.012 / (distance + 0.03);
                color = lerp(color, half3(1, 0.94, 0.82) * lerp(0.86, 1, crater), disc);
                return half4(color * _Tint.rgb, 1);
            }
            ENDHLSL
        }
    }
}
