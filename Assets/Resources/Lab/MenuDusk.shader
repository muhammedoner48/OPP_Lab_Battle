Shader "OopLab/MenuDusk"
{
    Properties
    {
        [PerRendererData] _MainTex ("Lake", 2D) = "white" {}
        _MenuTime ("Menu seconds", Float) = 0
    }
    SubShader
    {
        Tags { "Queue"="Transparent" "RenderType"="Transparent" }
        Cull Off ZWrite Off ZTest [unity_GUIZTestMode]
        Pass
        {
            CGPROGRAM
            #pragma vertex vert
            #pragma fragment frag
            #include "UnityCG.cginc"

            sampler2D _MainTex;
            float _MenuTime;
            struct Varyings { float4 vertex : SV_POSITION; float2 uv : TEXCOORD0; };
            Varyings vert(appdata_base input)
            {
                Varyings o;
                o.vertex = UnityObjectToClipPos(input.vertex);
                o.uv = input.texcoord.xy;
                return o;
            }

            // Low banks of stepped clouds, in the pixel coordinates of Desktop.png.
            float cloud(float2 p)
            {
                float width = 12 + 19 * step(2, p.y) + 13 * step(5, p.y);
                float x = p.x + 6 * floor(p.y / 2);
                return step(0, p.y) * step(p.y, 6) * step(abs(x), width);
            }

            fixed4 frag(Varyings input) : SV_Target
            {
                float2 p = floor(float2(input.uv.x, 1 - input.uv.y) * float2(680,337));
                float t = _MenuTime;
                fixed4 c = tex2D(_MainTex, input.uv);
                if (p.y < 108)
                {
                    // The baked stars retain their positions.
                    if (c.r > 0.45 && p.y < 82)
                        c.rgb *= 0.87 + 0.36 * sin(t * 2.6 + p.x * 3 + p.y);

                    float2 bank = float2(fmod(p.x + floor(t * 4) + 140, 360) - 180, p.y - 70);
                    float mist = cloud(bank) * 0.26 + cloud(bank - float2(45, 8)) * 0.13;
                    mist += cloud(float2(fmod(p.x + floor(t * 6) + 55, 290) - 145, p.y - 95)) * 0.29
                        * saturate((568 - p.x) / 30) * saturate((p.x - 107) / 30);
                    c.rgb = lerp(c.rgb, float3(0.63,0.47,0.64), mist);

                    float phase = fmod(t + 0.35, 5.5);
                    float2 head = float2(575, 12) + floor(phase * float2(-159, 62));
                    float2 d = p - head;
                    float tail = saturate(1 - d.x / 52) * step(0, d.x) * step(abs(d.y + d.x * 0.39), 0.66);
                    float spark = step(abs(d.x) + abs(d.y), 1);
                    c.rgb += float3(1,0.85,0.68) * max(spark, tail * tail) * saturate((1.45 - phase) * 3);
                }
                if (p.y >= 244 && p.y < 316)
                {
                    // Taper ripples before the silhouettes of the foreground trees.
                    float depth = p.y - 244;
                    float mask = saturate((110 - depth * 0.76 - abs(p.x - 365)) / 16) * saturate((297 - p.y) / 8);
                    float wave = sin(2.4 * t + p.y * 2.3) + sin(1.7 * t + p.y * 0.69);
                    float dx = round(wave * 3.5 * mask);
                    c = tex2D(_MainTex, input.uv + float2(dx / 680, 0));
                    c.rgb *= 1 + 0.12 * mask * wave;
                }
                return c;
            }
            ENDCG
        }
    }
}
