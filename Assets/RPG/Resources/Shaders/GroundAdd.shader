// Layers five and up of the land.
Shader "Hidden/RPG/GroundAdd"
{
    Properties { _Sea ("Water level", Float) = -99 [HideInInspector] _TerrainHolesTexture ("Holes", 2D) = "white" {} _Metallic0 ("", Range(0,1)) = 0 _Metallic1 ("", Range(0,1)) = 0 _Metallic2 ("", Range(0,1)) = 0 _Metallic3 ("", Range(0,1)) = 0 _Smoothness0 ("", Range(0,1)) = 0 _Smoothness1 ("", Range(0,1)) = 0 _Smoothness2 ("", Range(0,1)) = 0 _Smoothness3 ("", Range(0,1)) = 0 }
    SubShader
    {
        Tags { "Queue"="Geometry-99" "IgnoreProjector"="True" "RenderType"="Opaque" }
        CGPROGRAM
        #pragma surface surf Standard decal:add vertex:vert finalcolor:final finalgbuffer:deep fullforwardshadows nometa
        #pragma multi_compile_fog
        #pragma multi_compile_local_fragment __ _ALPHATEST_ON
        #pragma multi_compile_local __ _NORMALMAP
        #pragma target 3.5
        #define TERRAIN_SPLAT_ADDPASS
        #include "Ground.cginc"
        ENDCG
    }
    Fallback "Hidden/TerrainEngine/Splatmap/Diffuse-AddPass"
}
