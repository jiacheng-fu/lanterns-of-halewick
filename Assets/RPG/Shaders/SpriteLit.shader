// Lit, shadow-casting pixel sprites for the 2.5D look.
Shader "RPG/SpriteLit"
{
    Properties
    {
        [PerRendererData] _MainTex ("Sprite", 2D) = "white" {}
        _Cutoff ("Alpha cutoff", Range(0,1)) = 0.5
        _Fill ("Self light", Range(0,1)) = 0.28
        _Rim ("Light along the upper edges", Range(0,1)) = 0
    }
    SubShader
    {
        Tags { "Queue"="AlphaTest" "RenderType"="TransparentCutout" "DisableBatching"="True" }
        Cull Off
        CGPROGRAM
        #pragma surface surf Sprite vertex:vert addshadow fullforwardshadows
        #pragma target 3.0
        sampler2D _MainTex; float4 _MainTex_TexelSize; half _Cutoff, _Fill, _Rim, _Night;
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
            half3 rim = 0;
            #ifndef UNITY_PASS_SHADOWCASTER
            if (_Rim > 0.01)
            {   // the sky catches the top edge of a dark shape, one picture point thick, so it stands out from dark ground: pale gold by day, moonlight at night
                float2 t = _MainTex_TexelSize.xy; half a = tex2Dlod(_MainTex, float4(i.uv_MainTex + float2(0, t.y), 0, 0)).a, b = tex2Dlod(_MainTex, float4(i.uv_MainTex + float2(t.x, 0), 0, 0)).a, d = tex2Dlod(_MainTex, float4(i.uv_MainTex - float2(t.x, 0), 0, 0)).a;
                rim = lerp(half3(.30, .26, .18), half3(.34, .52, .86), _Night) * _Rim * lerp(.45, 1, _Night) * saturate((1 - step(.5, a)) + .45 * (2 - step(.5, b) - step(.5, d)));
            }
            #endif
            // full sun and the grading after it stretch a picture to nearly twice its contrast: the bright half is held back by day, so faces keep their colour and grey stone does not turn to salt
            half l = dot(c.rgb, half3(.3, .59, .11)); c.rgb *= lerp(1, 1.1 - .85 * l, 1 - _Night);
            o.Albedo = c.rgb; o.Emission = c.rgb * _Fill + rim; o.Alpha = 1;
        }
        ENDCG
    }
}
