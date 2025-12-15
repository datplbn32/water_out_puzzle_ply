// File: Assets/Shaders/ParticleMaskByWater.shader
Shader "Custom/ParticleMaskByWate"
{
    Properties
    {
        _MainTex ("Main Texture", 2D) = "white" {}
        _Color ("Tint", Color) = (1,1,1,1)
    }
    SubShader
    {
        Tags
        {
            "Queue"="Transparent" "IgnoreProjector"="True" "RenderType"="Transparent"
        }
        LOD 100

        Pass
        {
            Blend One One
            Cull Off 
            ZWrite Off

            CGPROGRAM
            #pragma vertex vert
            #pragma fragment frag
            #include "UnityCG.cginc"

            sampler2D _MainTex;
            float4 _Color;

            // global Water Mask Texture
            sampler2D _WaterMaskTex;
            uniform float _RT_Aspect; // aspect của RenderTexture (width/height)
            uniform float _Screen_Aspect; // aspect của màn hình (width/height)

            struct appdata_t
            {
                float4 vertex : POSITION;
                float2 uv : TEXCOORD0;
            };

            struct v2f
            {
                float4 pos : SV_POSITION;
                float2 uv : TEXCOORD0;
                float2 screenUV : TEXCOORD1;
            };

            v2f vert(appdata_t v)
            {
                v2f o;
                o.pos = UnityObjectToClipPos(v.vertex);
                o.uv = v.uv;

                // compute screen UV for mask sampling
                o.screenUV = o.pos.xy / o.pos.w * 0.5 + 0.5;

                return o;
            }

            fixed4 frag(v2f i) : SV_Target
            {
                fixed4 col = tex2D(_MainTex, i.uv);
                col *= col.a;
                col *= _Color;

                // sample mask from water render texture
                float2 uv = i.screenUV;
                uv.x = (uv.x - 0.5) * (_Screen_Aspect/_RT_Aspect) + 0.5;
                
                fixed mask = tex2D(_WaterMaskTex, uv).a;

                col.a *= mask;

                if (mask < 0.1)
                {
                    discard; 
                }

                return col;
            }
            ENDCG
        }
    }
}