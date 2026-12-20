Shader "Senja/Gerimis" {
SubShader {
Tags {"RenderPipeline"="UniversalPipeline" "RenderType"="Transparent" "Queue"="Transparent"}
Pass {
Blend SrcAlpha OneMinusSrcAlpha
ZWrite Off
Cull Off
HLSLPROGRAM
#pragma vertex vert
#pragma fragment frag
#include "Packages/com.unity.render-pipelines.universal/ShaderLibrary/Core.hlsl"
struct V { float4 pos:SV_POSITION; float2 uv:TEXCOORD0; half4 tint:COLOR; };
V vert(float4 p:POSITION, float2 uv:TEXCOORD0, half4 tint:COLOR) {
 V v;v.pos=TransformObjectToHClip(p.xyz);v.uv=uv;v.tint=tint;return v;
}
half4 frag(V i):SV_Target {return half4(i.tint.rgb,i.tint.a*saturate(1.0-length(i.uv-.5)*2));}
ENDHLSL
}
}
}
