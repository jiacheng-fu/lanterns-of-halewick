// The lantern light on the ground at a door. It is laid over whatever is there (steps, slopes, planks) by way of the depth picture, so it needs no shape of its own,
// and where a building stands in front of it a paler ring shows through. Above it hangs a low veil of light with a few rising sparks.
Shader "RPG/DoorMark"
{
    Properties { _Mark ("Strength, chosen, shut, seed", Vector) = (1,0,0,0) }
    SubShader
    {
        Tags { "Queue"="Transparent-10" "RenderType"="Transparent" "IgnoreProjector"="True" "DisableBatching"="True" }
        Cull Front ZWrite Off ZTest Always Blend One OneMinusSrcAlpha
        Pass
        {
            CGPROGRAM
            #pragma vertex vert
            #pragma fragment frag
            #pragma target 3.0
            #include "UnityCG.cginc"
            sampler2D_float _CameraDepthTexture; float4 _Mark;
            struct a2v { float4 vertex : POSITION; float2 uv : TEXCOORD0; };   // uv: the way round and the height on the veil, or -1 on the box
            struct v2f { float4 pos : SV_POSITION; float2 uv : TEXCOORD0; float4 scr : TEXCOORD1; float3 at : TEXCOORD2; float eye : TEXCOORD3; };
            v2f vert (a2v v) { v2f o; o.pos = UnityObjectToClipPos(v.vertex); o.uv = v.uv; o.scr = ComputeScreenPos(o.pos); o.at = mul(unity_ObjectToWorld, v.vertex).xyz; o.eye = -UnityObjectToViewPos(v.vertex).z; return o; }
            // ring, eight small flames round it, and light on the floor that is brightest towards the door
            float3 Shape (float2 p)
            {
                float d = length(p), a = atan2(p.x, p.y), shut = _Mark.z; float turn = _Time.y * .22 * (1 - shut);
                float ring = exp(-pow((d - .8) / .075, 2)); float petal = exp(-pow((d - .98) / .055, 2)) * smoothstep(.45, .95, cos((a + turn) * 8)) * (1 - shut);
                float fill = smoothstep(1.12, .1, d) * (.46 + .3 * saturate(p.y)) * (1 - .45 * shut); float bar = shut * smoothstep(.09, .05, abs(p.y)) * step(d, .8);
                return float3(saturate(ring + petal * .9 + bar * .8), fill, exp(-pow((d - .9) / .07, 2)) + exp(-pow((d - .7) / .06, 2)) * .6);   // the last is a dark seam, so that the ring stands out on sand and snow
            }
            float4 frag (v2f i) : SV_Target
            {
                float scene = LinearEyeDepth(SAMPLE_DEPTH_TEXTURE_PROJ(_CameraDepthTexture, UNITY_PROJ_COORD(i.scr))), shut = _Mark.z, pick = _Mark.y; float3 cam = _WorldSpaceCameraPos, ray = (i.at - cam) / i.eye;
                float beat = lerp(1, .84 + .16 * sin(_Time.y * 1.7 + _Mark.w), 1 - shut); float3 s = 0; float veil = 0;
                float3 gold = lerp(float3(1, .27, .012), float3(.16, .17, .22), shut);
                if (i.uv.x < 0)
                {
                    float3 p = mul(unity_WorldToObject, float4(cam + ray * scene, 1)).xyz; float3 up = normalize(cross(ddy(cam + ray * scene), ddx(cam + ray * scene))); float on = smoothstep(.42, .3, abs(p.y)) * smoothstep(.3, .6, abs(up.y));   // the floor, not whoever stands on it
                    float3 c = mul(unity_WorldToObject, float4(cam, 1)).xyz, r = mul((float3x3)unity_WorldToObject, ray); float far = -c.y / min(r.y, -.0001); float2 q = c.xz + r.xz * far; float deep = smoothstep(1.6, 2.6, far - scene);
                    s = Shape(on > 0 ? p.xz : q) * (on > 0 ? on : deep * float3(.75, .5, 0)); if (deep > 0 && on <= 0) s.y *= step(length(q), 1.2);
                }
                else
                {
                    float seen = max(saturate((scene - i.eye) * 3), .5 * smoothstep(1.6, 2.6, i.eye - scene)), h = i.uv.y; float2 g = float2(i.uv.x * 16, h * 1.6 - _Time.y * .16); float n = frac(sin(floor(g.x) * 91.7 + _Mark.w) * 437.5); g.y += n * 3;
                    float2 f = frac(g) - .5; float w = frac(sin(dot(float2(floor(g.x), floor(g.y)), float2(12.99, 78.2))) * 43758.5); f.x += (w - .5) * .5; float spark = smoothstep(.13, .02, length(f * float2(1, 2.6))) * step(.45, w) * smoothstep(0, .1, h);
                    float side = abs(dot(normalize(_WorldSpaceCameraPos.xz - unity_ObjectToWorld._m03_m23), normalize(i.at.xz - unity_ObjectToWorld._m03_m23))); side = smoothstep(.1, .8, side);
                    veil = (pow(1 - h, 1.8) * (.13 + .1 * pick) * side + spark * (1 - h) * (.7 + .5 * pick)) * seen * (1 - shut);
                }
                float power = _Mark.x * beat; float a = saturate(s.x * (.9 + .1 * pick) + s.y * (.75 + .5 * pick)) * power; float3 lit = lerp(gold, float3(1, .43, .05), saturate(s.x * .5 + pick * .35) * (1 - shut));
                return float4(lit * (a * (.95 + .4 * pick) + veil * power), saturate(a * .85 + s.z * .6 * power));
            }
            ENDCG
        }
    }
}
