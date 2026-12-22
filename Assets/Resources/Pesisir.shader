Shader "Senja/Pesisir" {
SubShader {
 Tags { "RenderPipeline"="UniversalPipeline" "Queue"="Background" "RenderType"="Background" }
 Pass {
  ZWrite Off Cull Off
  HLSLPROGRAM
  #pragma vertex vert
  #pragma fragment frag
  #include "Packages/com.unity.render-pipelines.universal/ShaderLibrary/Core.hlsl"
  TEXTURE2D(_RivieraMap); SAMPLER(sampler_RivieraMap);
  float4 _SkyTone;
  float4 _Sunset;
  float4 _Sun;
  struct V {float4 pos:SV_POSITION;float3 ray:TEXCOORD0;};
  V vert(float4 p:POSITION) {
   V v; v.pos=TransformObjectToHClip(p.xyz); v.ray=TransformObjectToWorld(p.xyz)-_WorldSpaceCameraPos; return v;
  }
  half4 frag(V i):SV_Target{
    float3 d=normalize(i.ray);
    float day=_SkyTone.w;
    float altitude=saturate(d.y);
    float evening=saturate(1-abs(_Sun.y)*4);
    float3 rim=_SkyTone.rgb*1.13+float3(.69,.25,.12)*evening;
    float3 c=lerp(rim,_SkyTone.rgb*float3(.24,.35,.65),sqrt(altitude));
    float2 uv=d.xz/(max(.05,altitude)+.05)*.092+_Time.y*.00085;
    float hazy=SAMPLE_TEXTURE2D(_RivieraMap,sampler_RivieraMap,uv).g;
    float cloud=smoothstep(.625,.805,hazy)*smoothstep(.045,.43,altitude);
    float light=saturate(dot(d,normalize(_Sun.xyz)));
    c+=float3(1,.62,.31)*(pow(light,33)*.53+smoothstep(.99902,.99937,light)*3.1)*(1-.8*_Sunset.x);
    c=lerp(c,lerp(float3(.18,.19,.32),float3(.93,.91,.89),day),cloud*.37);
    float2 star=frac(uv*502)-.5;
    float night=saturate((-_Sun.y-.16)*3);
    c+=step(.975,frac(sin(dot(floor(uv*502),float2(77.54,43.41)))*5857.9))*night*(1-smoothstep(.008,.105,length(star)))*(1-_Sunset.x)*altitude;
    return half4(c,1);
  }
  ENDHLSL
 }
}
}
