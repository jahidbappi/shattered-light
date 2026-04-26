Shader "ShatteredLight/GlitchEffect"
{
    Properties
    {
        _MainTex ("Texture", 2D) = "white" {}
        _GlitchIntensity ("Glitch Intensity", Range(0, 1)) = 0.0
        _ScanlineSpeed ("Scanline Speed", Float) = 10.0
        _ScanlineSize ("Scanline Size", Float) = 200.0
        _ColorSplit ("Color Split", Range(0, 0.05)) = 0.005
        _BlockSize ("Block Size", Float) = 50.0
        _BlockIntensity ("Block Intensity", Range(0, 1)) = 0.0
    }
    SubShader
    {
        Tags { "RenderType"="Transparent" "Queue"="Transparent" }
        Blend SrcAlpha OneMinusSrcAlpha
        Pass
        {
            CGPROGRAM
            #pragma vertex vert
            #pragma fragment frag
            #include "UnityCG.cginc"

            struct appdata { float4 vertex : POSITION; float2 uv : TEXCOORD0; };
            struct v2f { float2 uv : TEXCOORD0; float4 vertex : SV_POSITION; };

            sampler2D _MainTex;
            float _GlitchIntensity;
            float _ScanlineSpeed;
            float _ScanlineSize;
            float _ColorSplit;
            float _BlockSize;
            float _BlockIntensity;

            float rand(float2 co)
            {
                return frac(sin(dot(co, float2(12.9898, 78.233))) * 43758.5453);
            }

            v2f vert(appdata v)
            {
                v2f o;
                o.vertex = UnityObjectToClipPos(v.vertex);
                o.uv = v.uv;

                float glitchOffset = rand(float2(_Time.y * 0.1, v.uv.y)) * _GlitchIntensity * 0.03;
                o.vertex.x += glitchOffset;

                return o;
            }

            fixed4 frag(v2f i) : SV_Target
            {
                float2 uv = i.uv;

                // Block displacement
                float blockY = floor(uv.y * _BlockSize);
                float blockNoise = rand(float2(blockY, floor(_Time.y * 5.0)));
                if (blockNoise < _BlockIntensity * _GlitchIntensity)
                {
                    float shift = (rand(float2(blockY, _Time.y)) - 0.5) * 0.1 * _GlitchIntensity;
                    uv.x += shift;
                }

                // Color split (chromatic aberration)
                float split = _ColorSplit * _GlitchIntensity;
                float r = tex2D(_MainTex, uv + float2(split, 0)).r;
                float g = tex2D(_MainTex, uv).g;
                float b = tex2D(_MainTex, uv - float2(split, 0)).b;
                float a = tex2D(_MainTex, uv).a;

                // Scanlines
                float scanline = sin(uv.y * _ScanlineSize + _Time.y * _ScanlineSpeed) * 0.5 + 0.5;
                scanline = lerp(1.0, scanline, _GlitchIntensity * 0.3);

                fixed4 col = fixed4(r, g, b, a) * scanline;

                // Random static
                float noise = rand(uv + _Time.y) * _GlitchIntensity * 0.1;
                col.rgb += noise;

                return col;
            }
            ENDCG
        }
    }
}
