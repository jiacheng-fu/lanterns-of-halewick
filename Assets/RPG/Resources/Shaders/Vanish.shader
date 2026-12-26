// Stands in for the pack's Standard materials while scenery fades out of the camera's way. The shadow stays whole.
Shader "RPG/Vanish"
{
    Properties { _Color ("Tint", Color) = (1,1,1,1) _MainTex ("Texture", 2D) = "white" {} _BumpMap ("Normals", 2D) = "bump" {} _BumpScale ("Bumps", Float) = 1 _OcclusionMap ("Occlusion", 2D) = "white" {} _OcclusionStrength ("Occlusion strength", Range(0,1)) = 1 _Glossiness ("Smooth", Range(0,1)) = 0 _Metallic ("Metal", Range(0,1)) = 0 [HDR] _EmissionColor ("Glow", Color) = (0,0,0,1) _EmissionMap ("Glow map", 2D) = "white" {} _Cutoff ("Cutoff", Range(0,1)) = 0 _Vanish ("Vanish", Range(0,1)) = 0 }
    SubShader
    {
        Tags { "RenderType"="TransparentCutout" "Queue"="AlphaTest" }
        CGPROGRAM
        #pragma surface surf Standard fullforwardshadows
        #pragma target 3.0
        #include "Vanish.cginc"
        sampler2D _MainTex, _BumpMap, _OcclusionMap, _EmissionMap; fixed4 _Color; half4 _EmissionColor; half _BumpScale, _OcclusionStrength, _Glossiness, _Metallic, _Cutoff; struct Input { float2 uv_MainTex; float4 screenPos; };
        void surf (Input i, inout SurfaceOutputStandard o)
        {
            Vanish(i.screenPos); fixed4 c = tex2D(_MainTex, i.uv_MainTex) * _Color; clip(c.a - _Cutoff); o.Albedo = c.rgb; o.Normal = UnpackScaleNormal(tex2D(_BumpMap, i.uv_MainTex), _BumpScale);
            o.Occlusion = lerp(1, tex2D(_OcclusionMap, i.uv_MainTex).g, _OcclusionStrength); o.Smoothness = _Glossiness; o.Metallic = _Metallic; o.Emission = tex2D(_EmissionMap, i.uv_MainTex).rgb * _EmissionColor.rgb; o.Alpha = 1;
        }
        ENDCG
    }
    FallBack "Legacy Shaders/Transparent/Cutout/VertexLit"
}
