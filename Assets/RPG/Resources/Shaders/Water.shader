// Toon-leaning water: depth colour, shore foam, moving glints and a soft sky tint.
Shader "RPG/Water"
{
    Properties
    {
        _Shallow ("Shallow", Color) = (.28,.68,.68,.72)
        _Deep ("Deep", Color) = (.05,.2,.33,.96)
        _Foam ("Foam", Color) = (.92,.98,1,1)
        _Depth ("Depth range", Float) = 3.2
        _Shore ("Foam width", Float) = .5
        _Speed ("Speed", Float) = 1
        _PeatA ("Shallow, inland", Color) = (.34,.42,.24,.74)
        _PeatB ("Deep, inland", Color) = (.09,.19,.14,.97)
        _Inland ("Brown from x to x, always, on", Vector) = (0,1,0,0)
    }
    SubShader
    {
        Tags { "Queue"="Transparent-10" "RenderType"="Transparent" }
        Pass
        {
            Tags { "LightMode"="ForwardBase" }
            Blend SrcAlpha OneMinusSrcAlpha ZWrite Off Cull Off
            CGPROGRAM
            #pragma vertex vert
            #pragma fragment frag
            #pragma multi_compile_fog
            #pragma target 3.0
            #include "UnityCG.cginc"
            #include "Lighting.cginc"
            fixed4 _Shallow, _Deep, _Foam, _PeatA, _PeatB; float4 _Inland; float _Depth, _Shore, _Speed; UNITY_DECLARE_DEPTH_TEXTURE(_CameraDepthTexture);
            struct v2f { float4 pos : SV_POSITION; float3 world : TEXCOORD0; float4 scr : TEXCOORD1; UNITY_FOG_COORDS(2) float peat : TEXCOORD3; };
            v2f vert (appdata_full v)
            {
                v2f o; o.world = mul(unity_ObjectToWorld, v.vertex).xyz; o.world.y += sin(o.world.x * .5 + _Time.y * _Speed) * .03;
                o.pos = mul(UNITY_MATRIX_VP, float4(o.world, 1)); o.scr = ComputeScreenPos(o.pos); COMPUTE_EYEDEPTH(o.scr.z); o.peat = 1 - v.color.r; UNITY_TRANSFER_FOG(o, o.pos); return o;
            }
            float2 hash (float2 p) { p = float2(dot(p, float2(127.1, 311.7)), dot(p, float2(269.5, 183.3))); return frac(sin(p) * 43758.5453); }
            float cells (float2 p, float t)
            {   // distance to the border between moving cells
                float2 g = floor(p), f = frac(p); float a = 8, b = 8;
                for (int y = -1; y <= 1; y++) for (int x = -1; x <= 1; x++) { float2 o = float2(x, y), h = hash(g + o); h = .5 + .5 * sin(t + 6.283 * h); float d = length(o + h - f); if (d < a) { b = a; a = d; } else b = min(b, d); }
                return b - a;
            }
            fixed4 frag (v2f i) : SV_Target
            {
                float t = _Time.y * _Speed; float2 p = floor(i.world.xz * 16) / 16;                       // chunky pixels to match the sprites
                float scene = LinearEyeDepth(SAMPLE_DEPTH_TEXTURE_PROJ(_CameraDepthTexture, UNITY_PROJ_COORD(i.scr))); float3 ray = i.world - _WorldSpaceCameraPos; float under = (scene / i.scr.z - 1) * -ray.y; under = max(under, 0);
                float k = saturate(under / _Depth); float peat = max(saturate(i.peat), _Inland.w * smoothstep(_Inland.x, _Inland.y, i.world.x + sin(i.world.z * .06) * 9 + sin(i.world.z * .17 + i.world.x * .1) * 4)); fixed4 c = lerp(lerp(_Shallow, _PeatA, peat), lerp(_Deep, _PeatB, peat), k * (2 - k));   // streams bring peat down, the sea is clear
                float2 bend = float2(sin(p.y * .9 + t * .6) + sin(p.y * 2.3 - t * .4) * .5, cos(p.x * .8 - t * .5) + sin(p.x * 2.1 + t * .3) * .5) * .22;
                float w1 = cells(p * float2(.5, .85) + bend + float2(t * .1, t * .04), t * .6), w2 = cells(p * float2(1.1, 1.7) - bend - float2(t * .08, 0), t * .8 + 3), patch = .5 + .5 * sin(p.x * .21 + sin(p.y * .17 + t * .1) * 2 + t * .15);
                float web = (smoothstep(.07, .02, w1) * .6 + smoothstep(.05, .01, w2) * .4) * patch; c.rgb *= .92 + .16 * w1;
                float swell = sin(p.y * .62 + p.x * .11 + t * .55 + sin(p.x * .19 - t * .2) * 1.6) * .6 + sin(p.y * 1.37 - p.x * .23 + t * .8 + sin(p.x * .41) * 1.2) * .4; swell = floor(swell * 11 + .5) / 11; c.rgb *= 1 + swell * lerp(.08, .17, k);   // long low swells, in steps like the rest of the picture
                c.rgb += web * lerp(.13, .05, k) * float3(.8, 1, 1);
                float edge = _Shore * (1 + .5 * sin(t * 1.3 + p.x * .7 + p.y * .5)); float wet = step(.001, under), reach = edge * (.16 + .3 * w1), line1 = (ceil(saturate(1 - under / reach) * 3) / 3) * wet;                      // a thin line where the water touches, then a lace that thins out to sea
                float lace = step(w1, .12 * saturate(1 - under / (edge * 1.25))) * wet; c = lerp(c, _Foam, max(line1 * .7, lace * .4) * _Foam.a);
                float3 light = _LightColor0.rgb * .62 + ShadeSH9(float4(0, 1, 0, 1)) * .75; float3 v = normalize(-ray); float rim = pow(1 - saturate(v.y), 4), moon = smoothstep(.02, .3, light.b - light.r); c.rgb = lerp(c.rgb, dot(c.rgb, float3(.3, .5, .2)) * float3(.68, .98, 1.16), (1 - peat) * .24);   // sea, not paint
                c.rgb = lerp(c.rgb, dot(c.rgb, float3(.3, .5, .2)) * float3(.62, .8, 1.12), moon * .7); c.rgb *= 1 - moon * .22;   // colour goes out of the water at night
                float3 above = lerp(unity_FogColor.rgb, unity_AmbientSky.rgb, .5); c.rgb = c.rgb * light + rim * unity_FogColor.rgb * .35; c.rgb = lerp(c.rgb, above, k * (.1 + .09 * saturate(swell)) * saturate(1.15 - v.y));   // the sky lies on deep water, most on the backs of the swells
                float3 n = normalize(float3(sin(p.x * 2.1 + t) * .12 + (w2 - .3) * .3, 1, cos(p.y * 1.9 + t * .8) * .12)); float glint = pow(saturate(dot(n, normalize(v + _WorldSpaceLightPos0.xyz))), 240); c.rgb += glint * _LightColor0.rgb * 1.6; c.a = saturate(c.a + glint);
                UNITY_APPLY_FOG(i.fogCoord, c); return c;
            }
            ENDCG
        }
    }
}
