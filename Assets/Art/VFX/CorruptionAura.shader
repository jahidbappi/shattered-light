Shader "ShatteredLight/CorruptionAura"
{
    Properties
    {
        _MainTex ("Sprite Texture", 2D) = "white" {}
        _Color ("Tint", Color) = (1,1,1,1)
        _AuraColor ("Aura Color", Color) = (0.42, 0.18, 0.48, 0.6)
        _AuraSize ("Aura Size", Range(0, 0.1)) = 0.02
        _PulseSpeed ("Pulse Speed", Float) = 3.0
        _PulseIntensity ("Pulse Intensity", Range(0, 1)) = 0.3
        _FlashAmount ("Flash Amount", Range(0, 1)) = 0.0
    }
    SubShader
    {
        Tags { "RenderType"="Transparent" "Queue"="Transparent" "CanUseSpriteAtlas"="True" }
        Blend SrcAlpha OneMinusSrcAlpha
        Cull Off
        ZWrite Off

        Pass
        {
            CGPROGRAM
            #pragma vertex vert
            #pragma fragment frag
            #include "UnityCG.cginc"

            struct appdata { float4 vertex : POSITION; float2 uv : TEXCOORD0; float4 color : COLOR; };
            struct v2f { float2 uv : TEXCOORD0; float4 vertex : SV_POSITION; float4 color : COLOR; };

            sampler2D _MainTex;
            float4 _Color;
            float4 _AuraColor;
            float _AuraSize;
            float _PulseSpeed;
            float _PulseIntensity;
            float _FlashAmount;

            v2f vert(appdata v)
            {
                v2f o;
                o.vertex = UnityObjectToClipPos(v.vertex);
                o.uv = v.uv;
                o.color = v.color * _Color;
                return o;
            }

            fixed4 frag(v2f i) : SV_Target
            {
                fixed4 mainCol = tex2D(_MainTex, i.uv) * i.color;

                // Aura: sample around the pixel
                float aura = 0;
                float pulse = sin(_Time.y * _PulseSpeed) * _PulseIntensity + 1.0;
                float size = _AuraSize * pulse;

                aura += tex2D(_MainTex, i.uv + float2(size, 0)).a;
                aura += tex2D(_MainTex, i.uv - float2(size, 0)).a;
                aura += tex2D(_MainTex, i.uv + float2(0, size)).a;
                aura += tex2D(_MainTex, i.uv - float2(0, size)).a;
                aura += tex2D(_MainTex, i.uv + float2(size, size) * 0.7).a;
                aura += tex2D(_MainTex, i.uv - float2(size, size) * 0.7).a;
                aura += tex2D(_MainTex, i.uv + float2(-size, size) * 0.7).a;
                aura += tex2D(_MainTex, i.uv + float2(size, -size) * 0.7).a;
                aura = saturate(aura / 4.0);

                float auraMask = saturate(aura - mainCol.a);
                fixed4 auraCol = _AuraColor * auraMask;

                fixed4 result = mainCol + auraCol;

                // Damage flash
                result.rgb = lerp(result.rgb, float3(1, 1, 1), _FlashAmount);

                return result;
            }
            ENDCG
        }
    }
}
