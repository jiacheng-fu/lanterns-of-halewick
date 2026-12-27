// Leaves of the trees: they stir in the wind and let the sun through, so a crown against the light glows at its edge.
Shader "RPG/Leaf Cutout"
{
    Properties { _Color ("Tint", Color) = (1,1,1,1) _MainTex ("Texture", 2D) = "white" {} _BumpMap ("Normals", 2D) = "bump" {} _Cutoff ("Cutoff", Range(0,1)) = .5 _Through ("Light let through", Range(0,6)) = 2.6 _Vanish ("Vanish", Range(0,1)) = 0 }
    SubShader
    {
        Tags { "RenderType"="TransparentCutout" "Queue"="AlphaTest" }
        CGPROGRAM
        #pragma surface surf Lambert addshadow fullforwardshadows vertex:vert
        #pragma target 3.5
        #include "Vanish.cginc"
        #include "Worn.cginc"
        sampler2D _MainTex, _BumpMap; fixed4 _Color; half _Cutoff, _Through; struct Input { float2 uv_MainTex; float4 screenPos; float3 worldPos; float3 n; };
        void vert (inout appdata_full v, out Input o)
        {
            UNITY_INITIALIZE_OUTPUT(Input, o); float3 w = mul(unity_ObjectToWorld, v.vertex).xyz; float t = _Time.y, gust = .5 + .5 * sin(t * .5 + w.x * .06 + w.z * .04);
            w.xz += float2(sin(t * 1.3 + w.x * .5 + w.y * .8), cos(t * 1.1 + w.z * .5 + w.y * .7)) * (.025 + .05 * gust); w.y += sin(t * 2.3 + w.x * 1.7 + w.z * 1.3) * .018; v.vertex = mul(unity_WorldToObject, float4(w, 1)); o.n = UnityObjectToWorldNormal(v.normal);
        }
        void surf (Input i, inout SurfaceOutput o)
        {
            #ifndef UNITY_PASS_SHADOWCASTER
            Vanish(i.screenPos);
            #endif
            fixed4 c = tex2D(_MainTex, i.uv_MainTex) * _Color; clip(c.a - _Cutoff); float2 p = i.worldPos.xz; c.rgb *= 1 + (WCloud(p * .12 + i.worldPos.y * .2) - .5) * .5; c.rg *= 1 + (WCloud(p * .035 + 70) - .5) * float2(.5, .12);
            o.Albedo = c.rgb; o.Normal = UnpackNormal(tex2D(_BumpMap, i.uv_MainTex)); o.Emission = c.rgb * half3(1.1, 1.15, .55) * WThrough(i.worldPos, normalize(i.n)) * _Through; o.Alpha = 1;
        }
        ENDCG
    }
    FallBack "Legacy Shaders/Transparent/Cutout/VertexLit"
}
