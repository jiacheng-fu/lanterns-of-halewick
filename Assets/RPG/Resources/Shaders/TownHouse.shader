// The harbour houses with roofs and plaster in colours of their own. Slopes facing the sky are roof; pale, colourless parts of the wall are plaster.
Shader "RPG/Town House"
{
    Properties { _Color ("Tint", Color) = (1,1,1,1) _MainTex ("Texture", 2D) = "white" {} _BumpMap ("Normals", 2D) = "bump" {} _Glossiness ("Smooth", Range(0,1)) = 0 _Roof ("Roof", Color) = (1,1,1,1) _Wall ("Plaster", Color) = (1,1,1,1) _Cutoff ("Cutoff", Range(0,1)) = 0 _Vanish ("Vanish", Range(0,1)) = 0 }
    SubShader
    {
        Tags { "RenderType"="Opaque" }
        CGPROGRAM
        #pragma surface surf Standard addshadow fullforwardshadows vertex:vert
        #pragma target 3.5
        #include "Vanish.cginc"
        #include "Worn.cginc"
        sampler2D _MainTex, _BumpMap; fixed4 _Color; half4 _Roof, _Wall; half _Glossiness; struct Input { float2 uv_MainTex; float4 screenPos; float3 worldPos; float up; };
        void vert (inout appdata_full v, out Input o) { UNITY_INITIALIZE_OUTPUT(Input, o); o.up = UnityObjectToWorldNormal(v.normal).y; }
        void surf (Input i, inout SurfaceOutputStandard o)
        {
            #ifndef UNITY_PASS_SHADOWCASTER
            Vanish(i.screenPos);
            #endif
            half3 c = tex2D(_MainTex, i.uv_MainTex).rgb * _Color.rgb; half l = dot(c, half3(.3, .59, .11)), sat = max(c.r, max(c.g, c.b)) - min(c.r, min(c.g, c.b));
            half roof = smoothstep(.22, .42, i.up) * (1 - smoothstep(.95, .985, i.up)), pale = smoothstep(.2, .34, l) * (1 - smoothstep(.1, .22, sat)) * (1 - roof);
            o.Albedo = lerp(lerp(c, l * _Roof.rgb * 2, roof * .82), c * _Wall.rgb, pale); o.Albedo = WornWall(o.Albedo, i.worldPos, i.up, 1); o.Normal = UnpackNormal(tex2D(_BumpMap, i.uv_MainTex)); o.Smoothness = _Glossiness; o.Alpha = 1;
        }
        ENDCG
    }
    FallBack "Diffuse"
}
