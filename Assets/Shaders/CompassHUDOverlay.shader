Shader "UI/Compass HUD Overlay"
{
    Properties
    {
        _MainTex ("Compass Texture", 2D) = "white" {}
        _Color ("Tint", Color) = (1, 1, 1, 0.9)
        _GlowColor ("Glow Color", Color) = (0.2, 0.6, 1, 0.5)
        _GlowPower ("Glow Intensity", Range(0, 2)) = 0.5
        _OutlineWidth ("Outline Width", Range(0, 0.2)) = 0.02
        _OutlineColor ("Outline Color", Color) = (0, 0, 0, 0.8)
        
        _StencilComp ("Stencil Comparison", Float) = 8
        _Stencil ("Stencil ID", Float) = 0
        _StencilOp ("Stencil Operation", Float) = 0
        _StencilWriteMask ("Stencil Write Mask", Float) = 255
        _StencilReadMask ("Stencil Read Mask", Float) = 255
        _ColorMask ("Color Mask", Float) = 15
    }
    
    SubShader
    {
        Tags
        {
            "Queue" = "Overlay"
            "IgnoreProjector" = "True"
            "RenderType" = "Transparent"
            "PreviewType" = "Plane"
            "CanUseSpriteAtlas" = "True"
        }
        
        Stencil
        {
            Ref [_Stencil]
            Comp [_StencilComp]
            Pass [_StencilOp]
            ReadMask [_StencilReadMask]
            WriteMask [_StencilWriteMask]
        }
        
        Cull Off
        Lighting Off
        ZWrite Off
        ZTest Always
        Blend SrcAlpha OneMinusSrcAlpha
        ColorMask [_ColorMask]
        
        Pass
        {
            CGPROGRAM
            #pragma vertex vert
            #pragma fragment frag
            #pragma target 2.0
            #pragma multi_compile _ UNITY_UI_CLIP_RECT
            #pragma multi_compile _ UNITY_UI_ALPHACLIP
            
            #include "UnityCG.cginc"
            #include "UnityUI.cginc"
            
            struct appdata
            {
                float4 vertex : POSITION;
                float2 uv : TEXCOORD0;
                float4 color : COLOR;
            };
            
            struct v2f
            {
                float4 vertex : SV_POSITION;
                float2 uv : TEXCOORD0;
                float4 color : COLOR;
                float4 worldPosition : TEXCOORD1;
            };
            
            sampler2D _MainTex;
            float4 _MainTex_ST;
            fixed4 _Color;
            fixed4 _GlowColor;
            half _GlowPower;
            half _OutlineWidth;
            fixed4 _OutlineColor;
            float4 _ClipRect;
            
            v2f vert(appdata v)
            {
                v2f o;
                o.worldPosition = v.vertex;
                o.vertex = UnityObjectToClipPos(v.vertex);
                o.uv = TRANSFORM_TEX(v.uv, _MainTex);
                o.color = v.color;
                return o;
            }
            
            fixed4 frag(v2f i) : SV_Target
            {
                fixed4 texColor = tex2D(_MainTex, i.uv) * i.color * _Color;
                
                // Procedural glow at edges (radial from center)
                float2 center = i.uv - 0.5;
                float dist = length(center);
                float glow = saturate((0.5 - dist) * 4) * _GlowPower;
                fixed4 glowAdd = _GlowColor * glow;
                
                // Outline: sample edges for alpha
                float2 uv = i.uv - 0.5;
                float r = length(uv) * 2;
                float outline = smoothstep(1 - _OutlineWidth, 1, r) * (1 - smoothstep(1, 1 + _OutlineWidth, r));
                outline = saturate(outline * 2);
                fixed4 outlineColor = lerp(texColor, _OutlineColor, outline * _OutlineColor.a);
                
                fixed4 col = outlineColor + glowAdd;
                col.a = saturate(col.a);
                
                #ifdef UNITY_UI_CLIP_RECT
                col.a *= UnityGet2DClipping(i.worldPosition.xy, _ClipRect);
                #endif
                
                #ifdef UNITY_UI_ALPHACLIP
                clip(col.a - 0.001);
                #endif
                
                return col;
            }
            ENDCG
        }
    }
    
    Fallback "UI/Default"
}
