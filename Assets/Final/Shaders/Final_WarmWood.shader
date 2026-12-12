Shader "CG/Final_WarmWood"
{
    Properties
    {
        _BaseMap ("Base Map", 2D) = "white" {}
        _BaseColor ("Base Color", Color) = (1, 1, 1, 1)

        _ShadowColor ("Shadow Color", Color) = (0.65, 0.7, 0.8, 1)
        _LightColor ("Light Color", Color) = (1, 0.9, 0.75, 1)

        _Ambient ("Ambient", Range(0, 1)) = 0.25
        _Shininess ("Shininess", Range(1, 128)) = 16
        _SpecStrength ("Specular Strength", Range(0, 1)) = 0.1

        _HalfLambert ("Half Lambert", Range(0, 1)) = 1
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

            TEXTURE2D(_BaseMap);
            SAMPLER(sampler_BaseMap);

            CBUFFER_START(UnityPerMaterial)
                float4 _BaseMap_ST;
                float4 _BaseColor;
                float4 _ShadowColor;
                float4 _LightColor;

                float _Ambient;
                float _Shininess;
                float _SpecStrength;
                float _HalfLambert;
            CBUFFER_END

            struct Attributes
            {
                float4 positionOS : POSITION;
                float3 normalOS : NORMAL;
                float2 uv : TEXCOORD0;
            };

            struct Varyings
            {
                float4 positionCS : SV_POSITION;
                float3 positionWS : TEXCOORD0;
                float3 normalWS : TEXCOORD1;
                float2 uv : TEXCOORD2;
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

                OUT.uv = TRANSFORM_TEX(IN.uv, _BaseMap);

                return OUT;
            }

            float3 CalculateLight(
                float3 N, float3 V,
                float3 albedo, Light light)
            {
                float3 L = normalize(light.direction);
                float3 H = SafeNormalize(L + V);

                float ndotl = dot(N, L);

                // 기존 Lambert 확산 반사
                float lambert = saturate(ndotl);

                // 기말 추가 구현 1: Half Lambert
                float halfLambert =
                    saturate(ndotl * 0.5 + 0.5);

                halfLambert *= halfLambert;

                // 기존 방식과 변경 방식의 비교
                float diffuse = lerp(
                    lambert, halfLambert, _HalfLambert
                );

                // 기말 추가 구현 2: 명암에 따른 색상 보간
                float3 tone = lerp(
                    _ShadowColor.rgb,
                    _LightColor.rgb,
                    diffuse
                );

                // Blinn-Phong 정반사
                float specular = pow(
                    saturate(dot(N, H)), _Shininess
                );

                specular *= step(0.0001, lambert);

                float3 color =
                    albedo * tone * diffuse
                    + specular * _SpecStrength;

                return color * light.color
                    * light.distanceAttenuation
                    * light.shadowAttenuation;
            }

            half4 frag(Varyings IN) : SV_Target
            {
                float3 N = normalize(IN.normalWS);

                float3 V =
                    GetWorldSpaceNormalizeViewDir(IN.positionWS);

                // 양면 렌더링 시 법선 방향 보정
                if (dot(N, V) < 0)
                {
                    N = -N;
                }

                // 기존 표적 텍스처 읽기
                float3 albedo = SAMPLE_TEXTURE2D(
                    _BaseMap, sampler_BaseMap, IN.uv
                ).rgb * _BaseColor.rgb;

                InputData inputData = (InputData)0;
                inputData.positionWS = IN.positionWS;
                inputData.normalWS = N;
                inputData.viewDirectionWS = V;

                inputData.normalizedScreenSpaceUV =
                    GetNormalizedScreenSpaceUV(IN.positionCS);

                // 주변광
                float3 color =
                    albedo * _ShadowColor.rgb * _Ambient;

                // 주 광원
                Light mainLight = GetMainLight();

                color += CalculateLight(
                    N, V, albedo, mainLight
                );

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

                    color += CalculateLight(
                        N, V, albedo, light);
                }

                #endif

                // Point Light 등 추가 광원 계산
                #if defined(_ADDITIONAL_LIGHTS) || USE_CLUSTER_LIGHT_LOOP

                uint pixelLightCount =
                    GetAdditionalLightsCount();

                LIGHT_LOOP_BEGIN(pixelLightCount)

                    Light light = GetAdditionalLight(
                        lightIndex, IN.positionWS,
                        half4(1, 1, 1, 1));

                    color += CalculateLight(
                        N, V, albedo, light);

                LIGHT_LOOP_END

                #endif

                return half4(color, 1);
            }

            ENDHLSL
        }
    }
}