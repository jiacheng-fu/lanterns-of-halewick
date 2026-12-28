// Terrain grass that lies down around the people walking in it, and more so on the camera's side, so nobody is up to the neck in wheat.
// It has the name of Unity's own grass shader, so every terrain uses this one instead.
Shader "Hidden/TerrainEngine/Details/BillboardWavingDoublePass"
{
    Properties { _WavingTint ("Fade Color", Color) = (.7,.6,.5,0) _MainTex ("Base (RGB) Alpha (A)", 2D) = "white" {} _WaveAndDistance ("Wave and distance", Vector) = (12,3.6,1,1) _Cutoff ("Cutoff", float) = .5 }
    SubShader
    {
        Tags { "Queue"="Geometry+200" "IgnoreProjector"="True" "RenderType"="GrassBillboard" "DisableBatching"="True" }
        Cull Off LOD 200 ColorMask RGB
        CGPROGRAM
        #pragma surface surf Lambert vertex:Tread addshadow exclude_path:deferred
        #include "UnityCG.cginc"
        #include "TerrainEngine.cginc"
        sampler2D _MainTex; fixed _Cutoff; float4 _Tread[16]; float _TreadCount;
        struct Input { float2 uv_MainTex; fixed4 color : COLOR; };
        void Tread (inout appdata_full v)
        {
            float3 root = mul(unity_ObjectToWorld, float4(v.vertex.xyz, 1)).xyz; float up = 1, lean = 0; int n = (int)_TreadCount;
            for (int i = 0; i < n; i++)
            {
                float2 d = root.xz - _Tread[i].xz; float r = abs(_Tread[i].w), low = _Tread[i].w < 0 ? .62 : .24; if (d.y > 0) d.y *= .52;
                float k = 1 - smoothstep(r * .55, r, length(d)); up = min(up, lerp(1, low, k)); lean += k * sign(d.x) * saturate(abs(d.x) * 2);
            }
            float tall = v.tangent.y; v.tangent.x -= clamp(lean, -1, 1) * tall * .45; v.tangent.y = tall * up; WavingGrassBillboardVert(v);
        }
        void surf (Input IN, inout SurfaceOutput o) { fixed4 c = tex2D(_MainTex, IN.uv_MainTex) * IN.color; o.Albedo = c.rgb; o.Alpha = c.a; clip(o.Alpha - _Cutoff); o.Alpha *= IN.color.a; }
        ENDCG
    }
    Fallback Off
}
