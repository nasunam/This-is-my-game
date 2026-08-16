Shader "UI/HeartHeart"
{
    Properties
    {
        [PerRendererData] _MainTex ("Texture", 2D) = "white" {}
        _Color ("Tint", Color) = (1,1,1,1)
        _Lit ("Lit (1=亮 0=灭)", Float) = 1            // ★ 默认亮灯
        _OutlineColor ("Outline Color", Color) = (1.0,0.65,0.7,1) // ★ 默认亮粉色轮廓
        _OutlineWidth ("Outline Width(px)", Range(1,16)) = 4
        
        // UGUI Stencil（保证正确裁剪）
        _StencilComp ("Stencil Comparison", Float) = 8
        _Stencil ("Stencil ID", Float) = 0
        _StencilOp ("Stencil Operation", Float) = 0
        _StencilWriteMask ("Stencil Write Mask", Float) = 255
        _StencilReadMask ("Stencil Read Mask", Float) = 255
        _ColorMask ("Color Mask", Float) = 15
    }
    SubShader
    {
        Tags { "Queue"="Transparent" "IgnoreProjector"="True" "RenderType"="Transparent" "PreviewType"="Plane" "CanUseSpriteAtlas"="True" }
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
        ZTest [unity_GUIZTestMode]
        Blend SrcAlpha OneMinusSrcAlpha
        ColorMask [_ColorMask]

        Pass
        {
            CGPROGRAM
            #pragma vertex vert
            #pragma fragment frag
            #pragma target 2.0
            #include "UnityCG.cginc"
            #include "UnityUI.cginc"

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

            sampler2D _MainTex;
            float4 _MainTex_TexelSize;
            fixed4 _Color;
            fixed4 _OutlineColor;
            float _OutlineWidth;
            float _Lit;

            v2f vert(appdata_t IN)
            {
                v2f OUT;
                OUT.vertex = UnityObjectToClipPos(IN.vertex);
                OUT.texcoord = IN.texcoord;
                OUT.color = IN.color * _Color;
                return OUT;
            }

            fixed4 frag(v2f IN) : SV_Target
            {
                fixed4 tex = tex2D(_MainTex, IN.texcoord);
                float a = tex.a;

                // 采样邻居 alpha 判断轮廓
                float2 t = _MainTex_TexelSize.xy * _OutlineWidth;
                float around = 0.0;
                // 上下左右
                around += tex2D(_MainTex, IN.texcoord + float2(t.x, 0.0)).a;
                around += tex2D(_MainTex, IN.texcoord + float2(-t.x, 0.0)).a;
                around += tex2D(_MainTex, IN.texcoord + float2(0.0,  t.y)).a;
                around += tex2D(_MainTex, IN.texcoord + float2(0.0, -t.y)).a;
                // 对角
                around += tex2D(_MainTex, IN.texcoord + float2( t.x,  t.y)).a;
                around += tex2D(_MainTex, IN.texcoord + float2(-t.x,  t.y)).a;
                around += tex2D(_MainTex, IN.texcoord + float2( t.x, -t.y)).a;
                around += tex2D(_MainTex, IN.texcoord + float2(-t.x, -t.y)).a;
                around *= 0.25;

                float body = step(0.4, a);
                float outline = step(0.5, around) * (1.0 - body);

                // 亮灯 → 贴图原始颜色；灭灯 → 轮廓色
                fixed3 col = lerp(_OutlineColor.rgb, tex.rgb, _Lit);
                float mask = lerp(outline, body, _Lit);

                // 应用 Tint（Image.Color）
                col *= IN.color.rgb;
                return fixed4(col, mask * IN.color.a);
            }
            ENDCG
        }
    }
    FallBack "UI/Default"
}