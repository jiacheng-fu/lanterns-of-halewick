// The dark on the moor: sheets of it lie over the ground, and every lamp cuts a hole. No textures and no depth, so it costs next to nothing.
Shader "RPG/HollinDark"
{
    Properties { _Color ("Colour", Color) = (.03,.02,.07,.8) }
    SubShader
    {
        Tags { "Queue"="Transparent+30" "RenderType"="Transparent" "IgnoreProjector"="True" }
        Cull Off ZWrite Off Blend SrcAlpha OneMinusSrcAlpha
        Pass
        {
            CGPROGRAM
            #pragma vertex vert
            #pragma fragment frag
            #include "UnityCG.cginc"
            fixed4 _Color; float4 _HollinPool[8]; int _HollinPools;
            struct v2f { float4 pos : SV_POSITION; float3 at : TEXCOORD0; fixed a : COLOR; };
            v2f vert (appdata_full v) { v2f o; o.at = mul(unity_ObjectToWorld, v.vertex).xyz; o.pos = UnityObjectToClipPos(v.vertex); o.a = v.color.a; return o; }
            fixed4 frag (v2f i) : SV_Target
            {
                float t = _Time.y; float2 p = i.at.xz + i.at.y * 3; float w = sin(p.x * .42 + t * .31) + sin(p.y * .5 - t * .27 + p.x * .2) + sin((p.x - p.y) * .9 + t * .5) * .5; float a = i.a * (.88 + .1 * w), rim = 0;
                for (int k = 0; k < _HollinPools; k++) { float d = length(i.at.xz - _HollinPool[k].xz), r = _HollinPool[k].w + w * .14, s = smoothstep(r * .72, r + .5, d); a *= s; rim = max(rim, (1 - s) * s * 4); }
                return fixed4(_Color.rgb + rim * float3(.22, .11, .03), saturate(a) * _Color.a);
            }
            ENDCG
        }
    }
}
