// Gökyüzünü çizerken her piksel için bir ışık ışınını geriye doğru izler.
// Işığın yolu Schwarzschild çözümünden gelir:  x'' = −(3/2) R h² x / r⁵
// (h = |x × v|, ışın boyunca sabit). Uzunluklar ufuk yarıçapı cinsinden (R = 1).
Shader "Ufuk/KaraDelikGokyuzu"
{
    Properties
    {
        _UfukR ("Ufuk yaricapi (birim)", Float) = 10
        _Bukulme ("Isik bukulmesi (0 kapali, 1 acik)", Range(0,1)) = 1
        _AdimBoyu ("Adim boyu (kucuk = kaliteli)", Range(0.05,0.25)) = 0.1
        _DiskIc ("Disk ic yaricap (R)", Float) = 3
        _DiskDis ("Disk dis yaricap (R)", Float) = 8
        _DiskNormal ("Disk normali", Vector) = (0.17,0.985,0,0)
        _DiskParlaklik ("Disk parlakligi", Range(0,4)) = 1.5
        _GokParlaklik ("Gokyuzu parlakligi", Range(0,3)) = 1
    }
    SubShader
    {
        Tags { "Queue"="Background" "RenderType"="Background" "PreviewType"="Skybox" }
        Cull Off ZWrite Off
        Pass
        {
            CGPROGRAM
            #pragma vertex vert
            #pragma fragment frag
            #pragma target 3.0
            #include "UnityCG.cginc"

            float _UfukR, _Bukulme, _AdimBoyu, _DiskIc, _DiskDis, _DiskParlaklik, _GokParlaklik;
            float4 _DiskNormal;

            struct appdata { float4 vertex : POSITION; };
            struct v2f { float4 pos : SV_POSITION; float3 yon : TEXCOORD0; };

            v2f vert (appdata v)
            {
                v2f o;
                o.pos = UnityObjectToClipPos(v.vertex);
                o.yon = mul((float3x3)unity_ObjectToWorld, v.vertex.xyz);
                return o;
            }

            // ---------- rastgelelik ve gürültü ----------
            float rast2 (float2 p)
            {
                float3 q = frac(float3(p.xyx) * 0.1031);
                q += dot(q, q.yzx + 33.33);
                return frac((q.x + q.y) * q.z);
            }
            float3 rast3 (float3 p)
            {
                float3 q = frac(p * float3(0.1031, 0.1030, 0.0973));
                q += dot(q, q.yxz + 33.33);
                return frac((q.xxy + q.yxx) * q.zyx);
            }
            // x ekseninde 'tur' adımda bir kendini tekrarlar; böylece diskte dikiş izi olmaz
            float gurultu (float2 p, float tur)
            {
                float2 h = floor(p), k = p - h;
                k = k * k * (3.0 - 2.0 * k);
                float x0 = h.x - tur * floor(h.x / tur);
                float x1 = (h.x + 1.0) - tur * floor((h.x + 1.0) / tur);
                return lerp(lerp(rast2(float2(x0, h.y)),       rast2(float2(x1, h.y)),       k.x),
                            lerp(rast2(float2(x0, h.y + 1.0)), rast2(float2(x1, h.y + 1.0)), k.x), k.y);
            }
            float gurultu3 (float3 p)
            {
                float3 h = floor(p), k = p - h;
                k = k * k * (3.0 - 2.0 * k);
                float a = lerp(lerp(rast3(h).x,                rast3(h + float3(1,0,0)).x, k.x),
                               lerp(rast3(h + float3(0,1,0)).x, rast3(h + float3(1,1,0)).x, k.x), k.y);
                float b = lerp(lerp(rast3(h + float3(0,0,1)).x, rast3(h + float3(1,0,1)).x, k.x),
                               lerp(rast3(h + float3(0,1,1)).x, rast3(h + float3(1,1,1)).x, k.x), k.y);
                return lerp(a, b, k.z);
            }

            // ---------- yıldızlar ve gökada kuşağı ----------
            float3 yildizKatmani (float3 d, float olcek, float esik, float boy)
            {
                float3 p = d * olcek;
                float3 hucre = floor(p);
                float3 s = rast3(hucre);
                float3 yildiz = normalize(hucre + 0.25 + 0.5 * s);
                float uzak = length(d - yildiz);
                float var_ = step(esik, rast2(hucre.xy + hucre.z * 17.3));
                float isik = exp(-uzak * uzak / (boy * boy)) * var_ * (0.35 + 1.3 * s.x * s.x);
                return isik * lerp(float3(1.0, 0.80, 0.62), float3(0.72, 0.84, 1.0), s.y);
            }
            float3 gokyuzu (float3 d)
            {
                float3 c = yildizKatmani(d, 38.0, 0.90, 0.0017) * 1.5
                         + yildizKatmani(d, 85.0, 0.86, 0.0011) * 0.6;
                float yuk = dot(d, normalize(float3(0.45, 0.62, 0.64)));   // gökada düzlemine uzaklık
                float bulut = gurultu3(d * 3.0) * 0.55 + gurultu3(d * 7.0) * 0.3 + gurultu3(d * 17.0) * 0.15;
                float kusak = exp(-yuk * yuk * 16.0);
                float toz = smoothstep(0.42, 0.72, gurultu3(d * 5.0 + 9.0)) * exp(-yuk * yuk * 90.0);
                c += kusak * bulut * bulut * lerp(float3(0.16, 0.20, 0.34), float3(0.50, 0.38, 0.30), kusak * bulut) * (1.0 - 0.8 * toz);
                return c * _GokParlaklik;
            }

            // ---------- yığılma diski ----------
            float3 sicaklikRengi (float t)   // t: 0 soğuk (koyu kırmızı) .. 1+ sıcak (mavimsi beyaz)
            {
                float3 c = lerp(float3(0.55, 0.06, 0.01), float3(1.0, 0.36, 0.08), saturate(t * 2.2));
                c = lerp(c, float3(1.0, 0.78, 0.48), saturate(t * 2.0 - 0.75));
                return lerp(c, float3(0.86, 0.92, 1.0), saturate(t * 1.1 - 0.95));
            }
            float diskDeseni (float r, float aci, float omega, float t)
            {
                // İç taraf dıştan hızlı döner; desen sonsuza dek sarılmasın diye
                // iki kopya sırayla sıfırlanıp birbirine karıştırılıyor.
                float T = 14.0, toplam = 0.0;
                for (int k = 0; k < 2; k++)
                {
                    float evre = frac(t / T + 0.5 * k);
                    float a = (aci - omega * (evre - 0.5) * T) / 6.2831853;
                    a -= floor(a);
                    float n = 0.6 * gurultu(float2(a * 10.0, r * 5.0 + k * 40.0), 10.0)
                            + 0.4 * gurultu(float2(a * 28.0, r * 15.0 + k * 80.0), 28.0);
                    toplam += n * (1.0 - abs(2.0 * evre - 1.0));
                }
                return toplam;
            }

            float4 frag (v2f i) : SV_Target
            {
                float3 x = _WorldSpaceCameraPos / _UfukR;
                float r = length(x);
                if (r < 1.02) { x *= 1.02 / max(r, 1e-4); r = 1.02; }

                float3 v = normalize(i.yon);
                float3 n = normalize(_DiskNormal.xyz);

                // Kamera ufka yakın sabit duruyor: yerel yönü Schwarzschild koordinatlarına çevir.
                float fKam = 1.0 - _Bukulme / r;
                float3 disari = x / r;
                v += disari * dot(v, disari) * (sqrt(fKam) - 1.0);

                float3 L = cross(x, v);
                float h2 = dot(L, L);
                float E = sqrt(fKam);              // ışığın uzaktaki enerjisi (yerel enerji = 1)
                float rKacis = max(30.0, r * 1.2);

                float3 renk = 0.0;
                float gecirgen = 1.0;
                bool yutuldu = false;
                float yan = dot(x, n);

                [loop]
                for (int s = 0; s < 220; s++)
                {
                    r = length(x);
                    if (r < 1.0) { yutuldu = true; break; }
                    if (r > rKacis && dot(x, v) > 0.0) break;
                    if (gecirgen < 0.02) break;

                    float ds = _AdimBoyu * r;
                    float r2 = r * r;
                    float3 a0 = x * (-1.5 * _Bukulme * h2 / (r2 * r2 * r));
                    float3 eski = x;
                    v += a0 * (0.5 * ds);
                    x += v * ds;
                    float q2 = max(dot(x, x), 0.25);
                    v += x * (-1.5 * _Bukulme * h2 / (q2 * q2 * sqrt(q2)) * 0.5 * ds);

                    float yeniYan = dot(x, n);
                    if (yan * yeniYan < 0.0)       // disk düzlemini kestik
                    {
                        float3 p = lerp(eski, x, yan / (yan - yeniYan));
                        float rd = length(p);
                        if (rd > _DiskIc && rd < _DiskDis)
                        {
                            float omega = sqrt(0.5 / (rd * rd * rd));
                            // Doppler + kütleçekimsel kayma: görülen / yayılan frekans
                            float g = sqrt(1.0 - 1.5 / rd) / (1.0 + omega * dot(L, n) / E) / sqrt(fKam);
                            float3 e1 = normalize(cross(n, float3(0, 0, 1)));
                            float3 e2 = cross(n, e1);
                            float aci = atan2(dot(p, e2), dot(p, e1));
                            // gözle izlenebilsin diye desenin dönüşü yavaşlatılmış
                            float desen = diskDeseni(rd, aci, omega * 1.8 * 3.0, _Time.y);
                            float kenar = smoothstep(_DiskIc, _DiskIc + 0.25, rd) * (1.0 - smoothstep(_DiskDis * 0.55, _DiskDis, rd));
                            float isi = pow(_DiskIc / rd, 0.9);
                            float yogun = saturate(kenar * (0.25 + 1.25 * desen * desen + 0.25 * isi));
                            float parlak = isi * min(g * g * g, 5.0) * _DiskParlaklik * (0.35 + 1.1 * desen);
                            renk += gecirgen * yogun * sicaklikRengi(isi * g * 0.85) * parlak;
                            gecirgen *= 1.0 - 0.9 * yogun;
                        }
                    }
                    yan = yeniYan;
                }

                // Işın yıldızlara ulaştıysa, bükülmüş yönündeki gökyüzünü görürüz.
                if (!yutuldu && length(x) > 4.0)
                    renk += gecirgen * gokyuzu(normalize(v)) * min(1.0 / sqrt(fKam), 2.5);

                renk = 1.0 - exp(-renk * 1.25);    // parlak yerler patlamasın
                #ifndef UNITY_COLORSPACE_GAMMA
                renk = GammaToLinearSpace(renk);   // Linear projede de aynı görünsün
                #endif
                return float4(renk, 1.0);
            }
            ENDCG
        }
    }
    Fallback Off
}
