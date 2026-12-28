// Plain lit surface with wear from the world around it. With _Ground set it is treated as open ground instead of a wall.
Shader "RPG/Worn"
{
    Properties { _Color ("Tint", Color) = (1,1,1,1) _MainTex ("Texture", 2D) = "white" {} _BumpMap ("Normals", 2D) = "bump" {} _BumpScale ("Bumps", Float) = 1 _OcclusionMap ("Occlusion", 2D) = "white" {} _OcclusionStrength ("Occlusion strength", Range(0,1)) = 1 _Glossiness ("Smooth", Range(0,1)) = 0 _Metallic ("Metal", Range(0,1)) = 0 [HDR] _EmissionColor ("Glow", Color) = (0,0,0,1) _EmissionMap ("Glow map", 2D) = "white" {} _Cutoff ("Cutoff", Range(0,1)) = 0 _Vanish ("Vanish", Range(0,1)) = 0 _Wear ("Wear", Range(0,2)) = 1 _Ground ("Is ground", Float) = 0 }
    SubShader
    {
        Tags { "RenderType"="Opaque" }
        CGPROGRAM
        #pragma surface surf Standard addshadow fullforwardshadows vertex:vert
        #pragma shader_feature_local _ALPHATEST_ON
        #pragma target 3.5
        #include "Vanish.cginc"
        #include "Worn.cginc"
        sampler2D _MainTex, _BumpMap, _OcclusionMap, _EmissionMap; fixed4 _Color; half4 _EmissionColor; half _BumpScale, _OcclusionStrength, _Glossiness, _Metallic, _Cutoff, _Wear, _Ground; struct Input { float2 uv_MainTex; float4 screenPos; float3 worldPos; float3 n; };
        void vert (inout appdata_full v, out Input o) { UNITY_INITIALIZE_OUTPUT(Input, o); o.n = UnityObjectToWorldNormal(v.normal); }
        void surf (Input i, inout SurfaceOutputStandard o)
        {
            #ifndef UNITY_PASS_SHADOWCASTER
            Vanish(i.screenPos);
            #endif
            float2 uv = i.uv_MainTex; fixed4 c = _Ground > .5 ? WTex(_MainTex, uv, ddx(uv), ddy(uv), WShuffle(i.worldPos.xz), 0) : tex2D(_MainTex, uv); c *= _Color;
            #ifdef _ALPHATEST_ON
            clip(c.a - _Cutoff);
            #endif
            o.Albedo = _Ground > .5 ? WornGround(c.rgb, i.worldPos.xz) : WornWall(c.rgb, i.worldPos, i.n.y, _Wear); o.Normal = UnpackScaleNormal(tex2D(_BumpMap, uv), _BumpScale);
            o.Occlusion = lerp(1, tex2D(_OcclusionMap, uv).g, _OcclusionStrength); o.Smoothness = _Glossiness; UNITY_BRANCH if (_Damp > .01) { half pool = i.n.y > .98 ? WPuddle(i.worldPos.xz, i.n.y) : 0; o.Albedo *= 1 - .4 * pool; o.Smoothness = max(_Glossiness, lerp(.34 * _Damp * saturate(i.n.y * 1.5), .8, pool)); } o.Metallic = _Metallic; o.Emission = tex2D(_EmissionMap, uv).rgb * _EmissionColor.rgb; o.Alpha = 1;
            #ifdef _ALPHATEST_ON
            // the sheet of small dressings, 8 by 8: leaves and petals, then cloth, flags, palm fronds and banners are thin enough to glow
            float id = floor(uv.x * 8) + floor(uv.y * 8) * 8; float thin = id < 9.5 ? 1 : id == 17 || id >= 20 && id <= 25 || id == 31 || id >= 41 && id <= 43 ? .8 : 0; o.Emission += c.rgb * WThrough(i.worldPos, normalize(i.n)) * thin * 2.2;
            #endif
        }
        ENDCG
    }
    FallBack "Diffuse"
}
