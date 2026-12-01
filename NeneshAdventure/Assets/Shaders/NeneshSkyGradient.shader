Shader "Nenesh/SkyGradient"
{
    Properties
    {
        _TopColor("Top Color", Color) = (0.298, 0.659, 0.910, 1)
        _HorizonColor("Horizon Color", Color) = (1.0, 0.925, 0.761, 1)
        _BottomColor("Bottom Color", Color) = (0.776, 0.910, 0.710, 1)
        _SunColor("Sun Color", Color) = (1.0, 0.941, 0.800, 1)
        _SunDir("Sun Direction", Vector) = (0.35, 0.45, 0.8, 0)
        _SunSize("Sun Disc Size", Range(0.9, 0.999)) = 0.985
    }

    SubShader
    {
        Tags { "Queue" = "Background" "RenderType" = "Background" "PreviewType" = "Skybox" }
        Cull Off
        ZWrite Off

        Pass
        {
            HLSLPROGRAM
            #pragma vertex vert
            #pragma fragment frag
            #include "Packages/com.unity.render-pipelines.universal/ShaderLibrary/Core.hlsl"

            CBUFFER_START(UnityPerMaterial)
                half4 _TopColor;
                half4 _HorizonColor;
                half4 _BottomColor;
                half4 _SunColor;
                float4 _SunDir;
                half _SunSize;
            CBUFFER_END

            struct Attributes
            {
                float4 positionOS : POSITION;
            };

            struct Varyings
            {
                float4 positionCS : SV_POSITION;
                float3 dirWS : TEXCOORD0;
            };

            Varyings vert(Attributes input)
            {
                Varyings output;
                output.positionCS = TransformObjectToHClip(input.positionOS.xyz);
                output.dirWS = input.positionOS.xyz;
                return output;
            }

            half4 frag(Varyings input) : SV_Target
            {
                float3 d = normalize(input.dirWS);
                half y = d.y;
                half3 sky = y >= 0
                    ? lerp(_HorizonColor.rgb, _TopColor.rgb, pow(saturate(y), 0.55h))
                    : lerp(_HorizonColor.rgb, _BottomColor.rgb, pow(saturate(-y), 0.65h));

                float3 sunD = normalize(_SunDir.xyz);
                half sunDot = dot(d, sunD);
                half sunDisc = smoothstep(_SunSize - 0.004h, _SunSize, sunDot);
                half sunHalo = pow(saturate(sunDot), 14.0h) * 0.35h;
                sky += _SunColor.rgb * (sunDisc + sunHalo);

                return half4(sky, 1.0h);
            }
            ENDHLSL
        }
    }
}
