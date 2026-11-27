Shader "Fireworks/Soft Spark"
{
    SubShader
    {
        Tags { "Queue"="Transparent" "RenderType"="Transparent" "IgnoreProjector"="True" }
        Pass
        {
            Cull Off ZWrite Off Lighting Off
            Blend SrcAlpha One
            CGPROGRAM
            #pragma vertex vert
            #pragma fragment frag
            #include "UnityCG.cginc"
            struct Input { float4 vertex : POSITION; fixed4 color : COLOR; float2 uv : TEXCOORD0; };
            struct Varyings { float4 vertex : SV_POSITION; fixed4 color : COLOR; float2 uv : TEXCOORD0; float4 screenPos : TEXCOORD1; };
            Varyings vert(Input v)
            {
                Varyings o;
                o.vertex = UnityObjectToClipPos(v.vertex);
                o.screenPos = ComputeScreenPos(o.vertex);
                o.color = v.color;
                o.uv = v.uv;
                return o;
            }
            fixed4 frag(Varyings i) : SV_Target
            {
                float2 centered = i.uv * 2 - 1;
                float intensity = saturate(1 - dot(centered, centered));
                // Match the 16:9 backdrop's cover crop. Both rising trails and
                // falling embers disappear into the haze behind the skyline.
                float visibleHeight = min(1.0, (16.0 / 9.0) * unity_OrthoParams.y / max(unity_OrthoParams.x, 0.001));
                float artworkY = 0.5 + (i.screenPos.y / i.screenPos.w - 0.5) * visibleHeight;
                float sky = lerp(1.0, smoothstep(0.48, 0.55, artworkY), unity_OrthoParams.w);
                return fixed4(i.color.rgb, i.color.a * intensity * intensity * sky);
            }
            ENDCG
        }
    }
}
