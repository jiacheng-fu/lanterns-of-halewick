// Lit, shadow-casting pixel sprites for the 2.5D look.
Shader "RPG/SpriteLit"
{
    Properties
    {
        [PerRendererData] _MainTex ("Sprite", 2D) = "white" {}
        _Cutoff ("Alpha cutoff", Range(0,1)) = 0.5
        _Fill ("Self light", Range(0,1)) = 0.28
    }
    SubShader
    {
        Tags { "Queue"="AlphaTest" "RenderType"="TransparentCutout" "DisableBatching"="True" }
        Cull Off
        CGPROGRAM
        #pragma surface surf Sprite vertex:vert addshadow fullforwardshadows
        #pragma target 3.0
        sampler2D _MainTex; half _Cutoff, _Fill;
        struct Input { float2 uv_MainTex; float4 color : COLOR; };
        void vert (inout appdata_full v) { v.normal = float3(0, 0, -1); }
        // Flat response: a sprite is lit evenly whichever way the sun points.
        half4 LightingSprite (SurfaceOutput s, half3 dir, half atten)
        {
            half3 l = _LightColor0.rgb * atten * 0.6;
            #ifndef USING_DIRECTIONAL_LIGHT
            half m = max(l.r, max(l.g, l.b)); l *= 0.5 * (1 - exp(-m / 0.5)) / max(m, 0.001);   // right under a lamp people stay people, not white shapes
            #endif
            return half4(s.Albedo * l, s.Alpha);
        }
        void surf (Input i, inout SurfaceOutput o)
        {
            fixed4 c = tex2D(_MainTex, i.uv_MainTex) * i.color;
            clip(c.a - _Cutoff);
            o.Albedo = c.rgb; o.Emission = c.rgb * _Fill; o.Alpha = 1;
        }
        ENDCG
    }
}
