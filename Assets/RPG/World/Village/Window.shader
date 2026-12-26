// House windows: cool glass by day, lamplight after dark.
Shader "RPG/Window"
{
    Properties { _Day ("Day", Color) = (.16,.24,.3,1) _Glow ("Night glow", Color) = (1,.62,.26,1) _Power ("Power", Float) = 1.7 _Vanish ("Vanish", Range(0,1)) = 0 }
    SubShader
    {
        Tags { "RenderType"="Opaque" }
        CGPROGRAM
        #pragma surface surf Lambert
        #pragma target 3.0
        #include "../../Resources/Shaders/Vanish.cginc"
        fixed4 _Day, _Glow; float _Power, _Night; struct Input { float3 worldPos; float4 screenPos; };
        void surf (Input i, inout SurfaceOutput o) { Vanish(i.screenPos); float shine = step(.86, frac((i.worldPos.x + i.worldPos.z) * .6 + i.worldPos.y * .5)); o.Albedo = _Day.rgb * (1 + shine * .8); o.Emission = _Glow.rgb * _Power * _Night * (.8 + .2 * sin(i.worldPos.x * 3 + i.worldPos.z)); o.Alpha = 1; }
        ENDCG
    }
    FallBack "Diffuse"
}
