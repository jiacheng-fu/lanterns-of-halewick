Shader "RPG/GroundMark"
{
    Properties { _MainTex ("Shape", 2D) = "white" {} _Color ("Colour", Color) = (1,0,0,1) _Rim ("Rim: 0 none, 1 round, 2 square", Float) = 0 }
    SubShader
    {
        Tags { "Queue"="Transparent-20" "RenderType"="Transparent" "IgnoreProjector"="True" }
        Cull Off ZWrite Off Blend SrcAlpha OneMinusSrcAlpha Offset -8, -400
        Pass
        {
            CGPROGRAM
            #pragma vertex vert
            #pragma fragment frag
            #include "GroundMark.cginc"
            fixed4 frag (v2f i) : SV_Target { return Mark(i); }
            ENDCG
        }
    }
}
