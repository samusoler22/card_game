// Sombreado por tonos: tres bandas de luz, borde iluminado y disolución de holograma.
Shader "CardGame/Tonos"
{
    Properties
    {
        [MainColor] _BaseColor ("Color", Color) = (1,1,1,1)
        [HDR] _Emission ("Brillo", Color) = (0,0,0,1)
        _Shade ("Tono en sombra", Color) = (0.30,0.33,0.52,1)
        _Mid ("Tono medio", Color) = (0.68,0.70,0.82,1)
        _Rim ("Fuerza del borde", Range(0,2)) = 0.45
        _Flash ("Destello", Range(0,1)) = 0
        _Reveal ("Materializado", Range(0,1)) = 1
        _RevealBase ("Altura del piso", Float) = 0
        _RevealHeight ("Altura del modelo", Float) = 1.6
        [HDR] _Hologram ("Color de holograma", Color) = (0.3,1.6,2.4,1)
    }
    SubShader
    {
        Tags { "RenderType"="Opaque" "RenderPipeline"="UniversalPipeline" "Queue"="Geometry" }

        HLSLINCLUDE
        #include "Packages/com.unity.render-pipelines.universal/ShaderLibrary/Core.hlsl"
        CBUFFER_START(UnityPerMaterial)
            half4 _BaseColor, _Emission, _Shade, _Mid, _Hologram;
            half _Rim, _Flash, _Reveal;
            float _RevealBase, _RevealHeight;
        CBUFFER_END

        // Recorta lo que todavía no se materializó. Devuelve 1 cerca del frente de avance.
        half Reveal(float3 positionWS)
        {
            if (_Reveal >= 1) return 0;
            float cells = frac(sin(dot(floor(positionWS * 22), float3(12.98, 78.23, 37.71))) * 43758.5);
            float edge = _RevealBase + _Reveal * (_RevealHeight + 0.35) - cells * 0.3;
            clip(edge - positionWS.y);
            return saturate(1 - (edge - positionWS.y) * 5);
        }
        ENDHLSL

        Pass
        {
            Name "Forward"
            Tags { "LightMode"="UniversalForward" }
            HLSLPROGRAM
            #pragma vertex Vert
            #pragma fragment Frag
            #pragma multi_compile _ _MAIN_LIGHT_SHADOWS _MAIN_LIGHT_SHADOWS_CASCADE _MAIN_LIGHT_SHADOWS_SCREEN
            #pragma multi_compile_fragment _ _SHADOWS_SOFT _SHADOWS_SOFT_LOW _SHADOWS_SOFT_MEDIUM _SHADOWS_SOFT_HIGH
            #pragma multi_compile_fragment _ _SCREEN_SPACE_OCCLUSION
            #include "Packages/com.unity.render-pipelines.universal/ShaderLibrary/Lighting.hlsl"

            struct Attributes { float4 positionOS : POSITION; float3 normalOS : NORMAL; };
            struct Varyings { float4 positionCS : SV_POSITION; float3 positionWS : TEXCOORD0; half3 normalWS : TEXCOORD1; };

            Varyings Vert(Attributes v)
            {
                Varyings o;
                o.positionWS = TransformObjectToWorld(v.positionOS.xyz);
                o.positionCS = TransformWorldToHClip(o.positionWS);
                o.normalWS = TransformObjectToWorldNormal(v.normalOS);
                return o;
            }

            half4 Frag(Varyings i) : SV_Target
            {
                half front = Reveal(i.positionWS);
                half3 normal = normalize(i.normalWS);
                half3 view = GetWorldSpaceNormalizeViewDir(i.positionWS);
                #if defined(_MAIN_LIGHT_SHADOWS_SCREEN)
                    float4 shadowCoord = ComputeScreenPos(i.positionCS);
                #else
                    float4 shadowCoord = TransformWorldToShadowCoord(i.positionWS);
                #endif
                Light light = GetMainLight(shadowCoord);
                half occlusion = 1;
                #if defined(_SCREEN_SPACE_OCCLUSION)
                    occlusion = SampleAmbientOcclusion(GetNormalizedScreenSpaceUV(i.positionCS));
                #endif

                half lit = dot(normal, light.direction) * smoothstep(0.35h, 0.65h, light.shadowAttenuation);
                half3 tone = lerp(_Shade.rgb, _Mid.rgb, smoothstep(0.08, 0.14, lit));
                tone = lerp(tone, half3(1,1,1), smoothstep(0.52, 0.58, lit));
                half3 color = _BaseColor.rgb * tone * light.color * lerp(0.72h, 1.0h, occlusion);

                half rim = smoothstep(0.62, 0.72, 1 - saturate(dot(normal, view))) * saturate(normal.y + 0.4);
                color += rim * _Rim * (_BaseColor.rgb * 0.6 + 0.12);
                color += _Emission.rgb;
                color = lerp(color, half3(2.2, 2.2, 2.2), _Flash);

                half scan = 0.75 + 0.25 * step(0.5, frac(i.positionWS.y * 28 - _Time.y * 3));
                color = lerp(color, _Hologram.rgb * scan, saturate(front + (1 - _Reveal) * 0.6));
                return half4(color, 1);
            }
            ENDHLSL
        }

        Pass
        {
            Name "ShadowCaster"
            Tags { "LightMode"="ShadowCaster" }
            ColorMask 0
            HLSLPROGRAM
            #pragma vertex Vert
            #pragma fragment Frag
            #include "Packages/com.unity.render-pipelines.universal/ShaderLibrary/Shadows.hlsl"
            float3 _LightDirection;
            struct Attributes { float4 positionOS : POSITION; float3 normalOS : NORMAL; };
            struct Varyings { float4 positionCS : SV_POSITION; float3 positionWS : TEXCOORD0; };
            Varyings Vert(Attributes v)
            {
                Varyings o;
                o.positionWS = TransformObjectToWorld(v.positionOS.xyz);
                o.positionCS = ApplyShadowClamping(TransformWorldToHClip(ApplyShadowBias(o.positionWS, TransformObjectToWorldNormal(v.normalOS), _LightDirection)));
                return o;
            }
            half4 Frag(Varyings i) : SV_Target { Reveal(i.positionWS); return 0; }
            ENDHLSL
        }

        Pass
        {
            Name "DepthNormals"
            Tags { "LightMode"="DepthNormals" }
            HLSLPROGRAM
            #pragma vertex Vert
            #pragma fragment Frag
            struct Attributes { float4 positionOS : POSITION; float3 normalOS : NORMAL; };
            struct Varyings { float4 positionCS : SV_POSITION; float3 positionWS : TEXCOORD0; half3 normalWS : TEXCOORD1; };
            Varyings Vert(Attributes v)
            {
                Varyings o;
                o.positionWS = TransformObjectToWorld(v.positionOS.xyz);
                o.positionCS = TransformWorldToHClip(o.positionWS);
                o.normalWS = TransformObjectToWorldNormal(v.normalOS);
                return o;
            }
            half4 Frag(Varyings i) : SV_Target { Reveal(i.positionWS); return half4(normalize(i.normalWS), 0); }
            ENDHLSL
        }

        Pass
        {
            Name "DepthOnly"
            Tags { "LightMode"="DepthOnly" }
            ColorMask R
            HLSLPROGRAM
            #pragma vertex Vert
            #pragma fragment Frag
            struct Varyings { float4 positionCS : SV_POSITION; float3 positionWS : TEXCOORD0; };
            Varyings Vert(float4 positionOS : POSITION)
            {
                Varyings o;
                o.positionWS = TransformObjectToWorld(positionOS.xyz);
                o.positionCS = TransformWorldToHClip(o.positionWS);
                return o;
            }
            half4 Frag(Varyings i) : SV_Target { Reveal(i.positionWS); return i.positionCS.z; }
            ENDHLSL
        }
    }
}
