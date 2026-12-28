// What grows, lies and is washed up on the Long Strand: cut out of one small sheet, tinted by the colours of the mesh. Alpha 1 bends in the sea wind, alpha 0 stands still.
Shader "RPG/Strand Growth"
{
    Properties { _Color ("Tint", Color) = (1,1,1,1) _MainTex ("Texture", 2D) = "white" {} _Cutoff ("Cutoff", Range(0,1)) = .5 _Through ("Light let through", Range(0,6)) = .4 _Vanish ("Vanish", Range(0,1)) = 0 _Moon ("Under the moon", Vector) = (.8,.9,1.05,.5) }
    SubShader
    {
        Tags { "RenderType"="TransparentCutout" "Queue"="AlphaTest" } Cull Off Offset -1, -1
        CGPROGRAM
        #pragma surface surf Lambert addshadow fullforwardshadows vertex:vert
        #pragma target 3.5
        #include "Vanish.cginc"
        #include "Worn.cginc"
        sampler2D _MainTex; fixed4 _Color; half _Cutoff, _Through; half4 _Moon; float _Night; struct Input { float2 uv_MainTex; float4 screenPos; float3 worldPos; float3 n; fixed4 color : COLOR; };
        void vert (inout appdata_full v, out Input o)
        {
            UNITY_INITIALIZE_OUTPUT(Input, o); float3 w = mul(unity_ObjectToWorld, v.vertex).xyz; float t = _Time.y, gust = .5 + .5 * sin(t * .8 - w.x * .11 + w.z * .05);   // gusts run in from the sea
            w.x += (-.1 - .16 * gust + .05 * sin(t * 3.1 + w.x * 1.9 + w.z * 1.3)) * v.color.a; w.y -= .05 * gust * v.color.a; v.vertex = mul(unity_WorldToObject, float4(w, 1)); o.n = UnityObjectToWorldNormal(v.normal);
        }
        void surf (Input i, inout SurfaceOutput o)
        {
            #ifndef UNITY_PASS_SHADOWCASTER
            Vanish(i.screenPos);
            #endif
            fixed4 c = tex2D(_MainTex, i.uv_MainTex) * _Color; clip(c.a - _Cutoff); c.rgb *= i.color.rgb; float2 p = i.worldPos.xz; c.rgb *= 1 + (WCloud(p * .13 + i.worldPos.y * .2) - .5) * .5; c.rg *= 1 + (WCloud(p * .035 + 70) - .5) * float2(.36, .12);
            c.rgb = lerp(c.rgb, dot(c.rgb, half3(.3, .59, .11)) * _Moon.rgb, _Night * _Moon.a) * (1 - .45 * _Night * i.color.a);   // no green under the moon
            o.Albedo = c.rgb; o.Emission = c.rgb * WThrough(i.worldPos, normalize(i.n)) * _Through * i.color.a * (1 - .7 * _Night); o.Alpha = 1;
        }
        ENDCG
    }
    FallBack "Legacy Shaders/Transparent/Cutout/VertexLit"
}
