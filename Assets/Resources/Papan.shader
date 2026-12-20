Shader "Senja/Papan" {
Properties { _MainTex("Glyphs",2D)="white"{} }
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
TEXTURE2D(_MainTex);SAMPLER(sampler_MainTex);
struct V {float4 pos:SV_POSITION;float2 uv:TEXCOORD0;};
V vert(float4 p:POSITION,float2 uv:TEXCOORD0){
 V v;v.pos=TransformObjectToHClip(p.xyz);v.uv=uv;return v;
}
half4 frag(V i):SV_Target {
 return half4(2.7,1.78,.86,SAMPLE_TEXTURE2D(_MainTex,sampler_MainTex,i.uv).a);
}
ENDHLSL
}
}
}
