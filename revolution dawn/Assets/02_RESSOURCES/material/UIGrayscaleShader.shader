Shader "UI/Grayscale"
{
    Properties
    {
        [PerRendererData] _MainTex ("Sprite Texture", 2D) = "white" {}
        _Color ("Tint", Color) = (1,1,1,1)
        [MaterialToggle] PixelSnap ("Pixel Snap", Float) = 0
        _GrayscaleAmount ("Grayscale Amount", Range(0, 1)) = 1
    }

    SubShader
    {
        Tags
        { 
            "Queue"="Transparent" 
            "IgnoreProjector"="True" 
            "RenderType"="Transparent" 
            "PreviewType"="Plane"
            "CanUseSpriteAtlas"="True"
        }

        Cull Off
        Lighting Off
        ZWrite Off
        Blend SrcAlpha OneMinusSrcAlpha

        Pass
        {
        CGPROGRAM
            #pragma vertex vert
            #pragma fragment frag
            #include "UnityCG.cginc"
            #include "UnityUI.cginc"

            sampler2D _MainTex;
            fixed4 _Color;
            float _GrayscaleAmount;

            struct appdata_t
            {
                float4 vertex   : POSITION;
                float4 color    : COLOR;
                float2 texcoord : TEXCOORD0;
            };

            struct v2f
            {
                float4 vertex   : SV_POSITION;
                fixed4 color    : COLOR;
                float2 texcoord : TEXCOORD0;
            };

            v2f vert(appdata_t v)
            {
                v2f o;
                #if defined(UNITY_NO_PIXEL_SNAP)
                    o.vertex = UnityObjectToClipPos(v.vertex);
                #else
                    o.vertex = UnityPixelSnap(UnityObjectToClipPos(v.vertex));
                #endif
                o.texcoord = v.texcoord;
                o.color = v.color * _Color;
                return o;
            }

            fixed4 frag(v2f i) : SV_Target
            {
                fixed4 col = i.color * tex2D(_MainTex, i.texcoord);
                
                float luminance = dot(col.rgb, float3(0.299, 0.587, 0.114));
                fixed3 grayscale = fixed3(luminance, luminance, luminance);
                
                col.rgb = lerp(col.rgb, grayscale, _GrayscaleAmount);

                return col;
            }
        ENDCG
        }
    }
}