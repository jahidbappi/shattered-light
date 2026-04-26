Shader "ShatteredLight/ShatteredLightBeam"
{
    Properties
    {
        _MainTex ("Texture", 2D) = "white" {}
        _Color ("Color", Color) = (0.83, 0.66, 0.29, 0.8)
        _BeamSpeed ("Beam Speed", Float) = 2.0
        _BeamWidth ("Beam Width", Range(0, 1)) = 0.3
        _FragmentCount ("Fragment Count", Float) = 5.0
        _Intensity ("Intensity", Range(0, 3)) = 1.5
        _NoiseScale ("Noise Scale", Float) = 10.0
    }
    SubShader
    {
        Tags { "RenderType"="Transparent" "Queue"="Transparent" }
        Blend SrcAlpha One
        Cull Off
        ZWrite Off

        Pass
        {
            CGPROGRAM
            #pragma vertex vert
            #pragma fragment frag
            #include "UnityCG.cginc"

            struct appdata { float4 vertex : POSITION; float2 uv : TEXCOORD0; };
            struct v2f { float2 uv : TEXCOORD0; float4 vertex : SV_POSITION; };

            sampler2D _MainTex;
            float4 _Color;
            float _BeamSpeed;
            float _BeamWidth;
            float _FragmentCount;
            float _Intensity;
            float _NoiseScale;

            float hash(float2 p)
            {
                return frac(sin(dot(p, float2(127.1, 311.7))) * 43758.5453123);
            }

            float noise(float2 p)
            {
                float2 i = floor(p);
                float2 f = frac(p);
                f = f * f * (3.0 - 2.0 * f);
                float a = hash(i);
                float b = hash(i + float2(1, 0));
                float c = hash(i + float2(0, 1));
                float d = hash(i + float2(1, 1));
                return lerp(lerp(a, b, f.x), lerp(c, d, f.x), f.y);
            }

            v2f vert(appdata v)
            {
                v2f o;
                o.vertex = UnityObjectToClipPos(v.vertex);
                o.uv = v.uv;
                return o;
            }

            fixed4 frag(v2f i) : SV_Target
            {
                float2 uv = i.uv;

                // Light beam
                float beam = 0;
                for (int j = 0; j < 3; j++)
                {
                    float offset = float(j) * 0.3;
                    float x = uv.x + sin(uv.y * _FragmentCount + _Time.y * _BeamSpeed + offset) * 0.1;
                    float d = abs(x - 0.5);
                    beam += smoothstep(_BeamWidth, 0, d) * (1.0 - float(j) * 0.2);
                }

                // Fragment noise
                float n = noise(uv * _NoiseScale + _Time.y);
                float fragments = step(0.6, n) * 0.5;

                // Vertical fade
                float fade = smoothstep(0, 0.3, uv.y) * smoothstep(1, 0.7, uv.y);

                float alpha = (beam + fragments) * fade * _Color.a;

                fixed4 col = _Color;
                col.rgb *= _Intensity;
                col.a = saturate(alpha);

                return col;
            }
            ENDCG
        }
    }
}
