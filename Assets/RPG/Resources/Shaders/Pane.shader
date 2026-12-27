// Window glass seen from inside: bright by day, deep blue at night.
Shader "RPG/Pane"
{
    Properties { _MainTex ("Picture", 2D) = "white" {} _Power ("Power", Float) = 1.5 }
    SubShader
    {
        Tags { "RenderType"="Opaque" }
        CGPROGRAM
        #pragma surface surf Lambert
        sampler2D _MainTex; float _Power; float4 _RayTint; struct Input { float2 uv_MainTex; };
        void surf (Input i, inout SurfaceOutput o) { float3 c = tex2D(_MainTex, i.uv_MainTex).rgb; o.Albedo = c * .2; o.Emission = c * _RayTint.rgb * _Power + c * float3(.02, .035, .08); o.Alpha = 1; }
        ENDCG
    }
    FallBack "Diffuse"
}
