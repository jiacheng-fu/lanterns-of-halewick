// Shapes painted on the ground, with a thin pale rim of the same width on small and large ones, so that a red warning still reads on ground lit red by a fire.
#include "UnityCG.cginc"
sampler2D _MainTex; fixed4 _Color; float _Rim;   // rim: 0 none, 1 round, 2 square
struct v2f { float4 pos : SV_POSITION; float2 uv : TEXCOORD0; fixed4 c : COLOR; float2 half_ : TEXCOORD1; };
v2f vert (appdata_full v) { v2f o; o.pos = UnityObjectToClipPos(v.vertex); o.uv = v.texcoord; o.c = v.color; o.half_ = float2(length(unity_ObjectToWorld._m00_m10_m20), length(unity_ObjectToWorld._m01_m11_m21)) * .5; return o; }
float4 Mark (v2f i)
{
    float4 c = tex2D(_MainTex, i.uv) * _Color * i.c * float4(1.4, 1.4, 1.4, 1); if (_Rim < .5) return c;
    float2 p = abs(i.uv * 2 - 1); float d = _Rim > 1.5 ? min((1 - p.x) * i.half_.x, (1 - p.y) * i.half_.y) : (1 - length(p)) * i.half_.x, w = max(fwidth(d), .001), k = saturate(d / w) * saturate((.055 - d) / w + 1) * step(.2, i.half_.x);
    return float4(lerp(c.rgb, float3(1.15, 1.08, .98), k * .9), max(c.a, k * .7));
}
