Shader "CG/Final_MetalRim"
{
    Properties
    {
        _BaseColor ("Base Color", Color) = (0.35, 0.4, 0.45, 1)
        _SpecColor ("Specular Color", Color) = (1, 1, 1, 1)
        _Shininess ("Shininess", Range(1, 128)) = 48
        _Ambient ("Ambient", Range(0, 1)) = 0.15
        _SpecStrength ("Specular Strength", Range(0, 2)) = 0.8

        _RimColor ("Rim Color", Color) = (0.5, 0.7, 1, 1)
        _RimPower ("Rim Power", Range(1, 8)) = 3
        _RimStrength ("Rim Strength", Range(0, 2)) = 0.35
    }

    SubShader
    {
        Tags
        {
            "RenderType" = "Opaque"
            "RenderPipeline" = "UniversalPipeline"
        }

        Pass
        {
            Tags { "LightMode" = "UniversalForwardOnly" }

            Cull Off

            HLSLPROGRAM

            #pragma vertex vert
            #pragma fragment frag
            #pragma multi_compile _ _ADDITIONAL_LIGHTS
            #pragma multi_compile _ _CLUSTER_LIGHT_LOOP

            #include "Packages/com.unity.render-pipelines.universal/ShaderLibrary/Core.hlsl"
            #include "Packages/com.unity.render-pipelines.universal/ShaderLibrary/Lighting.hlsl"

            CBUFFER_START(UnityPerMaterial)
                float4 _BaseColor;
                float4 _SpecColor;
                float _Shininess;
                float _Ambient;
                float _SpecStrength;

                float4 _RimColor;
                float _RimPower;
                float _RimStrength;
            CBUFFER_END

            struct Attributes
            {
                float4 positionOS : POSITION;
                float3 normalOS : NORMAL;
            };

            struct Varyings
            {
                float4 positionCS : SV_POSITION;
                float3 positionWS : TEXCOORD0;
                float3 normalWS : TEXCOORD1;
            };

            Varyings vert(Attributes IN)
            {
                Varyings OUT;

                OUT.positionWS =
                    TransformObjectToWorld(IN.positionOS.xyz);

                OUT.positionCS =
                    TransformWorldToHClip(OUT.positionWS);

                OUT.normalWS =
                    TransformObjectToWorldNormal(IN.normalOS);

                return OUT;
            }

            // Blinn-Phong 조명 계산
            float3 CalculateLight(float3 N, float3 V, Light light)
            {
                float3 L = normalize(light.direction);
                float3 H = SafeNormalize(L + V);

                // 확산 반사
                float diffuse = saturate(dot(N, L));

                // 정반사
                float specular = pow(
                    saturate(dot(N, H)), _Shininess
                );

                specular *= step(0.0001, diffuse);

                float3 color =
                    _BaseColor.rgb * diffuse +
                    _SpecColor.rgb * specular * _SpecStrength;

                return color * light.color
                    * light.distanceAttenuation
                    * light.shadowAttenuation;
            }

            half4 frag(Varyings IN) : SV_Target
            {
                float3 N = normalize(IN.normalWS);
                float3 V =
                    GetWorldSpaceNormalizeViewDir(IN.positionWS);

                InputData inputData = (InputData)0;
                inputData.positionWS = IN.positionWS;
                inputData.normalWS = N;
                inputData.viewDirectionWS = V;
                inputData.normalizedScreenSpaceUV =
                    GetNormalizedScreenSpaceUV(IN.positionCS);

                // 주변광
                float3 color = _BaseColor.rgb * _Ambient;

                // 주 광원
                Light mainLight = GetMainLight();
                color += CalculateLight(N, V, mainLight);

                // Forward+ 추가 방향광
                #if USE_CLUSTER_LIGHT_LOOP
                UNITY_LOOP
                for (uint lightIndex = 0;
                    lightIndex < min(
                        URP_FP_DIRECTIONAL_LIGHTS_COUNT,
                        MAX_VISIBLE_LIGHTS);
                    lightIndex++)
                {
                    Light light = GetAdditionalLight(
                        lightIndex, IN.positionWS,
                        half4(1, 1, 1, 1));

                    color += CalculateLight(N, V, light);
                }
                #endif

                // Point Light 등의 추가 광원
                #if defined(_ADDITIONAL_LIGHTS) || USE_CLUSTER_LIGHT_LOOP

                uint pixelLightCount =
                    GetAdditionalLightsCount();

                LIGHT_LOOP_BEGIN(pixelLightCount)

                    Light light = GetAdditionalLight(
                        lightIndex, IN.positionWS,
                        half4(1, 1, 1, 1));

                    color += CalculateLight(N, V, light);

                LIGHT_LOOP_END

                #endif

                // 기말 추가 구현: Rim Lighting
                float rim = pow(
                    1.0 - saturate(dot(N, V)),
                    _RimPower
                );

                color +=
                    _RimColor.rgb * rim * _RimStrength;

                return half4(color, 1);
            }

            ENDHLSL
        }
    }
}