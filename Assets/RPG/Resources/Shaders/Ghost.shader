// The faint outline of a building that has faded out of the camera's way. Drawn last, over the player and the scenery.
// Only the nearest surface shows, and the foot of the walls is clearer than the rest, so nobody walks into a house they cannot see.
Shader "RPG/Ghost"
{
    Properties { _Color ("Tint", Color) = (1,1,1,1) _MainTex ("Texture", 2D) = "white" {} _Cutoff ("Cutoff", Range(0,1)) = 0 }
    SubShader
    {
        Tags { "Queue"="Transparent+500" "RenderType"="Transparent" }
        CGINCLUDE
        #include "UnityCG.cginc"
        sampler2D _MainTex; float4 _MainTex_ST; fixed4 _Color; float _Cutoff, _GhostFade, _GhostHigh, _VeilFoot;
        struct v2f { float4 pos : SV_POSITION; float2 uv : TEXCOORD0; float3 at : TEXCOORD1; float3 n : TEXCOORD2; };
        v2f vert (appdata_base v) { v2f o; o.pos = UnityObjectToClipPos(v.vertex); o.uv = TRANSFORM_TEX(v.texcoord, _MainTex); o.at = mul(unity_ObjectToWorld, v.vertex).xyz; o.n = UnityObjectToWorldNormal(v.normal); return o; }
        ENDCG
        Pass
        {
            ZWrite On ColorMask 0
            CGPROGRAM
            #pragma vertex vert
            #pragma fragment frag
            fixed4 frag (v2f i) : SV_Target { clip(tex2D(_MainTex, i.uv).a * _Color.a - _Cutoff); return 0; }
            ENDCG
        }
        Pass
        {
            ZWrite Off ZTest LEqual Offset -1, -1 Blend SrcAlpha OneMinusSrcAlpha
            CGPROGRAM
            #pragma vertex vert
            #pragma fragment frag
            fixed4 frag (v2f i) : SV_Target
            {
                fixed4 c = tex2D(_MainTex, i.uv) * _Color; clip(c.a - _Cutoff); float3 n = normalize(i.n); float rise = i.at.y - _VeilFoot;
                float3 light = ShadeSH9(float4(n, 1)) * .8 + .1 + .1 * saturate(n.y); float foot = 1 - smoothstep(.3, 1.7, rise);
                // one quiet tone for the whole house: bright panes and flower boxes must not hang in the air by themselves
                float grey = dot(c.rgb, float3(.3, .59, .11)); c.rgb = lerp(float3(.36, .4, .5) * (.75 + grey * .5), c.rgb, .22 + .3 * foot);
                // never darker than moonlight, or a ghost at night is only a shadow; the edges of its shape catch a little more
                light = max(light, float3(.62, .7, .85)); float rim = pow(1 - abs(dot(n, normalize(_WorldSpaceCameraPos - i.at))), 2);
                return fixed4(c.rgb * light + .05, _GhostFade * min(lerp(.065 * _GhostHigh, .4, foot) + rim * .1 * lerp(_GhostHigh, 1, foot), .5));
            }
            ENDCG
        }
    }
}
