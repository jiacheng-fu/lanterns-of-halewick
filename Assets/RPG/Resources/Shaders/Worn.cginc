// Weather and wear fixed to the world, so a repeated texture never looks the same in two places.
// Everything is worked out on small squares, to sit well with the pixel sprites.
#ifndef RPG_WORN
#define RPG_WORN
float WHash(float2 p) { float3 q = frac(p.xyx * float3(.1031, .1030, .0973)); q += dot(q, q.yzx + 33.33); return frac((q.x + q.y) * q.z); }
/// The same numbers from a small picture (see WornNoise.cs), for whole p. Working them out for every dot took two thirds of the time on a laptop's graphics chip.
sampler2D _WornNoise;
float WCell(float2 p) { return tex2Dlod(_WornNoise, float4((p + .5) / 256, 0, 0)).r; }
float WNoise(float2 p) { float2 i = floor(p), f = p - i; f = f * f * (3 - 2 * f); return tex2Dlod(_WornNoise, float4((i + f + .5) / 256, 0, 0)).r; }
/// Three sizes of that noise on top of each other, already added up.
sampler2D _WornCloud;
float WCloud(float2 p) { return tex2Dlod(_WornCloud, float4(p / 128, 0, 0)).r; }
/// Grain is dropped where the squares get smaller than the screen's own dots, or it would shimmer.
float WGrain(float2 p, float per) { float2 q = p * per; return (WCell(floor(q)) - .5) * saturate(1.6 - length(fwidth(q))); }

/// How wet the rain has left everything, 0 to 1. Set by Shower.cs.
half _Damp;
/// Water standing in the hollows of level ground, on the same small squares as everything else.
half WPuddle(float2 p, float up) { float2 q = floor(p * 16) / 16; return _Damp * smoothstep(.985, .998, up) * smoothstep(.61 - .02 * _Damp, .66, WCloud(q * .21 + 70) * .86 + WCloud(q * .9 + 12) * .14); }

/// Ground: broad light and dark, dry and damp patches, then grain.
half3 WornGround(half3 c, float2 p)
{
    float2 q = floor(p * 16) / 16; float broad = WCloud(q * .043) - .5, mid = WCloud(q * .19 + 31) - .5, small = WCloud(q * .83 + 5) - .5;
    c *= 1 + broad * .5 + mid * .42 + small * .26 + WGrain(p, 16) * .12;
    float damp = WCloud(q * .071 + 90) - .5; return c * (1 + damp * half3(.34, .06, -.3)) * (1 - .3 * _Damp);
}
/// Walls streak downwards; anything that faces the sky bleaches in patches and gathers a little moss.
half3 WornWall(half3 c, float3 at, float up, float amount)
{
    float3 a = floor(at * 20) / 20; float sky = smoothstep(.2, .45, up); float2 w = float2(a.x * .8 + a.z * .83, a.y);
    float streak = WCloud(w * float2(1.5, .22)) - .5, blot = WCloud(w * .42 + 11) - .5; float wall = streak * .34 + blot * .3;
    float bleach = WCloud(a.xz * .36 + 20) - .5, patch = WCloud(a.xz * 1.7 + 40) - .5; float roof = bleach * .56 + patch * .42;
    half3 o = c * (1 + (lerp(wall, roof, sky) + WGrain(float2(at.x + at.z, at.y + at.z * .5), 20) * .12) * amount);
    float moss = smoothstep(.57, .7, WCloud(a.xz * .55 + 60)) * smoothstep(.36, .6, WCloud(a.xz * 2.9)) * sky; half l = dot(c, half3(.3, .59, .11));
    return lerp(o, half3(.62, .8, .34) * (l * .8 + .05), moss * .5 * amount) * (1 - .2 * _Damp * (.5 + .5 * sky));
}

/// Sunlight that passes through thin things (leaves, petals, cloth): strongest when the sun shines towards the camera on a face turned away from it.
float4 _SunDir, _SunBeam;
half3 WThrough(float3 at, float3 n) { float3 v = normalize(_WorldSpaceCameraPos - at); float facing = saturate(dot(_SunDir.xyz, v) * .5 + .5), back = saturate(dot(n, _SunDir.xyz) * .5 + .6); return _SunBeam.rgb * facing * facing * back; }

/// Two shifted copies of a ground texture, blended where a slow noise passes from one step to the next: no visible tile.
struct Shuffle { float2 a, b; float k; };
Shuffle WShuffle(float2 p) { Shuffle s; float n = WNoise(p * .11 + 3) * 6 + WNoise(p * .9) * .5, i = floor(n); s.a = floor(sin(i * float2(3, 7) + 1) * 256) / 256; s.b = floor(sin((i + 1) * float2(3, 7) + 1) * 256) / 256; s.k = smoothstep(.35, .65, n - i); return s; }
fixed4 WTex(sampler2D t, float2 uv, float2 dx, float2 dy, Shuffle s, float whole) { return whole > .5 ? tex2Dgrad(t, uv, dx, dy) : lerp(tex2Dgrad(t, uv + s.a, dx, dy), tex2Dgrad(t, uv + s.b, dx, dy), s.k); }
#endif
