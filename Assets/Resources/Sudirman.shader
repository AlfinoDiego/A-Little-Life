Shader "Senja/Sudirman" {
Properties { _Base("Tint", Color)=(1,1,1,1) _SurfaceKind("Surface",Float)=0 }
SubShader {
Tags {"RenderPipeline"="UniversalPipeline" "RenderType"="Opaque" "Queue"="Geometry"}
Pass {
Tags {"LightMode"="SRPDefaultUnlit"}
HLSLPROGRAM
#pragma vertex vert
#pragma fragment frag
#pragma multi_compile_instancing
#include "Packages/com.unity.render-pipelines.universal/ShaderLibrary/Core.hlsl"
CBUFFER_START(UnityPerMaterial)
float4 _Base;
float _SurfaceKind;
CBUFFER_END
float4 _SkyTone;
float4 _Sunset;
struct Attributes {float4 positionOS:POSITION;float3 normalOS:NORMAL;float4 color:COLOR; UNITY_VERTEX_INPUT_INSTANCE_ID };
struct V {float4 pos:SV_POSITION;float3 ws:TEXCOORD0;float3 n:TEXCOORD1;float4 color:COLOR;};
V vert(Attributes a){
 UNITY_SETUP_INSTANCE_ID(a);
 V o;o.ws=TransformObjectToWorld(a.positionOS.xyz);o.pos=TransformWorldToHClip(o.ws);o.n=TransformObjectToWorldNormal(a.normalOS);o.color=a.color;return o;
}
float hash(float2 p){return frac(sin(dot(p,float2(47.76,23.95)))*2741.39);}
half4 frag(V i):SV_Target{
 float3 view=GetWorldSpaceNormalizeViewDir(i.ws);
 float3 n=normalize(i.n);
 float3 baseColor=PositivePow(abs(i.color.rgb),2.2)*_Base.rgb;
 float sun=_SkyTone.w;
 float light=dot(n,normalize(float3(.4,.8,-.46)));
 float band=smoothstep(.05,.16,light)+.4*smoothstep(.6,.72,light);
 float3 shade=lerp(float3(.39,.39,.62),float3(.71,.76,.89),sun)+float3(.37,.285,.212)*band;
 float rim=PositivePow(saturate(1-dot(view,n)),4);
 float3 c=baseColor*shade+rim*float3(.052,.047,.088);
 c+=baseColor*i.color.a*lerp(3.5,.73,sun);
 float2 p=i.ws.xz;
 if(_SurfaceKind>0.5){
   float2 grid=abs(frac(p*float2(1.0,1.43))-.5);
   float road=1-step(4.9,abs(p.x));
   float water=step(1.5,_SurfaceKind);
   float time=_Time.y;
   float wobble=hash(floor(p*float2(17,77)))*.27+sin(p.y*21+time*1.8)*.045;
   float st=sin(p.x*4.4+wobble*3+1.6*view.x)+sin(p.x*1.78+view.x*2+time*.04);
   float glow=saturate(st*.49+.12)*(.29+wobble)*(.5+.5*abs(view.z));
   float3 neon=lerp(float3(.55,.14,.26),float3(1,.44,.12),step(.1,sin(p.x*2.75)));
   float pools=1-saturate(distance(float2(abs(p.x)-5.35,frac((p.y+5)/10)*10-5),float2(0,0))/4);
   float wet=lerp(.22,1,_Sunset.x);
   float seams=step(.487,max(grid.x,grid.y))*(1-road);
   c=lerp(c,c*.7,seams);
   c+=neon*(glow*wet+pools*pools*.45)*(1-.72*sun);
   c+=float3(.16,.14,.29)*rim*wet;
   if(water>.5) c=float3(.054,.106,.233)*(.6+sun)+glow*neon*(.61+sin(p.y*5+time)*.3)+wobble*.19;
 }
 float dist=distance(_WorldSpaceCameraPos,i.ws);
 c=lerp(c,_SkyTone.rgb,saturate(1-exp(-dist*dist*_Sunset.y)));
 return half4(c,1);
}
ENDHLSL
}
}
}
