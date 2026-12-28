// The mist over the sea reaches up into the sky and thins out there, so the two never meet in a hard line. A ring around the camera, as far away as anything can be.
Shader "RPG/Horizon"
{
    SubShader
    {
        Tags { "Queue" = "Geometry+501" "RenderType" = "Transparent" "IgnoreProjector" = "True" }
        Pass
        {
            Blend SrcAlpha OneMinusSrcAlpha ZWrite Off ZTest LEqual Cull Off Lighting Off Fog { Mode Off }
            CGPROGRAM
            #pragma vertex vert
            #pragma fragment frag
            #include "UnityCG.cginc"
            struct v2f { float4 pos : SV_POSITION; float up : TEXCOORD0; };
            v2f vert(appdata_base v)
            {
                v2f o; o.pos = UnityWorldToClipPos(_WorldSpaceCameraPos + v.vertex.xyz * (_ProjectionParams.z * .9)); o.up = v.texcoord.y; return o;
            }
            half4 frag(v2f i) : SV_Target { half a = 1 - saturate(i.up); a = a * a * (3 - 2 * a); return half4(unity_FogColor.rgb, a); }
            ENDCG
        }
    }
}
