// Painted walls and roofs. Snow gathers on anything that faces the sky.
Shader "RPG/Village"
{
    Properties { _Color ("Tint", Color) = (1,1,1,1) _MainTex ("Texture", 2D) = "white" {} _Snow ("Snow", Range(0,1)) = 0 _Cutoff ("Cutoff", Range(0,1)) = 0 _Vanish ("Vanish", Range(0,1)) = 0 }
    SubShader
    {
        Tags { "RenderType"="Opaque" } Cull Off
        CGPROGRAM
        #pragma surface surf Lambert addshadow fullforwardshadows
        #pragma target 3.5
        #include "../../Resources/Shaders/Vanish.cginc"
        #include "../../Resources/Shaders/Worn.cginc"
        sampler2D _MainTex; fixed4 _Color; float _Snow, _Cutoff; struct Input { float2 uv_MainTex; float3 worldNormal; float3 worldPos; float4 screenPos; };
        void surf (Input i, inout SurfaceOutput o)
        {
            #ifndef UNITY_PASS_SHADOWCASTER
            Vanish(i.screenPos);
            #endif
            fixed4 c = tex2D(_MainTex, i.uv_MainTex) * _Color; clip(c.a - _Cutoff); float3 p = floor(i.worldPos * 14) / 14; float n = frac(sin(dot(p, float3(12.99, 78.23, 37.7))) * 43758.5) * .03 + (WCloud(p.xz * 2.2) - .5) * .2 + sin(p.x * 2.3 + p.z) * sin(p.z * 1.9 - p.x * .7) * .12;
            float s = smoothstep(.42, .56, normalize(i.worldNormal).y + n) * _Snow; c.rgb = WornWall(c.rgb, i.worldPos, normalize(i.worldNormal).y, 1); o.Albedo = lerp(c.rgb, float3(.5, .57, .7) * (1 + (WCloud(p.xz * .5) - .5) * .3), s); o.Alpha = 1;
        }
        ENDCG
    }
    FallBack "Diffuse"
}
