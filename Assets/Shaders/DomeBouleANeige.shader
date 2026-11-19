Shader "Custom/URP/DomeBouleANeige"
{
    Properties
    {
        _CouleurBase ("Couleur Cristal", Color) = (0.86, 0.93, 0.97, 1.0)
        [HDR] _CouleurEnergie ("Couleur Energie Contour", Color) = (0.45, 0.94, 0.87, 1.0)
        [HDR] _CouleurBrume ("Couleur Brume Interne", Color) = (0.98, 0.82, 0.35, 1.0)
        _PuissanceFresnel ("Epaisseur Contour", Range(0.5, 5.0)) = 2.0
        _VitesseFlux ("Vitesse Brume", Float) = 0.4
    }

    SubShader
    {
        Tags { "RenderType"="Opaque" "RenderPipeline"="UniversalPipeline" "Queue"="Geometry" }
        LOD 100

        Pass
        {
            Name "ForwardLit"
            Tags { "LightMode"="UniversalForward" }

            HLSLPROGRAM
            #pragma vertex vert
            #pragma fragment frag
            #pragma multi_compile _ _MAIN_LIGHT_SHADOWS _MAIN_LIGHT_SHADOWS_CASCADE

            #include "Packages/com.unity.render-pipelines.universal/ShaderLibrary/Core.hlsl"
            #include "Packages/com.unity.render-pipelines.universal/ShaderLibrary/Lighting.hlsl"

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
                float3 normalWS : TEXCOORD1;
                float3 positionOS : TEXCOORD2;
                UNITY_VERTEX_OUTPUT_STEREO
            };

            CBUFFER_START(UnityPerMaterial)
                float4 _CouleurBase;
                float4 _CouleurEnergie;
                float4 _CouleurBrume;
                float _PuissanceFresnel;
                float _VitesseFlux;
            CBUFFER_END

            // Bruit procédural 3D léger pour l'effet de tourbillon magique
            float BrumeProcedurale(float3 p, float t)
            {
                float v = sin(p.x * 12.0 + t) * cos(p.y * 12.0 - t * 0.8) * sin(p.z * 12.0 + t * 0.5);
                return saturate(v * 0.5 + 0.5);
            }

            Varyings vert(Attributes input)
            {
                Varyings output;
                UNITY_SETUP_INSTANCE_ID(input);
                UNITY_INITIALIZE_VERTEX_OUTPUT_STEREO(output);

                VertexPositionInputs posInputs = GetVertexPositionInputs(input.positionOS.xyz);
                VertexNormalInputs normInputs = GetVertexNormalInputs(input.normalOS);

                output.positionCS = posInputs.positionCS;
                output.positionWS = posInputs.positionWS;
                output.normalWS = normInputs.normalWS;
                output.positionOS = input.positionOS.xyz;
                return output;
            }

            half4 frag(Varyings input) : SV_Target
            {
                UNITY_SETUP_STEREO_EYE_INDEX_POST_VERTEX(input);

                float3 normal = normalize(input.normalWS);
                float3 viewDir = normalize(GetWorldSpaceViewDir(input.positionWS));

                // Éclairage de base
                Light mainLight = GetMainLight();
                float NdotL = saturate(dot(normal, mainLight.direction));
                float3 baseLit = _CouleurBase.rgb * (SampleSH(normal) + mainLight.color * NdotL * 0.7);

                // Contour énergétique (Fresnel)
                float fresnel = pow(1.0 - saturate(dot(normal, viewDir)), _PuissanceFresnel);
                float3 haloContour = _CouleurEnergie.rgb * fresnel * 1.3;

                // Tourbillon magique interne (façon boule à neige)
                float tourbillon = BrumeProcedurale(input.positionOS, _Time.y * _VitesseFlux);
                float3 brumeInterne = _CouleurBrume.rgb * pow(tourbillon, 3.0) * 0.55;

                return half4(baseLit + haloContour + brumeInterne, 1.0);
            }
            ENDHLSL
        }
        // Génère l'ombre portée du dôme sur le lac et sur le plan réel en RA
        UsePass "Universal Render Pipeline/Lit/ShadowCaster"
    }
}