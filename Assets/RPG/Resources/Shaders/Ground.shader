// Terrain without visible tiles: see Ground.cginc.
Shader "RPG/Ground"
{
    Properties { _Sea ("Water level", Float) = -99 [HideInInspector] _MainTex ("Base", 2D) = "white" {} [HideInInspector] _Color ("Tint", Color) = (1,1,1,1) [HideInInspector] _TerrainHolesTexture ("Holes", 2D) = "white" {} _Metallic0 ("", Range(0,1)) = 0 _Metallic1 ("", Range(0,1)) = 0 _Metallic2 ("", Range(0,1)) = 0 _Metallic3 ("", Range(0,1)) = 0 _Smoothness0 ("", Range(0,1)) = 0 _Smoothness1 ("", Range(0,1)) = 0 _Smoothness2 ("", Range(0,1)) = 0 _Smoothness3 ("", Range(0,1)) = 0 }
    SubShader
    {
        Tags { "Queue"="Geometry-100" "RenderType"="Opaque" "TerrainCompatible"="True" }
        CGPROGRAM
        #pragma surface surf Standard vertex:vert finalcolor:final finalgbuffer:deep addshadow fullforwardshadows
        #pragma multi_compile_fog
        #pragma multi_compile_local_fragment __ _ALPHATEST_ON
        #pragma multi_compile_local __ _NORMALMAP
        #pragma target 3.5
        #include "Ground.cginc"
        ENDCG
        UsePass "Hidden/Nature/Terrain/Utilities/PICKING"
        UsePass "Hidden/Nature/Terrain/Utilities/SELECTION"
    }
    Dependency "AddPassShader" = "Hidden/RPG/GroundAdd"
    Dependency "BaseMapShader" = "Hidden/TerrainEngine/Splatmap/Standard-Base"
    Dependency "BaseMapGenShader" = "Hidden/TerrainEngine/Splatmap/Standard-BaseGen"
    Fallback "Nature/Terrain/Diffuse"
}
