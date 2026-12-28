// The land itself. Layers marked metallic 1 are laid by hand (paving, furrows) and keep their pattern;
// layers marked smoothness 1 are rock faces and are painted on from the side, so they never smear down a slope.
#include "UnityPBSLighting.cginc"
#include "Worn.cginc"
struct Input { float2 tc; float3 at; float3 n; UNITY_FOG_COORDS(2) };
float _Sea; sampler2D _Control; float4 _Control_TexelSize; sampler2D _Splat0, _Splat1, _Splat2, _Splat3; float4 _Splat0_ST, _Splat1_ST, _Splat2_ST, _Splat3_ST; half _Metallic0, _Metallic1, _Metallic2, _Metallic3, _Smoothness0, _Smoothness1, _Smoothness2, _Smoothness3;
#ifdef _NORMALMAP
sampler2D _Normal0, _Normal1, _Normal2, _Normal3; float _NormalScale0, _NormalScale1, _NormalScale2, _NormalScale3;
#endif
#ifdef _ALPHATEST_ON
sampler2D _TerrainHolesTexture;
#endif
void vert (inout appdata_full v, out Input o)
{
    UNITY_INITIALIZE_OUTPUT(Input, o); v.tangent.xyz = cross(v.normal, float3(0, 0, 1)); v.tangent.w = -1; o.tc = v.texcoord.xy; o.at = mul(unity_ObjectToWorld, v.vertex).xyz; o.n = UnityObjectToWorldNormal(v.normal);
    float4 pos = UnityObjectToClipPos(v.vertex); UNITY_TRANSFER_FOG(o, pos);
}
half3 Face(sampler2D t, float3 at, float3 n)
{
    float3 p = at / 13; float2 dx = ddx(p.xz), dy = ddy(p.xz); float3 w = pow(abs(n) * float3(1, .8, 1), 6); w /= w.x + w.y + w.z;
    float2 a = p.zy, b = p.xy, c = p.xz; return tex2Dgrad(t, a, ddx(a), ddy(a)).rgb * w.x + tex2Dgrad(t, b, ddx(b), ddy(b)).rgb * w.z + tex2Dgrad(t, c, dx, dy).rgb * w.y;
}
void surf (Input i, inout SurfaceOutputStandard o)
{
    #ifdef _ALPHATEST_ON
    clip(tex2D(_TerrainHolesTexture, i.tc).r - .0005);
    #endif
    // edges between kinds of ground wander a little instead of fading like mist
    float2 q = floor(i.at.xz * 16) / 16; float2 stray = float2(WNoise(q * 2.3) + WNoise(q * 6.1) * .6, WNoise(q * 2.3 + 50) + WNoise(q * 6.1 + 50) * .6) - .8;
    float2 cuv = (i.tc * (_Control_TexelSize.zw - 1) + .5 + stray * 1.7) * _Control_TexelSize.xy; half4 k = tex2D(_Control, cuv); half weight = dot(k, 1);
    #ifdef TERRAIN_SPLAT_ADDPASS
    clip(weight == 0 ? -1 : 1);
    #endif
    k /= weight + 1e-3; Shuffle s = WShuffle(i.at.xz); half3 c = 0, bump = 0; float3 n = normalize(i.n);
    #ifdef _NORMALMAP
    #define BUMP(j) { float2 e = _Metallic##j > .5 ? 0 : s.k > .5 ? s.b : s.a; half4 t = tex2Dgrad(_Normal##j, uv + e, dx, dy); half3 u = UnpackNormalWithScale(t, _NormalScale##j); bump += u * k[j]; }
    #else
    #define BUMP(j)
    #endif
    #define LAYER(j) { float2 uv = i.tc * _Splat##j##_ST.xy + _Splat##j##_ST.zw, dx = ddx(uv), dy = ddy(uv); UNITY_BRANCH if (k[j] > .002) { c += k[j] * (_Smoothness##j > .5 ? Face(_Splat##j, i.at, n) : WTex(_Splat##j, uv, dx, dy, s, _Metallic##j).rgb); BUMP(j) } }
    LAYER(0) LAYER(1) LAYER(2) LAYER(3)
    o.Albedo = WornGround(c, i.at.xz + i.at.y * .37); o.Alpha = weight;
    // ground by the water is dark and a little shiny where the waves have been
    float dry = 1; UNITY_BRANCH if (i.at.y - _Sea < .8) dry = smoothstep(.02, .5, i.at.y - _Sea - (WCloud(q * .5) - .5) * .5); o.Albedo *= lerp(.66, 1, dry); float wet = (1 - dry) * step(_Sea - .4, i.at.y) * .45;
    UNITY_BRANCH if (_Damp > .01) { half pool = WPuddle(i.at.xz, n.y); o.Albedo *= 1 - .5 * pool; wet = max(wet, lerp(.3 * _Damp, .86, pool)); }
    // a few crystals catch the sun in open snow
    half snow = smoothstep(.02, .06, o.Albedo.b - o.Albedo.r) * smoothstep(.2, .4, o.Albedo.g); o.Emission = 0; UNITY_BRANCH if (snow > .001) { float spark = WHash(floor(i.at.xz * 22)); o.Emission = _SunBeam.rgb * snow * step(.994, spark) * pow(saturate(sin(spark * 9000 + dot(_WorldSpaceCameraPos.xz, float2(1.7, 1.3)) + _Time.y * .7)), 6) * 9; }
    o.Smoothness = wet; o.Metallic = 0;
    #ifdef _NORMALMAP
    bump.z += 1e-3; o.Normal = normalize(bump);
    #endif
}
void final (Input i, SurfaceOutputStandard o, inout fixed4 color)
{
    color *= o.Alpha;
    #ifdef TERRAIN_SPLAT_ADDPASS
    UNITY_APPLY_FOG_COLOR(i.fogCoord, color, fixed4(0,0,0,0));
    #else
    UNITY_APPLY_FOG(i.fogCoord, color);
    #endif
}
void deep (Input i, SurfaceOutputStandard o, inout half4 g0, inout half4 g1, inout half4 g2, inout half4 e) { UnityStandardDataApplyWeightToGbuffer(g0, g1, g2, o.Alpha); e *= o.Alpha; }
