// Beams of light that lean along the sun and turn to face the camera around that axis.
Shader "RPG/Shaft"
{
    SubShader
    {
        Tags { "Queue"="Transparent+40" "RenderType"="Transparent" "IgnoreProjector"="True" }
        Cull Off ZWrite Off Blend One One
        Pass
        {
            CGPROGRAM
            #pragma vertex vert
            #pragma fragment frag
            #pragma target 3.0
            #include "UnityCG.cginc"
            sampler2D_float _CameraDepthTexture; float4 _SunDir, _SunBeam;
            struct a2v { float4 vertex : POSITION; float2 uv : TEXCOORD0; float3 kind : TEXCOORD1; };   // kind: width, length, seed
            struct v2f { float4 pos : SV_POSITION; float2 uv : TEXCOORD0; float4 scr : TEXCOORD1; float power : TEXCOORD2; };
            v2f vert (a2v v)
            {
                v2f o; float3 up = -normalize(_SunDir.xyz + float3(0, -.001, 0)), p = v.vertex.xyz; float3 side = normalize(cross(up, _WorldSpaceCameraPos - p));
                p += up * (v.uv.y * v.kind.y - .5) + side * (v.uv.x - .5) * v.kind.x * (.7 + .5 * v.uv.y); o.pos = mul(UNITY_MATRIX_VP, float4(p, 1)); o.uv = v.uv; o.scr = ComputeScreenPos(o.pos); o.scr.z = -mul(UNITY_MATRIX_V, float4(p, 1)).z;
                o.power = .55 + .45 * sin(_Time.y * .35 + v.kind.z * 40); return o;
            }
            float4 frag (v2f i) : SV_Target
            {
                float behind = LinearEyeDepth(SAMPLE_DEPTH_TEXTURE_PROJ(_CameraDepthTexture, UNITY_PROJ_COORD(i.scr))) - i.scr.z; float x = i.uv.x, edge = sin(x * 3.1416); edge *= edge * (.75 + .25 * sin(x * 23 + _Time.y * .2));
                return float4(_SunBeam.rgb * edge * smoothstep(0, .3, i.uv.y) * smoothstep(1, .35, i.uv.y) * saturate(behind * .5) * saturate((i.scr.z - 6) * .1) * i.power, 0);
            }
            ENDCG
        }
    }
}
