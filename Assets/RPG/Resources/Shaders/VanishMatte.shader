// The same for the pack's older matte, leaf and self-lit materials.
Shader "RPG/Vanish Matte"
{
    Properties { _Color ("Tint", Color) = (1,1,1,1) _MainTex ("Texture", 2D) = "white" {} _BumpMap ("Normals", 2D) = "bump" {} _Illum ("Glow (A)", 2D) = "white" {} _Lit ("Self lit", Float) = 0 _Cutoff ("Cutoff", Range(0,1)) = 0 _Vanish ("Vanish", Range(0,1)) = 0 }
    SubShader
    {
        Tags { "RenderType"="TransparentCutout" "Queue"="AlphaTest" }
        CGPROGRAM
        #pragma surface surf Lambert fullforwardshadows
        #pragma target 3.0
        #include "Vanish.cginc"
        sampler2D _MainTex, _BumpMap, _Illum; fixed4 _Color; half _Cutoff, _Lit; struct Input { float2 uv_MainTex; float2 uv_Illum; float4 screenPos; };
        void surf (Input i, inout SurfaceOutput o)
        { Vanish(i.screenPos); fixed4 c = tex2D(_MainTex, i.uv_MainTex) * _Color; clip(c.a - _Cutoff); o.Albedo = c.rgb; o.Normal = UnpackNormal(tex2D(_BumpMap, i.uv_MainTex)); o.Emission = c.rgb * tex2D(_Illum, i.uv_Illum).a * _Lit; o.Alpha = 1; }
        ENDCG
    }
    FallBack "Legacy Shaders/Transparent/Cutout/VertexLit"
}
