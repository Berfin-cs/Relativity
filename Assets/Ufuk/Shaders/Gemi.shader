// Geminin ışıklandırması. Unity'nin hazır Lit shader'ı web sürümünde hata
// verdiği için kullanılmıyor; bu shader her platformda aynı görünür.
// Dokular boş bırakılırsa düz renkli basit gemiyi de çizer.
Shader "Ufuk/Gemi"
{
    Properties
    {
        _Color ("Renk", Color) = (1,1,1,1)
        _MainTex ("Yuzey rengi", 2D) = "white" {}
        [Normal] _BumpMap ("Yuzey puruzu", 2D) = "bump" {}
        _MetalTex ("Metal (R) ve parlaklik (A)", 2D) = "black" {}
        _IsikTex ("Pencere isiklari", 2D) = "black" {}
        _IsikGucu ("Pencere isik gucu", Range(0,3)) = 1
    }
    SubShader
    {
        Tags { "RenderType"="Opaque" "Queue"="Geometry" }
        Cull Off
        Pass
        {
            CGPROGRAM
            #pragma vertex vert
            #pragma fragment frag
            #pragma target 3.0
            #include "UnityCG.cginc"

            float4 _Color;
            float _IsikGucu;
            sampler2D _MainTex, _BumpMap, _MetalTex, _IsikTex;

            struct appdata { float4 vertex : POSITION; float3 normal : NORMAL; float4 tangent : TANGENT; float2 uv : TEXCOORD0; };
            struct v2f
            {
                float4 pos : SV_POSITION;
                float2 uv : TEXCOORD0;
                float3 dunya : TEXCOORD1;
                float3 normal : TEXCOORD2;
                float4 teget : TEXCOORD3;
            };

            v2f vert (appdata v)
            {
                v2f o;
                o.pos = UnityObjectToClipPos(v.vertex);
                o.uv = v.uv;
                o.dunya = mul(unity_ObjectToWorld, v.vertex).xyz;
                o.normal = UnityObjectToWorldNormal(v.normal);
                o.teget = float4(UnityObjectToWorldDir(v.tangent.xyz), v.tangent.w * unity_WorldTransformParams.w);
                return o;
            }

            float4 frag (v2f i, float onYuz : VFACE) : SV_Target
            {
                // Yüzeyin baktığı yön: modelin normali + pürüz dokusu
                float3 n0 = normalize(i.normal) * (onYuz > 0.0 ? 1.0 : -1.0);   // ince parçalar iki yandan da görünür
                float3 t = i.teget.xyz;
                float3 b = cross(n0, t) * i.teget.w;
                float3 p = UnpackNormal(tex2D(_BumpMap, i.uv));
                float3 n = normalize(t * p.x + b * p.y + n0 * max(p.z, 0.1));

                float3 bakis = normalize(_WorldSpaceCameraPos - i.dunya);
                float3 delik = normalize(-i.dunya);            // ışık, merkezdeki diskten geliyor
                float4 metal = tex2D(_MetalTex, i.uv);
                float3 yuzey = tex2D(_MainTex, i.uv).rgb * _Color.rgb;

                float disk = saturate(dot(n, delik) * 0.6 + 0.4);
                float ust = saturate(n.y * 0.5 + 0.5);         // yukarıdaki yıldızlardan soluk ışık
                float kenar = pow(1.0 - saturate(dot(n, bakis)), 3.0);
                float3 isik = disk * float3(1.0, 0.72, 0.46) * 0.75
                            + ust * float3(0.42, 0.48, 0.62) * 0.7
                            + 0.16;

                // Parlama: diskin yüzeydeki yansıması
                float3 yari = normalize(delik + float3(0, 0.6, 0) + bakis);
                float parlama = pow(saturate(dot(n, yari)), lerp(8.0, 90.0, metal.a)) * metal.a;
                float3 yansima = lerp(float3(0.25, 0.25, 0.25), yuzey, metal.r) * parlama * float3(1.0, 0.8, 0.58) * 1.6;

                float3 renk = yuzey * isik + yansima
                            + kenar * float3(1.0, 0.7, 0.42) * 0.25
                            + tex2D(_IsikTex, i.uv).rgb * _IsikGucu;
                return float4(renk, 1.0);
            }
            ENDCG
        }
    }
    Fallback Off
}
