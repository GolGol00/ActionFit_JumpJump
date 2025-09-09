Shader "Unlit/URP_Water_Mobile"
{
    Properties
    {
        _BaseColor      ("Base Color", Color) = (0.1, 0.4, 0.5, 0.6)
        _MainTex        ("Albedo (RGB) / Flow Mask (A)", 2D) = "white" {}
        _MainTiling     ("Main Tiling", Vector) = (1,1,0,0)

        _NormalA        ("Normal A", 2D) = "bump" {}
        _NormalB        ("Normal B", 2D) = "bump" {}
        _PanA           ("Pan A (xy dir)", Vector) = (1, 0, 0, 0)
        _PanB           ("Pan B (xy dir)", Vector) = (0.2, 0.8, 0, 0)
        _SpeedA         ("Speed A", Float) = 0.2
        _SpeedB         ("Speed B", Float) = 0.35
        _NormalStrength ("Normal Strength", Range(0,2)) = 1.0

        _Distortion     ("UV Distortion", Range(0,1)) = 0.2
        _FresnelColor   ("Fresnel Color", Color) = (0.6, 0.9, 1, 0.8)
        _FresnelPower   ("Fresnel Power", Range(0.5, 8)) = 3
        _Alpha          ("Global Alpha", Range(0,1)) = 0.65

        [Toggle(_VERTEX_WAVE)] _VertexWave ("Vertex Waves", Float) = 0
        _WaveAmp        ("Wave Amplitude", Range(0,0.1)) = 0.02
        _WaveFreq       ("Wave Frequency", Float) = 2.0
        _WaveSpeed      ("Wave Speed", Float) = 1.0
    }

    SubShader
    {
        Tags
        {
            "RenderPipeline"="UniversalPipeline"
            "Queue"="Transparent"
            "RenderType"="Transparent"
            "IgnoreProjector"="True"
        }

        Blend SrcAlpha OneMinusSrcAlpha
        ZWrite Off
        Cull Back

        Pass
        {
            Name "UnlitWater"
            Tags { "LightMode"="UniversalForward" }

            HLSLPROGRAM
            #pragma vertex   vert
            #pragma fragment frag
            #pragma target 2.0
            #pragma multi_compile_instancing
            #pragma shader_feature_local _VERTEX_WAVE

            #include "Packages/com.unity.render-pipelines.universal/ShaderLibrary/Core.hlsl"

            struct Attributes
            {
                float4 positionOS : POSITION;
                float2 uv         : TEXCOORD0;
                float3 normalOS   : NORMAL;
                UNITY_VERTEX_INPUT_INSTANCE_ID
            };

            struct Varyings
            {
                float4 positionHCS : SV_POSITION;
                float2 uv          : TEXCOORD0;
                float3 normalWS    : TEXCOORD1;
                float3 viewDirWS   : TEXCOORD2;
                UNITY_VERTEX_OUTPUT_STEREO
            };

            TEXTURE2D(_MainTex);  SAMPLER(sampler_MainTex);
            TEXTURE2D(_NormalA);  SAMPLER(sampler_NormalA);
            TEXTURE2D(_NormalB);  SAMPLER(sampler_NormalB);

            CBUFFER_START(UnityPerMaterial)
                half4 _BaseColor;
                float4 _MainTex_ST;
                float4 _MainTiling;

                float4 _PanA;
                float4 _PanB;
                half   _SpeedA;
                half   _SpeedB;
                half   _NormalStrength;

                half   _Distortion;
                half4  _FresnelColor;
                half   _FresnelPower;
                half   _Alpha;

                half   _WaveAmp;
                half   _WaveFreq;
                half   _WaveSpeed;
            CBUFFER_END

            inline half3 UnpackNormalCheap(half4 c, half strength)
            {
                half3 n;
                n.xy = c.ag * 2.0h - 1.0h;
                n.xy *= strength;
                n.z = sqrt(saturate(1.0h - dot(n.xy, n.xy)));
                return n;
            }

            Varyings vert (Attributes v)
            {
                Varyings o;
                UNITY_SETUP_INSTANCE_ID(v);
                UNITY_INITIALIZE_VERTEX_OUTPUT_STEREO(o);

                float3 posOS = v.positionOS.xyz;

                #if _VERTEX_WAVE
                float t = _Time.y * _WaveSpeed;
                float w = sin(v.uv.x * _WaveFreq + t) + sin(v.uv.y * _WaveFreq - t);
                posOS.y += w * _WaveAmp;
                #endif

                float3 posWS = TransformObjectToWorld(posOS);
                o.positionHCS = TransformWorldToHClip(posWS);

                float3 nWS = TransformObjectToWorldNormal(v.normalOS);
                o.normalWS = normalize(nWS);

                o.viewDirWS = GetWorldSpaceNormalizeViewDir(posWS);

                float2 uv = TRANSFORM_TEX(v.uv, _MainTex);
                uv *= _MainTiling.xy;
                o.uv = uv;

                return o;
            }

            half4 frag (Varyings i) : SV_Target
            {
                float2 uvA = i.uv + (_PanA.xy * _SpeedA) * _Time.y;
                float2 uvB = i.uv + (_PanB.xy * _SpeedB) * _Time.y;

                half4 nAtex = SAMPLE_TEXTURE2D(_NormalA, sampler_NormalA, uvA);
                half4 nBtex = SAMPLE_TEXTURE2D(_NormalB, sampler_NormalB, uvB);
                half3 nA = UnpackNormalCheap(nAtex, _NormalStrength);
                half3 nB = UnpackNormalCheap(nBtex, _NormalStrength);
                half3 n  = normalize(nA + nB);

                float2 flowUV = i.uv + n.xy * _Distortion;
                half3 baseRGB = SAMPLE_TEXTURE2D(_MainTex, sampler_MainTex, flowUV).rgb;

                half ndotv = saturate(dot(normalize(i.normalWS), normalize(i.viewDirWS)));
                half fres  = pow(1.0h - ndotv, _FresnelPower);

                half3 color = baseRGB * _BaseColor.rgb;
                color = lerp(color, _FresnelColor.rgb, fres * _FresnelColor.a);

                half alpha = saturate(_BaseColor.a * _Alpha);

                return half4(color, alpha);
            }
            ENDHLSL
        }
    }

    FallBack "Hidden/InternalErrorShader"
}
