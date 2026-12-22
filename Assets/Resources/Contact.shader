Shader "Senja/Contact" {
SubShader {
 Tags {"RenderPipeline"="UniversalPipeline" "Queue"="Transparent-10" "RenderType"="Transparent"}
 Pass {
  ZWrite Off Cull Off Blend SrcAlpha OneMinusSrcAlpha
  HLSLPROGRAM
  #pragma vertex vert
  #pragma fragment frag
  #include "Packages/com.unity.render-pipelines.universal/ShaderLibrary/Core.hlsl"
  struct V {float4 pos:SV_POSITION; float2 uv:TEXCOORD0;};
  V vert(float4 p:POSITION){V r;r.pos=TransformObjectToHClip(p.xyz);r.uv=p.xz*2;return r;}
  half4 frag(V i):SV_Target{return half4(.012,.008,.024,.64*(1-smoothstep(.01,1,dot(i.uv,i.uv))));}
  ENDHLSL
 }
}
}
