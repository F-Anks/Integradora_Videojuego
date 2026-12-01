Shader "Nenesh/ComicToon"
{
    Properties
    {
        [MainTexture] _BaseMap("Base Map", 2D) = "white" {}
        [MainColor] _BaseColor("Base Color", Color) = (1, 1, 1, 1)
        _ShadowTint("Shadow Tint", Color) = (0.208, 0.157, 0.322, 1)
        _ShadowThreshold("Shadow Threshold", Range(-0.5, 0.9)) = 0.28
        _HighlightThreshold("Highlight Threshold", Range(0.2, 0.99)) = 0.72
        _BandSoftness("Band Softness", Range(0.005, 0.2)) = 0.03
        _HighlightBoost("Highlight Boost", Range(1.0, 1.5)) = 1.15

        [Header(HiFi Rush Comic Halftone)]
        _HalftoneScale("Halftone Dot Size (px)", Range(4.0, 24.0)) = 9.0
        _HalftoneStrength("Halftone Strength", Range(0.0, 1.0)) = 0.45

        [Header(Rim Light)]
        _RimColor("Rim Color", Color) = (1.0, 0.878, 0.51, 1)
        _RimPower("Rim Power", Range(1.0, 8.0)) = 3.2
        _RimStrength("Rim Strength", Range(0.0, 1.5)) = 0.65

        [Header(Cuphead Ink Outline)]
        _OutlineColor("Outline Color", Color) = (0.102, 0.078, 0.149, 1)
        _OutlineWidth("Outline Width", Range(0.0, 12.0)) = 2.6
    }

    SubShader
    {
        Tags
        {
            "RenderType" = "Opaque"
            "RenderPipeline" = "UniversalPipeline"
            "Queue" = "Geometry"
        }

        Pass
        {
            Name "ForwardLit"
            Tags { "LightMode" = "UniversalForward" }

            Cull Back
            ZWrite On
            ZTest LEqual

            HLSLPROGRAM
            #pragma target 2.0
            #pragma vertex vert
            #pragma fragment frag

            #pragma multi_compile _ _MAIN_LIGHT_SHADOWS _MAIN_LIGHT_SHADOWS_CASCADE _MAIN_LIGHT_SHADOWS_SCREEN
            #pragma multi_compile_fragment _ _SHADOWS_SOFT _SHADOWS_SOFT_LOW _SHADOWS_SOFT_MEDIUM _SHADOWS_SOFT_HIGH
            #pragma multi_compile_fog
            #pragma multi_compile_instancing

            #include "Packages/com.unity.render-pipelines.universal/ShaderLibrary/Core.hlsl"
            #include "Packages/com.unity.render-pipelines.universal/ShaderLibrary/Lighting.hlsl"

            TEXTURE2D(_BaseMap);
            SAMPLER(sampler_BaseMap);

            CBUFFER_START(UnityPerMaterial)
                float4 _BaseMap_ST;
                half4 _BaseColor;
                half4 _ShadowTint;
                half _ShadowThreshold;
                half _HighlightThreshold;
                half _BandSoftness;
                half _HighlightBoost;
                float _HalftoneScale;
                half _HalftoneStrength;
                half4 _RimColor;
                half _RimPower;
                half _RimStrength;
                half4 _OutlineColor;
                float _OutlineWidth;
            CBUFFER_END

            struct Attributes
            {
                float4 positionOS : POSITION;
                float3 normalOS : NORMAL;
                float2 uv : TEXCOORD0;
                UNITY_VERTEX_INPUT_INSTANCE_ID
            };

            struct Varyings
            {
                float4 positionCS : SV_POSITION;
                float3 positionWS : TEXCOORD0;
                half3 normalWS : TEXCOORD1;
                float2 uv : TEXCOORD2;
                half fogFactor : TEXCOORD3;
                float4 shadowCoord : TEXCOORD4;
                UNITY_VERTEX_INPUT_INSTANCE_ID
                UNITY_VERTEX_OUTPUT_STEREO
            };

            Varyings vert(Attributes input)
            {
                Varyings output = (Varyings)0;
                UNITY_SETUP_INSTANCE_ID(input);
                UNITY_TRANSFER_INSTANCE_ID(input, output);
                UNITY_INITIALIZE_VERTEX_OUTPUT_STEREO(output);

                VertexPositionInputs posInputs = GetVertexPositionInputs(input.positionOS.xyz);
                VertexNormalInputs normInputs = GetVertexNormalInputs(input.normalOS);

                output.positionCS = posInputs.positionCS;
                output.positionWS = posInputs.positionWS;
                output.normalWS = normInputs.normalWS;
                output.uv = TRANSFORM_TEX(input.uv, _BaseMap);
                output.fogFactor = ComputeFogFactor(posInputs.positionCS.z);

                #if defined(REQUIRES_VERTEX_SHADOW_COORD_INTERPOLATOR)
                    output.shadowCoord = GetShadowCoord(posInputs);
                #else
                    output.shadowCoord = float4(0, 0, 0, 0);
                #endif
                return output;
            }

            half4 frag(Varyings input) : SV_Target
            {
                UNITY_SETUP_INSTANCE_ID(input);
                UNITY_SETUP_STEREO_EYE_INDEX_POST_VERTEX(input);

                half4 tex = SAMPLE_TEXTURE2D(_BaseMap, sampler_BaseMap, input.uv);
                half3 albedo = tex.rgb * _BaseColor.rgb;

                half3 N = normalize(input.normalWS);
                half3 V = normalize(GetWorldSpaceViewDir(input.positionWS));

                #if defined(REQUIRES_VERTEX_SHADOW_COORD_INTERPOLATOR)
                    float4 shadowCoord = input.shadowCoord;
                #elif defined(MAIN_LIGHT_CALCULATE_SHADOWS)
                    float4 shadowCoord = TransformWorldToShadowCoord(input.positionWS);
                #else
                    float4 shadowCoord = float4(0, 0, 0, 0);
                #endif

                Light mainLight = GetMainLight(shadowCoord);
                half3 L = normalize(mainLight.direction);
                half rawNdotL = dot(N, L);
                half litTerm = saturate(rawNdotL * 0.5h + 0.5h) * mainLight.shadowAttenuation;

                // Stepped cel bands
                half midBand = smoothstep(_ShadowThreshold - _BandSoftness, _ShadowThreshold + _BandSoftness, litTerm);
                half hiBand = smoothstep(_HighlightThreshold - _BandSoftness, _HighlightThreshold + _BandSoftness, litTerm);

                // Screen-space 45-deg halftone comic dots near the shadow edge
                float2 screenPix = input.positionCS.xy / max(_HalftoneScale, 1.0);
                float2 rotGrid = float2(screenPix.x + screenPix.y, screenPix.x - screenPix.y) * 0.70710678;
                float dotDist = length(frac(rotGrid) - 0.5);
                half dotRadius = saturate(0.45 - (litTerm - _ShadowThreshold) * 1.4);
                half halftoneDot = step(dotDist, dotRadius) * _HalftoneStrength * (1.0h - midBand * 0.65h);

                half3 shadowColor = albedo * lerp(half3(1, 1, 1), _ShadowTint.rgb * 1.65h, 0.72h);
                half3 litColor = albedo * mainLight.color * lerp(1.0h, _HighlightBoost, hiBand);
                half3 cel = lerp(shadowColor, litColor, midBand);

                // Apply comic dots inside shadow zone
                cel = lerp(cel, shadowColor * 0.78h, halftoneDot);

                // Ambient sky bounce
                half3 ambientSH = SampleSH(N) * 0.25h * albedo;
                cel += ambientSH;

                // Crisp toon rim highlight
                half fresnel = 1.0h - saturate(dot(N, V));
                half rimMask = smoothstep(0.58h, 0.64h, pow(fresnel, _RimPower)) * saturate(litTerm + 0.25h);
                cel += _RimColor.rgb * rimMask * _RimStrength * mainLight.color;

                cel = MixFog(cel, input.fogFactor);
                return half4(cel, 1.0h);
            }
            ENDHLSL
        }

        Pass
        {
            Name "Outline"
            Tags { "LightMode" = "SRPDefaultUnlit" }

            Cull Front
            ZWrite On
            ZTest LEqual

            HLSLPROGRAM
            #pragma target 2.0
            #pragma vertex vertOutline
            #pragma fragment fragOutline
            #pragma multi_compile_fog
            #pragma multi_compile_instancing

            #include "Packages/com.unity.render-pipelines.universal/ShaderLibrary/Core.hlsl"

            CBUFFER_START(UnityPerMaterial)
                float4 _BaseMap_ST;
                half4 _BaseColor;
                half4 _ShadowTint;
                half _ShadowThreshold;
                half _HighlightThreshold;
                half _BandSoftness;
                half _HighlightBoost;
                float _HalftoneScale;
                half _HalftoneStrength;
                half4 _RimColor;
                half _RimPower;
                half _RimStrength;
                half4 _OutlineColor;
                float _OutlineWidth;
            CBUFFER_END

            struct Attributes
            {
                float4 positionOS : POSITION;
                float3 normalOS : NORMAL;
                UNITY_VERTEX_INPUT_INSTANCE_ID
            };

            struct Varyings
            {
                float4 positionCS : SV_POSITION;
                half fogFactor : TEXCOORD0;
                UNITY_VERTEX_INPUT_INSTANCE_ID
                UNITY_VERTEX_OUTPUT_STEREO
            };

            Varyings vertOutline(Attributes input)
            {
                Varyings output = (Varyings)0;
                UNITY_SETUP_INSTANCE_ID(input);
                UNITY_TRANSFER_INSTANCE_ID(input, output);
                UNITY_INITIALIZE_VERTEX_OUTPUT_STEREO(output);

                VertexPositionInputs posInputs = GetVertexPositionInputs(input.positionOS.xyz);
                float4 clipPos = posInputs.positionCS;
                float3 clipNorm = mul((float3x3)UNITY_MATRIX_VP, TransformObjectToWorldNormal(input.normalOS));
                float2 offset = normalize(clipNorm.xy + float2(1e-5, 1e-5)) * (_OutlineWidth * 0.0016) * clamp(clipPos.w, 0.5, 12.0);
                clipPos.xy += offset * (_ScreenParams.y / _ScreenParams.x > 0 ? float2(_ScreenParams.y / _ScreenParams.x, 1.0) : float2(1.0, 1.0));

                output.positionCS = clipPos;
                output.fogFactor = ComputeFogFactor(clipPos.z);
                return output;
            }

            half4 fragOutline(Varyings input) : SV_Target
            {
                UNITY_SETUP_INSTANCE_ID(input);
                half3 col = MixFog(_OutlineColor.rgb, input.fogFactor);
                return half4(col, 1.0h);
            }
            ENDHLSL
        }

        Pass
        {
            Name "ShadowCaster"
            Tags { "LightMode" = "ShadowCaster" }

            ZWrite On
            ZTest LEqual
            ColorMask 0
            Cull Back

            HLSLPROGRAM
            #pragma target 2.0
            #pragma vertex ShadowPassVertex
            #pragma fragment ShadowPassFragment
            #pragma multi_compile_instancing
            #pragma multi_compile_vertex _ _CASTING_PUNCTUAL_LIGHT_SHADOW

            #include "Packages/com.unity.render-pipelines.universal/ShaderLibrary/Core.hlsl"

            CBUFFER_START(UnityPerMaterial)
                float4 _BaseMap_ST;
                half4 _BaseColor;
                half4 _ShadowTint;
                half _ShadowThreshold;
                half _HighlightThreshold;
                half _BandSoftness;
                half _HighlightBoost;
                float _HalftoneScale;
                half _HalftoneStrength;
                half4 _RimColor;
                half _RimPower;
                half _RimStrength;
                half4 _OutlineColor;
                float _OutlineWidth;
            CBUFFER_END

            TEXTURE2D(_BaseMap);
            SAMPLER(sampler_BaseMap);
            #include "Packages/com.unity.render-pipelines.universal/ShaderLibrary/SurfaceInput.hlsl"
            #include "Packages/com.unity.render-pipelines.universal/Shaders/ShadowCasterPass.hlsl"
            ENDHLSL
        }
    }
}
