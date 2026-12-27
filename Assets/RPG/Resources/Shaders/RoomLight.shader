// Light and dark inside rooms: beams from the windows, the bright patches they leave on the floor, and shade that swallows corners.
Shader "RPG/Room Light"
{
    Properties { _Mode ("0 beam, 1 patch, 2 shade", Float) = 0 [Enum(UnityEngine.Rendering.BlendMode)] _Src ("Source", Float) = 1 [Enum(UnityEngine.Rendering.BlendMode)] _Dst ("Target", Float) = 1 }
    SubShader
    {
        Tags { "Queue"="Transparent" "RenderType"="Transparent" "IgnoreProjector"="True" }
        Cull Off ZWrite Off Blend [_Src] [_Dst]
        Pass
        {
            CGPROGRAM
            #pragma vertex vert
            #pragma fragment frag
            #pragma target 3.0
            #include "UnityCG.cginc"
            float _Mode; float4 _RayTint;
            struct a2v { float4 vertex : POSITION; float4 color : COLOR; float2 uv : TEXCOORD0; float2 bars : TEXCOORD1; };
            struct v2f { float4 pos : SV_POSITION; float4 color : COLOR; float2 uv : TEXCOORD0; float2 bars : TEXCOORD1; };
            v2f vert (a2v v) { v2f o; o.pos = UnityObjectToClipPos(v.vertex); o.color = v.color; o.uv = v.uv; o.bars = v.bars; return o; }
            float4 frag (v2f i) : SV_Target
            {
                if (_Mode > 1.5) { float a = i.color.a; a = a * a * (3 - 2 * a); return float4((1 - a).xxx, 1); }
                float3 tint = i.color.rgb * _RayTint.rgb * i.color.a; float2 u = i.uv;
                if (_Mode > .5)
                {
                    float2 q = abs(frac(u * i.bars) - .5), w = i.bars * .055; float glass = smoothstep(.5, .5 - w.x, q.x) * smoothstep(.5, .5 - w.y, q.y); float2 e = smoothstep(0, .07, u) * smoothstep(0, .07, 1 - u);
                    return float4(tint * glass * e.x * e.y, 1);
                }
                float x = sin(saturate(u.x) * 3.1416); return float4(tint * x * x * (.8 + .2 * sin(u.x * 26 + _Time.y * .3)) * smoothstep(1, .2, u.y) * smoothstep(0, .06, u.y), 1);
            }
            ENDCG
        }
    }
}
