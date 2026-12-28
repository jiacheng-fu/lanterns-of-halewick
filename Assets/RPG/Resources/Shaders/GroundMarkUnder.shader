// The part of a warning that tall grass, wheat or a stone covers: the same shape, fainter, painted over what hides it. It comes before the people and monsters, so it never lies over them.
Shader "RPG/GroundMark Under"
{
    Properties { _MainTex ("Shape", 2D) = "white" {} _Color ("Colour", Color) = (1,0,0,1) _Rim ("Rim: 0 none, 1 round, 2 square", Float) = 0 }
    SubShader
    {
        Tags { "Queue"="AlphaTest-1" "RenderType"="Transparent" "IgnoreProjector"="True" }
        Cull Off ZWrite Off ZTest Greater Blend SrcAlpha OneMinusSrcAlpha Offset -8, -400
        Pass
        {
            CGPROGRAM
            #pragma vertex vert
            #pragma fragment frag
            #include "GroundMark.cginc"
            fixed4 frag (v2f i) : SV_Target { float4 c = Mark(i); c.a *= .45; return c; }
            ENDCG
        }
    }
}
