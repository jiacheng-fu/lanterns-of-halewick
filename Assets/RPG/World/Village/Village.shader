// Painted walls and roofs. Snow gathers on anything that faces the sky.
Shader "RPG/Village"
{
    Properties { _Color ("Tint", Color) = (1,1,1,1) _MainTex ("Texture", 2D) = "white" {} _Snow ("Snow", Range(0,1)) = 0 _Cutoff ("Cutoff", Range(0,1)) = 0 _Vanish ("Vanish", Range(0,1)) = 0 }
    SubShader
    {
        Tags { "RenderType"="Opaque" } Cull Off
        CGPROGRAM
        #pragma surface surf Lambert addshadow fullforwardshadows
        #pragma target 3.0
        #include "../../Resources/Shaders/Vanish.cginc"
        sampler2D _MainTex; fixed4 _Color; float _Snow, _Cutoff; struct Input { float2 uv_MainTex; float3 worldNormal; float3 worldPos; float4 screenPos; };
        void surf (Input i, inout SurfaceOutput o)
        {
            #ifndef UNITY_PASS_SHADOWCASTER
            Vanish(i.screenPos);
            #endif
            fixed4 c = tex2D(_MainTex, i.uv_MainTex) * _Color; clip(c.a - _Cutoff); float3 p = floor(i.worldPos * 14) / 14; float n = frac(sin(dot(p, float3(12.99, 78.23, 37.7))) * 43758.5) * .1 + sin(p.x * 2.3 + p.z) * sin(p.z * 1.9 - p.x * .7) * .12;
            float s = smoothstep(.42, .56, normalize(i.worldNormal).y + n) * _Snow; o.Albedo = lerp(c.rgb, float3(.5, .57, .7), s); o.Alpha = 1;
        }
        ENDCG
    }
    FallBack "Diffuse"
}
