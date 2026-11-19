Shader "Custom/URP/WaterShader"
{
    Properties
    {
        [Header(Couleurs de l Eau)]
        _CouleurEauClaire ("Eau Turquoise Claire", Color) = (0.58, 0.94, 0.98, 0.92)
        _CouleurEauFoncee ("Taches Eau Profonde", Color) = (0.44, 0.86, 0.95, 0.92)
        _CouleurEcume ("Couleur Ecume Blanche", Color) = (0.94, 0.99, 1.0, 1.0)

        [Header(Cellules et Taches d Eau)]
        _EchelleTaches ("Taille Taches Fond", Float) = 3.5
        _VitesseAnimation ("Vitesse Animation", Float) = 0.25

        [Header(Ecume des Objets et Berges)]
        _EpaisseurEcumeObjets ("Largeur Ecume Objets", Range(0.01, 0.5)) = 0.14
        _LargeurEcumeBord ("Largeur Ecume Berge", Range(0.01, 0.25)) = 0.09
        _EchelleBullesEcume ("Taille Trous Voronoi Ecume", Float) = 16.0
        _DensiteTrous ("Taille des Trous dans l Ecume", Range(0.1, 0.9)) = 0.48
    }

    SubShader
    {
        Tags { "RenderType"="Transparent" "RenderPipeline"="UniversalPipeline" "Queue"="Transparent" }
        LOD 100

        Pass
        {
            Name "ForwardLit"
            Tags { "LightMode"="UniversalForward" }
            Blend SrcAlpha OneMinusSrcAlpha
            ZWrite On

            HLSLPROGRAM
            #pragma vertex vert
            #pragma fragment frag
            #pragma multi_compile _ _MAIN_LIGHT_SHADOWS _MAIN_LIGHT_SHADOWS_CASCADE
            #pragma multi_compile_fragment _ _SHADOWS_SOFT

            #include "Packages/com.unity.render-pipelines.universal/ShaderLibrary/Core.hlsl"
            #include "Packages/com.unity.render-pipelines.universal/ShaderLibrary/Lighting.hlsl"
            #include "Packages/com.unity.render-pipelines.universal/ShaderLibrary/DeclareDepthTexture.hlsl"

            struct Attributes
            {
                float4 positionOS : POSITION;
                float3 normalOS : NORMAL;
                UNITY_VERTEX_INPUT_INSTANCE_ID
            };

            struct Varyings
            {
                float4 positionCS : SV_POSITION;
                float3 positionWS : TEXCOORD0;
                float3 normalWS : TEXCOORD1;
                float4 shadowCoord : TEXCOORD2;
                float3 positionOS : TEXCOORD3;
                float4 screenPos : TEXCOORD4;
                UNITY_VERTEX_OUTPUT_STEREO
            };

            CBUFFER_START(UnityPerMaterial)
                float4 _CouleurEauClaire;
                float4 _CouleurEauFoncee;
                float4 _CouleurEcume;
                float _EchelleTaches;
                float _VitesseAnimation;
                float _EpaisseurEcumeObjets;
                float _LargeurEcumeBord;
                float _EchelleBullesEcume;
                float _DensiteTrous;
            CBUFFER_END

            // Fonction Voronoi 2D lisse pour les taches arrondies et les bulles d'écume
            float2 Hash22(float2 p)
            {
                p = float2(dot(p, float2(127.1, 311.7)), dot(p, float2(269.5, 183.3)));
                return frac(sin(p) * 43758.5453);
            }

            float VoronoiLisse(float2 uv, float temps)
            {
                float2 n = floor(uv);
                float2 f = frac(uv);
                float distMin = 8.0;

                for (int j = -1; j <= 1; j++)
                {
                    for (int i = -1; i <= 1; i++)
                    {
                        float2 g = float2(float(i), float(j));
                        float2 o = Hash22(n + g);
                        o = 0.5 + 0.42 * sin(temps + 6.2831 * o);
                        float2 r = g + o - f;
                        float d = dot(r, r);
                        distMin = min(distMin, d);
                    }
                }
                return sqrt(distMin);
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
                output.shadowCoord = GetShadowCoord(posInputs);
                output.screenPos = ComputeScreenPos(posInputs.positionCS);
                return output;
            }

            half4 frag(Varyings input) : SV_Target
            {
                UNITY_SETUP_STEREO_EYE_INDEX_POST_VERTEX(input);

                float2 coordDisque = input.positionOS.xz;
                float distCentre = length(coordDisque) * 2.0;
                float t = _Time.y * _VitesseAnimation;

                // 1. Grandes taches arrondies douces dans l'eau (style toon de la référence)
                float voronoiFond = VoronoiLisse(coordDisque * _EchelleTaches + float2(t * 0.15, -t * 0.1), t * 0.6);
                float masqueTachesFond = smoothstep(0.42, 0.58, voronoiFond);
                float4 couleurBaseEau = lerp(_CouleurEauFoncee, _CouleurEauClaire, masqueTachesFond);

                // 2. Détection de profondeur (tous les objets plongés dans l'eau)
                float2 screenUV = input.screenPos.xy / input.screenPos.w;
                float rawDepth = SampleSceneDepth(screenUV);
                float sceneEyeDepth = LinearEyeDepth(rawDepth, _ZBufferParams);
                float surfaceEyeDepth = input.screenPos.w;
                float diffProfondeur = sceneEyeDepth - surfaceEyeDepth;

                // Adaptation automatique à l'échelle du parent en RA
                float echelleGlobale = length(unity_ObjectToWorld._m00_m10_m20);
                float maxProfondeur = _EpaisseurEcumeObjets * echelleGlobale;

                // Ratio normalisé (0 au contact exact de l'objet, 1 à la limite extérieure de l'écume)
                float ratioObjet = saturate(diffProfondeur / max(maxProfondeur, 0.0001));
                float estDansZoneObjet = step(0.0001, diffProfondeur) * (1.0 - step(1.0, ratioObjet));

                // 3. Zone du bord extérieur du disque (la berge)
                float distBerge = saturate((1.0 - distCentre) / max(_LargeurEcumeBord, 0.001));
                float estDansZoneBerge = 1.0 - step(1.0, distBerge);

                // Combine la proximité des objets et de la berge (0 = collé à l'objet/berge, 1 = loin)
                float proximite = 1.0;
                if (estDansZoneObjet > 0.5) proximite = min(proximite, ratioObjet);
                if (estDansZoneBerge > 0.5) proximite = min(proximite, distBerge);

                // 4. Motif d'écume cellulaire (liseré plein au contact + bulles Voronoi percées autour)
                float voronoiEcume = VoronoiLisse(coordDisque * _EchelleBullesEcume, t * 1.4);
                
                // Liseré blanc continu juste contre l'objet/berge (proximite < 0.22)
                float lisereContact = 1.0 - smoothstep(0.18, 0.26, proximite);
                
                // Bulles Voronoi entre 0.22 et 1.0 : les centres des cellules Voronoi deviennent transparents (trous bleus)
                float seuilBulle = lerp(0.15, _DensiteTrous, proximite);
                float masqueBulles = smoothstep(seuilBulle - 0.04, seuilBulle + 0.04, voronoiEcume) * (1.0 - smoothstep(0.85, 1.0, proximite));

                float masqueEcumeFinal = saturate(lisereContact + masqueBulles);

                // Application de l'écume blanche nette
                float3 albedo = lerp(couleurBaseEau.rgb, _CouleurEcume.rgb, masqueEcumeFinal);
                float alpha = lerp(couleurBaseEau.a, 1.0, masqueEcumeFinal);

                // Éclairage doux + ombres portées
                Light mainLight = GetMainLight(input.shadowCoord);
                float NdotL = saturate(dot(normalize(input.normalWS), mainLight.direction));
                float ombre = lerp(0.65, 1.0, mainLight.shadowAttenuation);
                float3 eclairage = SampleSH(normalize(input.normalWS)) * 0.6 + mainLight.color * (0.4 + 0.6 * NdotL) * ombre;

                return half4(albedo * eclairage, alpha);
            }
            ENDHLSL
        }
    }
}