Shader "Custom/ExperienceBall"
{
	Properties
	{
		_MainTex("Texture", 2D) = "white" {}
		_Color("Tint", Color) = (1, 1, 1)
		// 由脚本控制的触发时间
		_FlickerStartTime("Flicker Start Time", Float) = -1
		_FlickerSpeed("Flicker Speed", Float) = 8
		_FlickerMinAlpha("Flicker Min Alpha", Float) = 0.15
		_FadeDuration("Fade Duration", Float) = 1.2
	}
	SubShader
	{
		// 透明渲染队列 + 混合
		Tags { "Queue" = "Transparent" "RenderType" = "Transparent" }
		Blend SrcAlpha OneMinusSrcAlpha
		ZWrite Off
		Cull Off
		Pass
		{
			CGPROGRAM
			#pragma vertex vert
			#pragma fragment frag
			#include "UnityCG.cginc"
			struct appdata
			{
				float4 vertex : POSITION;
				float2 uv : TEXCOORD0;
			};
			struct v2f
			{
				float2 uv : TEXCOORD0;
				float4 vertex : SV_POSITION;
			};
			sampler2D _MainTex;
			float4 _MainTex_ST;
			float4 _Color;
			float _FlickerStartTime;
			float _FlickerSpeed;
			float _FlickerMinAlpha;
			float _FadeDuration;
			v2f vert (appdata v)
			{
				v2f o;
				o.vertex = UnityObjectToClipPos(v.vertex);
				o.uv = TRANSFORM_TEX(v.uv, _MainTex);
				return o;
			}
			fixed4 frag (v2f i) : SV_Target
			{
				fixed4 col = tex2D(_MainTex, i.uv) * _Color;
				if (_FlickerStartTime >= 0)
				{
					float elapsed = _Time.y - _FlickerStartTime;
					if (elapsed >= 0 && elapsed <= _FadeDuration)
					{
						// 闪烁
						float flicker = (sin(elapsed * _FlickerSpeed * 3.14159) + 1.0) * 0.5;
						float alpha = lerp(_FlickerMinAlpha, 1.0, flicker);
						// 淡出
						float fade = 1.0 - saturate(elapsed / _FadeDuration);
						alpha *= fade;
						col.a = alpha;
					}
				}
				return col;
			}
			ENDCG
		}
	}
}
