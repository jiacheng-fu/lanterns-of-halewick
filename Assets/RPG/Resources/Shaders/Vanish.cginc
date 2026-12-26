// Fine noise fixed to the screen: more of the surface drops out as _Vanish rises from 0 to 1.
float _Vanish;
void Vanish(float4 screenPos) { float2 p = floor(screenPos.xy / max(screenPos.w, 1e-4) * _ScreenParams.xy); clip(frac(52.9829189 * frac(dot(p, float2(.06711056, .00583715)))) - _Vanish * 1.001 + 1e-5); }
