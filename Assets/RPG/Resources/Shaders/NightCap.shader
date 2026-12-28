// Toadstools of the Tanglewood: plain by day, and after dark their gills and pale spots give off a little light of their own.
Shader "RPG/NightCap"
{
    Properties { _Color ("Colour", Color) = (1,1,1,1) _MainTex ("Picture", 2D) = "white" {} _Glow ("Glow after dark", Color) = (.35,.9,.7,1) _From ("How pale before it glows", Range(0,1)) = .45 }
    SubShader
    {
        Tags { "RenderType"="Opaque" } LOD 150
        CGPROGRAM
        #pragma surface surf Lambert addshadow
        #pragma target 3.0
        sampler2D _MainTex; fixed4 _Color; half4 _Glow; half _From; float _Night; struct Input { float2 uv_MainTex; float3 worldPos; };
        void surf (Input i, inout SurfaceOutput o)
        {
            fixed4 c = tex2D(_MainTex, i.uv_MainTex) * _Color; o.Albedo = c.rgb; half pale = smoothstep(_From, _From + .18, min(c.g, c.b * 1.35)); float breath = .82 + .18 * sin(_Time.y * .9 + i.worldPos.x * .35 + i.worldPos.z * .27);
            o.Emission = _Glow.rgb * (_Glow.a * _Night * pale * breath); o.Alpha = 1;
        }
        ENDCG
    }
    FallBack "Diffuse"
}
