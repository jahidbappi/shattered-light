Shader "ShatteredLight/TimeEcho"
{
    Properties
    {
        _MainTex ("Sprite Texture", 2D) = "white" {}
        _Color ("Tint", Color) = (0.5, 0.3, 0.8, 0.4)
        _Distortion ("Distortion", Range(0, 0.1)) = 0.02
        _Speed ("Animation Speed", Float) = 2.0
        _FadeEdge ("Edge Fade", Range(0, 1)) = 0.3
    }
    SubShader
    {
        Tags { "RenderType"="Transparent" "Queue"="Transparent" }
        Blend SrcAlpha OneMinusSrcAlpha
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
            float _Distortion;
            float _Speed;
            float _FadeEdge;

            v2f vert(appdata v)
            {
                v2f o;
                float wave = sin(_Time.y * _Speed + v.vertex.y * 5.0) * _Distortion;
                v.vertex.x += wave;
                o.vertex = UnityObjectToClipPos(v.vertex);
                o.uv = v.uv;
                return o;
            }

            fixed4 frag(v2f i) : SV_Target
            {
                fixed4 col = tex2D(_MainTex, i.uv);

                float edgeFade = smoothstep(0, _FadeEdge, i.uv.x) * smoothstep(0, _FadeEdge, 1.0 - i.uv.x);
                edgeFade *= smoothstep(0, _FadeEdge, i.uv.y) * smoothstep(0, _FadeEdge, 1.0 - i.uv.y);

                col *= _Color;
                col.a *= edgeFade;

                // Flicker
                float flicker = sin(_Time.y * _Speed * 3.0) * 0.15 + 0.85;
                col.a *= flicker;

                return col;
            }
            ENDCG
        }
    }
}
