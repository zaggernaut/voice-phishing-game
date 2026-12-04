// 미리 구운 그림을 빛 계산 없이 그대로 보여 준다(테마 배경·바닥·옆벽·천장, 12-04 · ThemeRoom).
// 캐릭터 그림자만 받는다. _ShadowStrength: 0 = 그림자 안 받음, 1 = 진하게.
Shader "Phishing/BakedUnlit"
{
    Properties
    {
        _MainTex ("Texture", 2D) = "white" {}
        _Color ("Tint", Color) = (1,1,1,1)
        _ShadowStrength ("Shadow Strength", Range(0, 1)) = 0.5
    }
    SubShader
    {
        Tags { "RenderType"="Opaque" "Queue"="Geometry" }
        LOD 100
        Pass
        {
            Tags { "LightMode"="ForwardBase" }
            CGPROGRAM
            #pragma vertex vert
            #pragma fragment frag
            #pragma multi_compile_fwdbase nolightmap nodirlightmap nodynlightmap novertexlight
            #include "UnityCG.cginc"
            #include "AutoLight.cginc"

            sampler2D _MainTex;
            float4 _MainTex_ST;
            fixed4 _Color;
            half _ShadowStrength;

            struct v2f
            {
                float4 pos : SV_POSITION;
                float2 uv : TEXCOORD0;
                SHADOW_COORDS(1)
            };

            v2f vert (appdata_base v)
            {
                v2f o;
                o.pos = UnityObjectToClipPos(v.vertex);
                o.uv = TRANSFORM_TEX(v.texcoord, _MainTex);
                TRANSFER_SHADOW(o);
                return o;
            }

            fixed4 frag (v2f i) : SV_Target
            {
                fixed4 c = tex2D(_MainTex, i.uv) * _Color;
                fixed shadow = SHADOW_ATTENUATION(i);
                c.rgb *= lerp(1, shadow, _ShadowStrength);
                return c;
            }
            ENDCG
        }
    }
    // 그림자 계산용 깊이(ShadowCaster)는 기본 셰이더 것을 빌려 쓴다
    Fallback "Legacy Shaders/VertexLit"
}
