// Soft glow that always faces the camera. It dims when scenery covers the lamp instead of being cut off by it.
Shader "RPG/Halo"
{
    Properties { _Color ("Colour", Color) = (1,.7,.35,1) _Size ("Radius", Float) = 3 }
    SubShader
    {
        Tags { "Queue"="Transparent+60" "RenderType"="Transparent" "IgnoreProjector"="True" "DisableBatching"="True" }
        Cull Off ZWrite Off ZTest Always Blend One One
        Pass
        {
            CGPROGRAM
            #pragma vertex vert
            #pragma fragment frag
            #pragma target 3.0
            #include "UnityCG.cginc"
            sampler2D_float _CameraDepthTexture; float4 _Color; float _Size;
            struct v2f { float4 pos : SV_POSITION; float2 uv : TEXCOORD0; float see : TEXCOORD1; };
            v2f vert (appdata_base v)
            {
                v2f o; float4 mid = mul(UNITY_MATRIX_V, float4(unity_ObjectToWorld._m03_m13_m23, 1)); float eye = -mid.z, see = 0;
                for (int i = 0; i < 9; i++)
                {
                    float2 k = float2(i % 3 - 1, i / 3 - 1) * .3; float4 s = ComputeScreenPos(mul(UNITY_MATRIX_P, mid + float4(k, 0, 0)));
                    see += LinearEyeDepth(SAMPLE_DEPTH_TEXTURE_LOD(_CameraDepthTexture, float4(s.xy / s.w, 0, 0))) > eye - .9;
                }
                o.see = eye > .5 ? see / 9 : 0; o.uv = v.vertex.xy * 2; o.pos = mul(UNITY_MATRIX_P, mid + float4(o.uv * _Size, 0, 0)); return o;
            }
            float4 frag (v2f i) : SV_Target
            { float r = length(i.uv), f = saturate(1 - r); return float4(_Color.rgb * (f * f * f * .22 + pow(f, 9) * .5 + exp(-r * 26) * 1.6 * f) * i.see, 0); }
            ENDCG
        }
    }
}
